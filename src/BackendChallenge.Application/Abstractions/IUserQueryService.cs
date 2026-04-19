using BackendChallenge.Domain.Models;

namespace BackendChallenge.Application.Abstractions;

public interface IUserQueryService
{
    Task<PagedUsersResult> QueryAsync(
        string? region,
        string? type,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken);
}
