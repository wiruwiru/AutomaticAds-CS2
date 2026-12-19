using System.Text.Json.Serialization;

namespace AutomaticAds.Configs;

public class CenterHtmlConfig
{
    [JsonPropertyName("DisplayTime")]
    public float DisplayTime { get; set; } = 5.0f;
}
