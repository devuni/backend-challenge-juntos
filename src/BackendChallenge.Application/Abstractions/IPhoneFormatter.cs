namespace BackendChallenge.Application.Abstractions;

public interface IPhoneFormatter
{
    IReadOnlyCollection<string> ToTelephoneNumbers(string phone);
    IReadOnlyCollection<string> ToMobileNumbers(string cell);
}
