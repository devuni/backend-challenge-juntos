using BackendChallenge.Domain.Models;

namespace BackendChallenge.Application.Abstractions;

public interface IUserDataSourceClient
{
    Task<IReadOnlyCollection<RawUser>> LoadAllAsync(CancellationToken cancellationToken);
}
