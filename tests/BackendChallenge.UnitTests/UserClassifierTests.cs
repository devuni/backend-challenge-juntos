using BackendChallenge.Application.Services;
using FluentAssertions;

namespace BackendChallenge.UnitTests;

public sealed class UserClassifierTests
{
    private readonly UserClassifier _sut = new();

    [Fact]
    public void Should_return_special_when_coordinate_is_inside_first_special_area()
    {
        var result = _sut.Classify("-40.0000", "-10.0000");

        result.Should().Be("special");
    }

    [Fact]
    public void Should_return_special_when_coordinate_is_inside_second_special_area()
    {
        var result = _sut.Classify("-48.0000", "-22.0000");

        result.Should().Be("special");
    }

    [Fact]
    public void Should_return_normal_when_coordinate_is_inside_normal_area()
    {
        var result = _sut.Classify("-50.0000", "-30.0000");

        result.Should().Be("normal");
    }

    [Fact]
    public void Should_return_laborious_when_coordinate_does_not_match_any_area()
    {
        var result = _sut.Classify("10.0000", "10.0000");

        result.Should().Be("laborious");
    }
}
