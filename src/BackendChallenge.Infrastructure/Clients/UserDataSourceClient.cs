using System.Text.Json;
using BackendChallenge.Application.Abstractions;
using BackendChallenge.Domain.Models;
using BackendChallenge.Infrastructure.Options;
using BackendChallenge.Infrastructure.Parsing.Json;
using CsvHelper;
using CsvHelper.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace BackendChallenge.Infrastructure.Clients;

public sealed class UserDataSourceClient : IUserDataSourceClient
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ChallengeDataOptions _options;
    private readonly ILogger<UserDataSourceClient> _logger;

    public UserDataSourceClient(
        IHttpClientFactory httpClientFactory,
        IOptions<ChallengeDataOptions> options,
        ILogger<UserDataSourceClient> logger)
    {
        _httpClientFactory = httpClientFactory;
        _options = options.Value;
        _logger = logger;
    }

    public async Task<IReadOnlyCollection<RawUser>> LoadAllAsync(CancellationToken cancellationToken)
    {
        using var client = _httpClientFactory.CreateClient(nameof(UserDataSourceClient));

        _logger.LogInformation("Downloading CSV dataset from {CsvUrl}", _options.CsvUrl);
        var csvPayload = await DownloadAsync(client, _options.CsvUrl, cancellationToken);
        var csvUsers = ParseCsv(csvPayload);

        _logger.LogInformation("Downloading JSON dataset from {JsonUrl}", _options.JsonUrl);
        var jsonPayload = await DownloadAsync(client, _options.JsonUrl, cancellationToken);
        var jsonUsers = ParseJson(jsonPayload);

        var users = csvUsers.Concat(jsonUsers).ToList();

        _logger.LogInformation(
            "Datasets loaded successfully. CsvCount={CsvCount}, JsonCount={JsonCount}, TotalCount={TotalCount}",
            csvUsers.Count,
            jsonUsers.Count,
            users.Count);

        return users;
    }

    private static async Task<string> DownloadAsync(HttpClient client, string url, CancellationToken cancellationToken)
    {
        using var response = await client.GetAsync(url, cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadAsStringAsync(cancellationToken);
    }

    private static IReadOnlyCollection<RawUser> ParseJson(string payload)
    {
        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        using var document = JsonDocument.Parse(payload);

        var records = document.RootElement.ValueKind switch
        {
            JsonValueKind.Array => JsonSerializer.Deserialize<List<JsonCustomerRecord>>(document.RootElement.GetRawText(), options),
            JsonValueKind.Object when document.RootElement.TryGetProperty("results", out var resultsElement)
                => JsonSerializer.Deserialize<List<JsonCustomerRecord>>(resultsElement.GetRawText(), options),
            _ => throw new JsonException("Unsupported JSON dataset shape. Expected either a root array or an object with a 'results' property.")
        } ?? new List<JsonCustomerRecord>();

        return records.Select(record => new RawUser
        {
            Gender = record.Gender,
            Name = new RawName
            {
                Title = record.Name.Title,
                First = record.Name.First,
                Last = record.Name.Last
            },
            Location = new RawLocation
            {
                Street = record.Location.Street,
                City = record.Location.City,
                State = record.Location.State,
                Postcode = record.Location.Postcode,
                Coordinates = new RawCoordinates
                {
                    Latitude = record.Location.Coordinates.Latitude,
                    Longitude = record.Location.Coordinates.Longitude
                },
                Timezone = new RawTimezone
                {
                    Offset = record.Location.Timezone.Offset,
                    Description = record.Location.Timezone.Description
                }
            },
            Email = record.Email,
            DobDate = record.Dob.Date,
            RegisteredDate = record.Registered.Date,
            Phone = record.Phone,
            Cell = record.Cell,
            Picture = new RawPicture
            {
                Large = record.Picture.Large,
                Medium = record.Picture.Medium,
                Thumbnail = record.Picture.Thumbnail
            }
        }).ToList();
    }

    private static IReadOnlyCollection<RawUser> ParseCsv(string payload)
    {
        using var reader = new StringReader(payload);
        using var csv = new CsvReader(reader, new CsvConfiguration(System.Globalization.CultureInfo.InvariantCulture)
        {
            BadDataFound = null,
            MissingFieldFound = null,
            HeaderValidated = null,
            TrimOptions = TrimOptions.Trim
        });

        if (!csv.Read())
        {
            return Array.Empty<RawUser>();
        }

        csv.ReadHeader();

        var headerMap = csv.HeaderRecord?
            .Where(static header => !string.IsNullOrWhiteSpace(header))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToDictionary(HeaderNormalization.Normalize, static header => header, StringComparer.OrdinalIgnoreCase)
            ?? new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        var users = new List<RawUser>();

        while (csv.Read())
        {
            users.Add(new RawUser
            {
                Gender = GetField(csv, headerMap, "gender"),
                Name = new RawName
                {
                    Title = GetField(csv, headerMap, "name.title", "name_title", "title"),
                    First = GetField(csv, headerMap, "name.first", "name_first", "first"),
                    Last = GetField(csv, headerMap, "name.last", "name_last", "last")
                },
                Location = new RawLocation
                {
                    Street = GetField(csv, headerMap, "location.street", "location_street", "street"),
                    City = GetField(csv, headerMap, "location.city", "location_city", "city"),
                    State = GetField(csv, headerMap, "location.state", "location_state", "state"),
                    Postcode = ParseInt(GetField(csv, headerMap, "location.postcode", "location_postcode", "postcode")),
                    Coordinates = new RawCoordinates
                    {
                        Latitude = GetField(csv, headerMap, "location.coordinates.latitude", "location_coordinates_latitude", "coordinates.latitude", "latitude"),
                        Longitude = GetField(csv, headerMap, "location.coordinates.longitude", "location_coordinates_longitude", "coordinates.longitude", "longitude")
                    },
                    Timezone = new RawTimezone
                    {
                        Offset = GetField(csv, headerMap, "location.timezone.offset", "location_timezone_offset", "timezone.offset", "offset"),
                        Description = GetField(csv, headerMap, "location.timezone.description", "location_timezone_description", "timezone.description", "description")
                    }
                },
                Email = GetField(csv, headerMap, "email"),
                DobDate = ParseDate(GetField(csv, headerMap, "dob.date", "dob_date", "birthday", "dob")),
                RegisteredDate = ParseDate(GetField(csv, headerMap, "registered.date", "registered_date", "registered")),
                Phone = GetField(csv, headerMap, "phone"),
                Cell = GetField(csv, headerMap, "cell"),
                Picture = new RawPicture
                {
                    Large = GetField(csv, headerMap, "picture.large", "picture_large", "large"),
                    Medium = GetField(csv, headerMap, "picture.medium", "picture_medium", "medium"),
                    Thumbnail = GetField(csv, headerMap, "picture.thumbnail", "picture_thumbnail", "thumbnail")
                }
            });
        }

        return users;
    }

    private static string GetField(CsvReader csv, IReadOnlyDictionary<string, string> headerMap, params string[] candidates)
    {
        foreach (var candidate in candidates)
        {
            var normalized = HeaderNormalization.Normalize(candidate);

            if (headerMap.TryGetValue(normalized, out var header))
            {
                return csv.GetField(header) ?? string.Empty;
            }
        }

        return string.Empty;
    }

    private static int ParseInt(string value)
        => int.TryParse(value, out var parsedValue) ? parsedValue : 0;

    private static DateTime ParseDate(string value)
        => DateTime.TryParse(value, out var parsedValue) ? parsedValue : DateTime.MinValue;
}

internal static class HeaderNormalization
{
    public static string Normalize(string value)
    {
        return new string(value
            .ToLowerInvariant()
            .Where(static character => char.IsLetterOrDigit(character))
            .ToArray());
    }
}
