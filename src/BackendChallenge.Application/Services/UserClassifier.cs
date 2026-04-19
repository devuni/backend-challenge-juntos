using System.Globalization;
using BackendChallenge.Application.Abstractions;

namespace BackendChallenge.Application.Services;

public sealed class UserClassifier : IUserClassifier
{
    private static readonly BoundingBox SpecialAreaOne = new(-2.196998, -46.361899, -15.411580, -34.276938);
    private static readonly BoundingBox SpecialAreaTwo = new(-19.766959, -52.997614, -23.966413, -44.428305);
    private static readonly BoundingBox NormalArea = new(-26.155681, -54.777426, -34.016466, -46.603598);

    public string Classify(string latitude, string longitude)
    {
        if (!double.TryParse(latitude, NumberStyles.Any, CultureInfo.InvariantCulture, out var lat) ||
            !double.TryParse(longitude, NumberStyles.Any, CultureInfo.InvariantCulture, out var lon))
        {
            return "laborious";
        }

        if (SpecialAreaOne.Contains(lat, lon) || SpecialAreaTwo.Contains(lat, lon))
        {
            return "special";
        }

        if (NormalArea.Contains(lat, lon))
        {
            return "normal";
        }

        return "laborious";
    }

    private readonly record struct BoundingBox(double Lon1, double Lat1, double Lon2, double Lat2)
    {
        public bool Contains(double lat, double lon)
        {
            var minLon = Math.Min(Lon1, Lon2);
            var maxLon = Math.Max(Lon1, Lon2);
            var minLat = Math.Min(Lat1, Lat2);
            var maxLat = Math.Max(Lat1, Lat2);

            return lon >= minLon &&
                   lon <= maxLon &&
                   lat >= minLat &&
                   lat <= maxLat;
        }
    }
}
