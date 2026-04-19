using BackendChallenge.Application.Abstractions;
using BackendChallenge.Application.Services;
using BackendChallenge.Domain.Models;
using FluentAssertions;
using Moq;

namespace BackendChallenge.UnitTests;

public sealed class UserQueryServiceTests
{
    [Fact]
    public async Task Should_apply_default_pagination_values_when_input_is_invalid()
    {
        var repository = new Mock<IUserReadRepository>();
        repository
            .Setup(x => x.QueryAsync(null, null, 1, 10, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Array.Empty<ProcessedUser>(), 0));

        var sut = new UserQueryService(repository.Object);

        var result = await sut.QueryAsync(null, null, 0, 0, CancellationToken.None);

        result.PageNumber.Should().Be(1);
        result.PageSize.Should().Be(10);
        result.TotalCount.Should().Be(0);
    }

    [Fact]
    public async Task Should_cap_page_size_at_100()
    {
        var repository = new Mock<IUserReadRepository>();
        repository
            .Setup(x => x.QueryAsync(null, null, 1, 100, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Array.Empty<ProcessedUser>(), 0));

        var sut = new UserQueryService(repository.Object);

        var result = await sut.QueryAsync(null, null, 1, 999, CancellationToken.None);

        result.PageSize.Should().Be(100);
    }
}
