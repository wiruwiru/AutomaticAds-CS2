using System.Text.Json.Serialization;

using AutomaticAds.Models;

namespace AutomaticAds.Configs;

public class WelcomeMessageConfig
{
    [JsonPropertyName("Message")]
    public LocalizedText Message { get; set; } = LocalizedText.FromText(string.Empty);

    [JsonPropertyName("ViewFlag")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ViewFlag { get; set; } = null;

    [JsonPropertyName("ExcludeFlag")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ExcludeFlag { get; set; } = null;

    [JsonPropertyName("PlaySound")]
    public bool PlaySound { get; set; } = true;
}
