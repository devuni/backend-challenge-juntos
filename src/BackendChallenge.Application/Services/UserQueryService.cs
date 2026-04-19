using BackendChallenge.Application.Abstractions;
using BackendChallenge.Domain.Models;

namespace BackendChallenge.Application.Services;

public sealed class UserQueryService : IUserQueryService
{
    private const int DefaultPageNumber = 1;
    private const int DefaultPageSize = 10;
    private const int MaxPageSize = 100;
    private readonly IUserReadRepository _repository;

    public UserQueryService(IUserReadRepository repository)
    {
        _repository = repository;
    }

    public async Task<PagedUsersResult> QueryAsync(
        string? region,
        string? type,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken)
    {
        var normalizedPageNumber = pageNumber <= 0 ? DefaultPageNumber : pageNumber;
        var normalizedPageSize = pageSize <= 0 ? DefaultPageSize : Math.Min(pageSize, MaxPageSize);

        var (users, totalCount) = await _repository.QueryAsync(
            region,
            type,
            normalizedPageNumber,
            normalizedPageSize,
            cancellationToken);

        return new PagedUsersResult
        {
            PageNumber = normalizedPageNumber,
            PageSize = normalizedPageSize,
            TotalCount = totalCount,
            Users = users
        };
    }
}
