using BackendChallenge.Application.Abstractions;
using BackendChallenge.Infrastructure;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((context, _, loggerConfiguration) =>
{
    loggerConfiguration
        .ReadFrom.Configuration(context.Configuration)
        .MinimumLevel.Information()
        .Enrich.FromLogContext()
        .WriteTo.Console(outputTemplate:
            "[{Timestamp:yyyy-MM-dd HH:mm:ss} {Level:u3}] {SourceContext} {Message:lj}{NewLine}{Exception}");
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var shouldRunWarmup = !builder.Environment.IsEnvironment("Testing");
builder.Services.AddChallengeInfrastructure(builder.Configuration, shouldRunWarmup);

var app = builder.Build();

app.UseSerilogRequestLogging();

app.MapHealthChecks("/health/live", new HealthCheckOptions
{
    Predicate = _ => false
});

app.MapHealthChecks("/health/ready", new HealthCheckOptions
{
    Predicate = registration => registration.Tags.Contains("ready")
});

app.MapHealthChecks("/health", new HealthCheckOptions
{
    Predicate = registration => registration.Tags.Contains("ready")
});

app.MapGet("/users", HandleUsersAsync)
    .WithName("GetUsers")
    .WithSummary("Returns processed users using pagination and optional filters.")
    .WithDescription("Supports region and type filters. Responds with the contract expected by the challenge validator.");

app.MapGet("/api/v1/users", HandleUsersAsync)
    .WithName("GetUsersV1")
    .WithSummary("Compatibility route for the official validator.")
    .WithDescription("Uses the same query pipeline as /users.");

app.UseSwagger();
app.UseSwaggerUI();

app.Run();

static async Task<IResult> HandleUsersAsync(
    string? region,
    string? type,
    int pageNumber,
    int pageSize,
    IUserQueryService userQueryService,
    CancellationToken cancellationToken)
{
    var response = await userQueryService.QueryAsync(region, type, pageNumber, pageSize, cancellationToken);
    return Results.Ok(response);
}

public partial class Program;
