using System.Text.Json.Serialization;

namespace AutomaticAds.Models.Panorama;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum PanoramaTheme
{
    Dark,
    Light
}
