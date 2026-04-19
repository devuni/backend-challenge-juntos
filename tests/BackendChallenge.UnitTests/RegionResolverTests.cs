using BackendChallenge.Application.Services;
using FluentAssertions;

namespace BackendChallenge.UnitTests;

public sealed class RegionResolverTests
{
    private readonly RegionResolver _sut = new();

    [Theory]
    [InlineData("pará", "norte")]
    [InlineData("espírito santo", "sudeste")]
    [InlineData("Distrito Federal", "centro-oeste")]
    [InlineData("rio grande do sul", "sul")]
    public void Should_map_state_to_region(string state, string expectedRegion)
    {
        var result = _sut.Resolve(state);

        result.Should().Be(expectedRegion);
    }
}
