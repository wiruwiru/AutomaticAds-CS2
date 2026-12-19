using System.Text.Json.Serialization;

namespace AutomaticAds.Models.Panorama;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum PanoramaSize
{
    Small,
    Medium,
    Large
}
