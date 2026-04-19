namespace BackendChallenge.Domain.Models;

public sealed class PagedUsersResult
{
    public int PageNumber { get; init; }
    public int PageSize { get; init; }
    public int TotalCount { get; init; }
    public IReadOnlyCollection<ProcessedUser> Users { get; init; } = Array.Empty<ProcessedUser>();
}
