using BackendChallenge.Infrastructure.Bootstrap;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace BackendChallenge.Infrastructure.HealthChecks;

public sealed class WarmupReadyHealthCheck : IHealthCheck
{
    private readonly WarmupState _warmupState;

    public WarmupReadyHealthCheck(WarmupState warmupState)
    {
        _warmupState = warmupState;
    }

    public Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        if (_warmupState.IsReady)
        {
            return Task.FromResult(HealthCheckResult.Healthy(
                description: "Dataset loaded into memory.",
                data: new Dictionary<string, object>
                {
                    ["loadedUsersCount"] = _warmupState.LoadedUsersCount,
                    ["completedAtUtc"] = _warmupState.CompletedAtUtc?.ToString("O") ?? string.Empty
                }));
        }

        var message = string.IsNullOrWhiteSpace(_warmupState.FailureReason)
            ? "Application is running, but the dataset warmup has not completed yet."
            : $"Dataset warmup failed: {_warmupState.FailureReason}";

        return Task.FromResult(HealthCheckResult.Unhealthy(message));
    }
}
