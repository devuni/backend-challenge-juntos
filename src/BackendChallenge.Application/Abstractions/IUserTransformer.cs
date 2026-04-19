using BackendChallenge.Domain.Models;

namespace BackendChallenge.Application.Abstractions;

public interface IUserTransformer
{
    ProcessedUser Transform(RawUser rawUser);
}
