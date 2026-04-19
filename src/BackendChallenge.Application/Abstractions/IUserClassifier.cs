namespace BackendChallenge.Application.Abstractions;

public interface IUserClassifier
{
    string Classify(string latitude, string longitude);
}
