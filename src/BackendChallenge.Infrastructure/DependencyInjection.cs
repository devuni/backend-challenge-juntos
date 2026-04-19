using BackendChallenge.Application.Abstractions;
using BackendChallenge.Application.Services;
using BackendChallenge.Infrastructure.Bootstrap;
using BackendChallenge.Infrastructure.Clients;
using BackendChallenge.Infrastructure.HealthChecks;
using BackendChallenge.Infrastructure.Options;
using BackendChallenge.Infrastructure.Persistence;
using BackendChallenge.Infrastructure.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace BackendChallenge.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddChallengeInfrastructure(this IServiceCollection services, IConfiguration configuration, bool includeStartupWarmup = true)
    {
        services
            .AddOptions<ChallengeDataOptions>()
            .Bind(configuration.GetSection(ChallengeDataOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddHttpClient(nameof(UserDataSourceClient), (serviceProvider, client) =>
        {
            var options = serviceProvider.GetRequiredService<IOptions<ChallengeDataOptions>>().Value;
            client.Timeout = TimeSpan.FromSeconds(options.HttpTimeoutSeconds);
            client.DefaultRequestHeaders.UserAgent.ParseAdd("BackendChallenge/1.0");
        });

        services.AddSingleton<WarmupState>();
        services.AddSingleton<IUserClassifier, UserClassifier>();
        services.AddSingleton<IRegionResolver, RegionResolver>();
        services.AddSingleton<IPhoneFormatter, BrPhoneFormatter>();
        services.AddSingleton<IUserTransformer, UserTransformer>();
        services.AddSingleton<IUserReadRepository, InMemoryUserReadRepository>();
        services.AddSingleton<IUserQueryService, UserQueryService>();
        services.AddSingleton<IUserDataSourceClient, UserDataSourceClient>();
        services.AddHealthChecks()
            .AddCheck<WarmupReadyHealthCheck>("startup_warmup", tags: ["ready"]);

        if (includeStartupWarmup)
        {
            services.AddHostedService<DataWarmupHostedService>();
        }

        return services;
    }
}
