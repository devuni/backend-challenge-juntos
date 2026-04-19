using BackendChallenge.Domain.Models;

namespace BackendChallenge.Application.Abstractions;

public interface IUserReadRepository
{
    Task StoreAsync(IReadOnlyCollection<ProcessedUser> users, CancellationToken cancellationToken);
    Task<(IReadOnlyCollection<ProcessedUser> Users, int TotalCount)> QueryAsync(
        string? region,
        string? type,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken);
}
