using System.Globalization;
using System.Text;
using BackendChallenge.Application.Abstractions;

namespace BackendChallenge.Application.Services;

public sealed class RegionResolver : IRegionResolver
{
    private static readonly IReadOnlyDictionary<string, string> StateToRegion = new Dictionary<string, string>
    {
        ["acre"] = "norte",
        ["amapa"] = "norte",
        ["amazonas"] = "norte",
        ["para"] = "norte",
        ["rondonia"] = "norte",
        ["roraima"] = "norte",
        ["tocantins"] = "norte",

        ["alagoas"] = "nordeste",
        ["bahia"] = "nordeste",
        ["ceara"] = "nordeste",
        ["maranhao"] = "nordeste",
        ["paraiba"] = "nordeste",
        ["pernambuco"] = "nordeste",
        ["piaui"] = "nordeste",
        ["rio grande do norte"] = "nordeste",
        ["sergipe"] = "nordeste",

        ["distrito federal"] = "centro-oeste",
        ["goias"] = "centro-oeste",
        ["mato grosso"] = "centro-oeste",
        ["mato grosso do sul"] = "centro-oeste",

        ["espirito santo"] = "sudeste",
        ["minas gerais"] = "sudeste",
        ["rio de janeiro"] = "sudeste",
        ["sao paulo"] = "sudeste",

        ["parana"] = "sul",
        ["rio grande do sul"] = "sul",
        ["santa catarina"] = "sul"
    };

    public string Resolve(string state)
    {
        var normalizedState = Normalize(state);

        if (StateToRegion.TryGetValue(normalizedState, out var region))
        {
            return region;
        }

        throw new ArgumentOutOfRangeException(nameof(state), $"State '{state}' is not mapped to a Brazilian region.");
    }

    public static string Normalize(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return string.Empty;
        }

        var normalized = value.Trim().ToLowerInvariant().Normalize(NormalizationForm.FormD);
        var builder = new StringBuilder();

        foreach (var character in normalized)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(character) != UnicodeCategory.NonSpacingMark)
            {
                builder.Append(character);
            }
        }

        return builder
            .ToString()
            .Normalize(NormalizationForm.FormC)
            .Replace("  ", " ");
    }
}
