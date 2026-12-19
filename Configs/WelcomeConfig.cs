using System.Text.Json.Serialization;

using AutomaticAds.Models;

namespace AutomaticAds.Configs;

public class WelcomeConfig
{
    [JsonPropertyName("WelcomeMessage")]
    public LocalizedText WelcomeMessage { get; set; } = LocalizedText.FromText(string.Empty);

    [JsonPropertyName("viewFlag")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ViewFlag { get; set; } = null;

    [JsonPropertyName("excludeFlag")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ExcludeFlag { get; set; } = null;

    [JsonPropertyName("disableSound")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public bool DisableSound { get; set; } = false;
}
