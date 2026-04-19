namespace BackendChallenge.Application.Abstractions;

public interface IRegionResolver
{
    string Resolve(string state);
}
