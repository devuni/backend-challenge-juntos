using BackendChallenge.Application.Abstractions;
using BackendChallenge.Domain.Models;

namespace BackendChallenge.Application.Services;

public sealed class UserTransformer : IUserTransformer
{
    private readonly IUserClassifier _classifier;
    private readonly IRegionResolver _regionResolver;
    private readonly IPhoneFormatter _phoneFormatter;

    public UserTransformer(
        IUserClassifier classifier,
        IRegionResolver regionResolver,
        IPhoneFormatter phoneFormatter)
    {
        _classifier = classifier;
        _regionResolver = regionResolver;
        _phoneFormatter = phoneFormatter;
    }

    public ProcessedUser Transform(RawUser rawUser)
    {
        return new ProcessedUser
        {
            Type = _classifier.Classify(rawUser.Location.Coordinates.Latitude, rawUser.Location.Coordinates.Longitude),
            Gender = rawUser.Gender.Equals("male", StringComparison.OrdinalIgnoreCase) ? "M" : "F",
            Name = new NameDto
            {
                Title = rawUser.Name.Title,
                First = rawUser.Name.First,
                Last = rawUser.Name.Last
            },
            Location = new LocationDto
            {
                Region = _regionResolver.Resolve(rawUser.Location.State),
                Street = rawUser.Location.Street,
                City = rawUser.Location.City,
                State = rawUser.Location.State,
                Postcode = rawUser.Location.Postcode,
                Coordinates = new CoordinatesDto
                {
                    Latitude = rawUser.Location.Coordinates.Latitude,
                    Longitude = rawUser.Location.Coordinates.Longitude
                },
                Timezone = new TimezoneDto
                {
                    Offset = rawUser.Location.Timezone.Offset,
                    Description = rawUser.Location.Timezone.Description
                }
            },
            Email = rawUser.Email,
            Birthday = rawUser.DobDate,
            Registered = rawUser.RegisteredDate,
            TelephoneNumbers = _phoneFormatter.ToTelephoneNumbers(rawUser.Phone),
            MobileNumbers = _phoneFormatter.ToMobileNumbers(rawUser.Cell),
            Picture = new PictureDto
            {
                Large = rawUser.Picture.Large,
                Medium = rawUser.Picture.Medium,
                Thumbnail = rawUser.Picture.Thumbnail
            },
            Nationality = "BR"
        };
    }
}
