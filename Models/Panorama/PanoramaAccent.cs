using System.Text.Json.Serialization;

namespace AutomaticAds.Models.Panorama;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum PanoramaAccent
{
    Blue,
    Green,
    Red,
    Gold,
    Purple,
    White
}
