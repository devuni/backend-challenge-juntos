using System.Text.Json.Serialization;

namespace BackendChallenge.Infrastructure.Parsing.Json;

internal sealed class JsonCustomerRecord
{
    [JsonPropertyName("gender")]
    public string Gender { get; init; } = string.Empty;

    [JsonPropertyName("name")]
    public JsonName Name { get; init; } = new();

    [JsonPropertyName("location")]
    public JsonLocation Location { get; init; } = new();

    [JsonPropertyName("email")]
    public string Email { get; init; } = string.Empty;

    [JsonPropertyName("dob")]
    public JsonDateContainer Dob { get; init; } = new();

    [JsonPropertyName("registered")]
    public JsonDateContainer Registered { get; init; } = new();

    [JsonPropertyName("phone")]
    public string Phone { get; init; } = string.Empty;

    [JsonPropertyName("cell")]
    public string Cell { get; init; } = string.Empty;

    [JsonPropertyName("picture")]
    public JsonPicture Picture { get; init; } = new();
}

internal sealed class JsonName
{
    [JsonPropertyName("title")]
    public string Title { get; init; } = string.Empty;

    [JsonPropertyName("first")]
    public string First { get; init; } = string.Empty;

    [JsonPropertyName("last")]
    public string Last { get; init; } = string.Empty;
}

internal sealed class JsonLocation
{
    [JsonPropertyName("street")]
    public string Street { get; init; } = string.Empty;

    [JsonPropertyName("city")]
    public string City { get; init; } = string.Empty;

    [JsonPropertyName("state")]
    public string State { get; init; } = string.Empty;

    [JsonPropertyName("postcode")]
    public int Postcode { get; init; }

    [JsonPropertyName("coordinates")]
    public JsonCoordinates Coordinates { get; init; } = new();

    [JsonPropertyName("timezone")]
    public JsonTimezone Timezone { get; init; } = new();
}

internal sealed class JsonCoordinates
{
    [JsonPropertyName("latitude")]
    public string Latitude { get; init; } = string.Empty;

    [JsonPropertyName("longitude")]
    public string Longitude { get; init; } = string.Empty;
}

internal sealed class JsonTimezone
{
    [JsonPropertyName("offset")]
    public string Offset { get; init; } = string.Empty;

    [JsonPropertyName("description")]
    public string Description { get; init; } = string.Empty;
}

internal sealed class JsonDateContainer
{
    [JsonPropertyName("date")]
    public DateTime Date { get; init; }
}

internal sealed class JsonPicture
{
    [JsonPropertyName("large")]
    public string Large { get; init; } = string.Empty;

    [JsonPropertyName("medium")]
    public string Medium { get; init; } = string.Empty;

    [JsonPropertyName("thumbnail")]
    public string Thumbnail { get; init; } = string.Empty;
}
