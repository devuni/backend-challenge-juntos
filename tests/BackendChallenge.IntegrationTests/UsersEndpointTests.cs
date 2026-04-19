using System.Net;
using System.Net.Http.Json;
using FluentAssertions;

namespace BackendChallenge.IntegrationTests;

public sealed class UsersEndpointTests : IClassFixture<TestWebApplicationFactory>
{
    private readonly HttpClient _client;

    public UsersEndpointTests(TestWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Theory]
    [InlineData("/users?pageNumber=1&pageSize=10")]
    [InlineData("/api/v1/users?pageNumber=1&pageSize=10")]
    public async Task Should_return_paginated_response_for_both_routes(string route)
    {
        var response = await _client.GetAsync(route);
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var payload = await response.Content.ReadFromJsonAsync<PagedUsersResponse>();

        payload.Should().NotBeNull();
        payload!.PageNumber.Should().Be(1);
        payload.PageSize.Should().Be(10);
        payload.TotalCount.Should().Be(25);
        payload.Users.Should().HaveCount(10);
    }

    [Fact]
    public async Task Should_filter_by_region_and_type()
    {
        var response = await _client.GetAsync("/api/v1/users?region=norte&type=special&pageNumber=1&pageSize=50");

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var payload = await response.Content.ReadFromJsonAsync<PagedUsersResponse>();

        payload.Should().NotBeNull();
        payload!.TotalCount.Should().BeGreaterThan(0);
        payload.Users.Should().OnlyContain(user => user.Location.Region == "norte" && user.Type == "special");
    }

    [Fact]
    public async Task Should_cap_page_size_at_100()
    {
        var response = await _client.GetAsync("/api/v1/users?pageNumber=1&pageSize=999");
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var payload = await response.Content.ReadFromJsonAsync<PagedUsersResponse>();
        payload.Should().NotBeNull();
        payload!.PageSize.Should().Be(100);
    }

    [Theory]
    [InlineData("/health/live")]
    [InlineData("/health/ready")]
    [InlineData("/health")]
    public async Task Should_expose_health_endpoints(string route)
    {
        var response = await _client.GetAsync(route);
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    public sealed class PagedUsersResponse
    {
        public int PageNumber { get; init; }
        public int PageSize { get; init; }
        public int TotalCount { get; init; }
        public IReadOnlyCollection<UserResponse> Users { get; init; } = Array.Empty<UserResponse>();
    }

    public sealed class UserResponse
    {
        public string Type { get; init; } = string.Empty;
        public LocationResponse Location { get; init; } = new();
    }

    public sealed class LocationResponse
    {
        public string Region { get; init; } = string.Empty;
    }
}
