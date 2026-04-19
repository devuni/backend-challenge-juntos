using System.ComponentModel.DataAnnotations;

namespace BackendChallenge.Infrastructure.Options;

public sealed class ChallengeDataOptions
{
    public const string SectionName = "ChallengeData";

    [Required]
    [Url]
    public string CsvUrl { get; set; } = "https://storage.googleapis.com/juntossomosmais-code-challenge/input-backend.csv";

    [Required]
    [Url]
    public string JsonUrl { get; set; } = "https://storage.googleapis.com/juntossomosmais-code-challenge/input-backend.json";

    [Range(1, 300)]
    public int HttpTimeoutSeconds { get; set; } = 30;
}
