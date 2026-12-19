using System.Text.Json.Serialization;

using AutomaticAds.Models;
using AutomaticAds.Models.Panorama;

namespace AutomaticAds.Configs;

public class AdConfig
{
    [JsonPropertyName("Message")]
    public LocalizedText Message { get; set; } = LocalizedText.FromText(string.Empty);

    [JsonPropertyName("Title")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public LocalizedText? Title { get; set; } = null;

    [JsonPropertyName("DisplayType")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public DisplayType DisplayType { get; set; } = DisplayType.Chat;

    [JsonPropertyName("DisplayTime")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public float? DisplayTime { get; set; } = null;

    [JsonPropertyName("Position")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public PanoramaPosition? Position { get; set; } = null;

    [JsonPropertyName("Interval")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public float? Interval { get; set; } = null;

    [JsonPropertyName("Map")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Map { get; set; } = null;

    [JsonPropertyName("ViewFlag")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ViewFlag { get; set; } = null;

    [JsonPropertyName("ExcludeFlag")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ExcludeFlag { get; set; } = null;

    [JsonPropertyName("OnlyInWarmup")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public bool OnlyInWarmup { get; set; } = false;

    [JsonPropertyName("OnlySpectators")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public bool OnlySpectators { get; set; } = false;

    [JsonPropertyName("OnDeath")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public bool OnDeath { get; set; } = false;

    [JsonPropertyName("Commands")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public List<string>? Commands { get; set; } = null;

    [JsonPropertyName("SendAutomatically")]
    public bool SendAutomatically { get; set; } = true;

    [JsonPropertyName("IgnoreOrder")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public bool IgnoreOrder { get; set; } = false;

    [JsonPropertyName("Sound")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Sound { get; set; } = null;

    [JsonPropertyName("PlaySound")]
    public bool PlaySound { get; set; } = true;
}
