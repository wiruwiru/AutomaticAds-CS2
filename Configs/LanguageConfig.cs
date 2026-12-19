using System.Text.Json.Serialization;

namespace AutomaticAds.Configs;

public class LanguageConfig
{
    [JsonPropertyName("Enabled")]
    public bool Enabled { get; set; } = true;

    [JsonPropertyName("Default")]
    public string Default { get; set; } = "en";
}
