namespace BackendChallenge.Domain.Models;

public sealed class ProcessedUser
{
    public string Type { get; init; } = string.Empty;
    public string Gender { get; init; } = string.Empty;
    public NameDto Name { get; init; } = new();
    public LocationDto Location { get; init; } = new();
    public string Email { get; init; } = string.Empty;
    public DateTime Birthday { get; init; }
    public DateTime Registered { get; init; }
    public IReadOnlyCollection<string> TelephoneNumbers { get; init; } = Array.Empty<string>();
    public IReadOnlyCollection<string> MobileNumbers { get; init; } = Array.Empty<string>();
    public PictureDto Picture { get; init; } = new();
    public string Nationality { get; init; } = "BR";
}

public sealed class NameDto
{
    public string Title { get; init; } = string.Empty;
    public string First { get; init; } = string.Empty;
    public string Last { get; init; } = string.Empty;
}

public sealed class LocationDto
{
    public string Region { get; init; } = string.Empty;
    public string Street { get; init; } = string.Empty;
    public string City { get; init; } = string.Empty;
    public string State { get; init; } = string.Empty;
    public int Postcode { get; init; }
    public CoordinatesDto Coordinates { get; init; } = new();
    public TimezoneDto Timezone { get; init; } = new();
}

public sealed class CoordinatesDto
{
    public string Latitude { get; init; } = string.Empty;
    public string Longitude { get; init; } = string.Empty;
}

public sealed class TimezoneDto
{
    public string Offset { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
}

public sealed class PictureDto
{
    public string Large { get; init; } = string.Empty;
    public string Medium { get; init; } = string.Empty;
    public string Thumbnail { get; init; } = string.Empty;
}
