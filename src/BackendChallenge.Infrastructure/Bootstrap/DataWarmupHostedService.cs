using BackendChallenge.Application.Abstractions;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace BackendChallenge.Infrastructure.Bootstrap;

public sealed class DataWarmupHostedService : IHostedService
{
    private readonly IUserDataSourceClient _dataSourceClient;
    private readonly IUserTransformer _transformer;
    private readonly IUserReadRepository _repository;
    private readonly WarmupState _warmupState;
    private readonly ILogger<DataWarmupHostedService> _logger;

    public DataWarmupHostedService(
        IUserDataSourceClient dataSourceClient,
        IUserTransformer transformer,
        IUserReadRepository repository,
        WarmupState warmupState,
        ILogger<DataWarmupHostedService> logger)
    {
        _dataSourceClient = dataSourceClient;
        _transformer = transformer;
        _repository = repository;
        _warmupState = warmupState;
        _logger = logger;
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation("Starting challenge dataset warmup.");

            var rawUsers = await _dataSourceClient.LoadAllAsync(cancellationToken);
            var processedUsers = rawUsers.Select(user => _transformer.Transform(user)).ToList();

            await _repository.StoreAsync(processedUsers, cancellationToken);
            _warmupState.MarkReady(processedUsers.Count);

            _logger.LogInformation(
                "Warmup completed successfully with {UserCount} records in memory.",
                processedUsers.Count);
        }
        catch (Exception exception)
        {
            _warmupState.MarkFailed(exception.Message);
            _logger.LogCritical(exception, "Warmup failed. The API will not be ready to serve dataset queries.");
            throw;
        }
    }

    public Task StopAsync(CancellationToken cancellationToken)
        => Task.CompletedTask;
}
