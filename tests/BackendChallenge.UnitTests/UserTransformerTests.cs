using BackendChallenge.Application.Abstractions;
using BackendChallenge.Application.Services;
using BackendChallenge.Domain.Models;
using FluentAssertions;
using Moq;

namespace BackendChallenge.UnitTests;

public sealed class UserTransformerTests
{
    [Fact]
    public void Should_transform_raw_user_to_processed_contract()
    {
        var classifier = new Mock<IUserClassifier>();
        classifier.Setup(x => x.Classify("-20.10", "-40.20")).Returns("special");

        var regionResolver = new Mock<IRegionResolver>();
        regionResolver.Setup(x => x.Resolve("pará")).Returns("norte");

        var phoneFormatter = new Mock<IPhoneFormatter>();
        phoneFormatter.Setup(x => x.ToTelephoneNumbers("(11) 3333-4444")).Returns(new[] { "+551133334444" });
        phoneFormatter.Setup(x => x.ToMobileNumbers("(11) 99999-4444")).Returns(new[] { "+5511999994444" });

        var sut = new UserTransformer(classifier.Object, regionResolver.Object, phoneFormatter.Object);

        var rawUser = new RawUser
        {
            Gender = "male",
            Name = new RawName
            {
                Title = "mr",
                First = "carlos",
                Last = "magalhaes"
            },
            Location = new RawLocation
            {
                Street = "123 rua um",
                City = "belém",
                State = "pará",
                Postcode = 66000,
                Coordinates = new RawCoordinates
                {
                    Latitude = "-20.10",
                    Longitude = "-40.20"
                },
                Timezone = new RawTimezone
                {
                    Offset = "-3:00",
                    Description = "Brasilia"
                }
            },
            Email = "carlos@example.com",
            DobDate = new DateTime(1990, 1, 10, 0, 0, 0, DateTimeKind.Utc),
            RegisteredDate = new DateTime(2020, 1, 10, 0, 0, 0, DateTimeKind.Utc),
            Phone = "(11) 3333-4444",
            Cell = "(11) 99999-4444",
            Picture = new RawPicture
            {
                Large = "large.jpg",
                Medium = "medium.jpg",
                Thumbnail = "thumb.jpg"
            }
        };

        var result = sut.Transform(rawUser);

        result.Type.Should().Be("special");
        result.Gender.Should().Be("M");
        result.Location.Region.Should().Be("norte");
        result.Nationality.Should().Be("BR");
        result.TelephoneNumbers.Should().ContainSingle().Which.Should().Be("+551133334444");
        result.MobileNumbers.Should().ContainSingle().Which.Should().Be("+5511999994444");
        result.Birthday.Should().Be(rawUser.DobDate);
        result.Registered.Should().Be(rawUser.RegisteredDate);
    }
}
