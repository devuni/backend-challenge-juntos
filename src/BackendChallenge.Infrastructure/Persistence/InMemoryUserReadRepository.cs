using BackendChallenge.Application.Abstractions;
using BackendChallenge.Domain.Models;

namespace BackendChallenge.Infrastructure.Persistence;

public sealed class InMemoryUserReadRepository : IUserReadRepository
{
    private readonly List<ProcessedUser> _users = [];
    private readonly SemaphoreSlim _gate = new(1, 1);

    public async Task StoreAsync(IReadOnlyCollection<ProcessedUser> users, CancellationToken cancellationToken)
    {
        await _gate.WaitAsync(cancellationToken);

        try
        {
            _users.Clear();
            _users.AddRange(users);
        }
        finally
        {
            _gate.Release();
        }
    }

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
            query = query.Where(user => user.Location.Region.Equals(region, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(type))
        {
            query = query.Where(user => user.Type.Equals(type, StringComparison.OrdinalIgnoreCase));
        }

        var totalCount = query.Count();
        var users = query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        return Task.FromResult(((IReadOnlyCollection<ProcessedUser>)users, totalCount));
    }
}
