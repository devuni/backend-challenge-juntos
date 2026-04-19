using BackendChallenge.Application.Abstractions;
using BackendChallenge.Domain.Models;
using BackendChallenge.Infrastructure.Bootstrap;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace BackendChallenge.IntegrationTests;

public sealed class TestWebApplicationFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureServices(services =>
        {
            services.RemoveAll<IUserReadRepository>();
            services.RemoveAll<IUserQueryService>();

            var repository = new InMemoryUserReadRepositoryStub(CreateUsers());
            services.AddSingleton<IUserReadRepository>(repository);
            services.AddSingleton<IUserQueryService, UserQueryServiceStub>();

            var warmupState = new WarmupState();
            warmupState.MarkReady(25);
            services.RemoveAll<WarmupState>();
            services.AddSingleton(warmupState);
        });
    }

    private static IReadOnlyCollection<ProcessedUser> CreateUsers()
    {
        return Enumerable.Range(1, 25).Select(index => new ProcessedUser
        {
            Type = index % 2 == 0 ? "special" : "normal",
            Gender = "M",
            Name = new NameDto
            {
                Title = "mr",
                First = $"user{index}",
                Last = "test"
            },
            Location = new LocationDto
            {
                Region = index % 2 == 0 ? "norte" : "sudeste",
                Street = "Rua Teste",
                City = "Cidade Teste",
                State = "Estado Teste",
                Postcode = 12345,
                Coordinates = new CoordinatesDto
                {
                    Latitude = "-10.1",
                    Longitude = "-20.2"
                },
                Timezone = new TimezoneDto
                {
                    Offset = "-3:00",
                    Description = "Brasilia"
                }
            },
            Email = $"user{index}@example.com",
            Birthday = DateTime.UtcNow.AddYears(-30),
            Registered = DateTime.UtcNow.AddYears(-5),
            TelephoneNumbers = ["+551133334444"],
            MobileNumbers = ["+5511999994444"],
            Picture = new PictureDto
            {
                Large = "large",
                Medium = "medium",
                Thumbnail = "thumb"
            },
            Nationality = "BR"
        }).ToList();
    }
}

internal sealed class InMemoryUserReadRepositoryStub : IUserReadRepository
{
    private readonly IReadOnlyCollection<ProcessedUser> _users;

    public InMemoryUserReadRepositoryStub(IReadOnlyCollection<ProcessedUser> users)
    {
        _users = users;
    }

    public Task StoreAsync(IReadOnlyCollection<ProcessedUser> users, CancellationToken cancellationToken)
        => Task.CompletedTask;

    public Task<(IReadOnlyCollection<ProcessedUser> Users, int TotalCount)> QueryAsync(
        string? region,
        string? type,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken)
    {
        IEnumerable<ProcessedUser> query = _users;

        if (!string.IsNullOrWhiteSpace(region))
        {
            query = query.Where(x => x.Location.Region.Equals(region, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(type))
        {
            query = query.Where(x => x.Type.Equals(type, StringComparison.OrdinalIgnoreCase));
        }

        var totalCount = query.Count();
        var users = query.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToList();

        return Task.FromResult(((IReadOnlyCollection<ProcessedUser>)users, totalCount));
    }
}

internal sealed class UserQueryServiceStub : IUserQueryService
{
    private readonly IUserReadRepository _repository;

    public UserQueryServiceStub(IUserReadRepository repository)
    {
        _repository = repository;
    }

    public async Task<PagedUsersResult> QueryAsync(string? region, string? type, int pageNumber, int pageSize, CancellationToken cancellationToken)
    {
        var normalizedPageNumber = pageNumber <= 0 ? 1 : pageNumber;
        var normalizedPageSize = pageSize <= 0 ? 10 : Math.Min(pageSize, 100);
        var (users, totalCount) = await _repository.QueryAsync(region, type, normalizedPageNumber, normalizedPageSize, cancellationToken);

        return new PagedUsersResult
        {
            PageNumber = normalizedPageNumber,
            PageSize = normalizedPageSize,
            TotalCount = totalCount,
            Users = users
        };
    }
}
