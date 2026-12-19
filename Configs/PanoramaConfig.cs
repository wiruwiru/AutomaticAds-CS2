using System.Text.Json.Serialization;

using AutomaticAds.Models.Panorama;

namespace AutomaticAds.Configs;

public class PanoramaConfig
{
    [JsonPropertyName("DisplayTime")]
    public float DisplayTime { get; set; } = 5.0f;

    [JsonPropertyName("Position")]
    public PanoramaPosition Position { get; set; } = PanoramaPosition.TopRight;

    [JsonPropertyName("Theme")]
    public PanoramaTheme Theme { get; set; } = PanoramaTheme.Dark;

    [JsonPropertyName("Accent")]
    public PanoramaAccent Accent { get; set; } = PanoramaAccent.Blue;

    [JsonPropertyName("Size")]
    public PanoramaSize Size { get; set; } = PanoramaSize.Medium;

    [JsonPropertyName("ShowProgressBar")]
    public bool ShowProgressBar { get; set; } = true;
}
