using BackendChallenge.Application.Abstractions;
using PhoneNumbers;

namespace BackendChallenge.Infrastructure.Services;

public sealed class BrPhoneFormatter : IPhoneFormatter
{
    private static readonly PhoneNumberUtil PhoneNumberUtil = PhoneNumbers.PhoneNumberUtil.GetInstance();

    public IReadOnlyCollection<string> ToTelephoneNumbers(string phone)
        => Format(phone);

    public IReadOnlyCollection<string> ToMobileNumbers(string cell)
        => Format(cell);

    private static IReadOnlyCollection<string> Format(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return Array.Empty<string>();
        }

        try
        {
            var parsedNumber = PhoneNumberUtil.Parse(value, "BR");

            if (!PhoneNumberUtil.IsPossibleNumber(parsedNumber))
            {
                return Array.Empty<string>();
            }

            return new[]
            {
                PhoneNumberUtil.Format(parsedNumber, PhoneNumberFormat.E164)
            };
        }
        catch (NumberParseException)
        {
            return Array.Empty<string>();
        }
    }
}
