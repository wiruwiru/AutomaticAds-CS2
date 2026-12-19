using System.Text.Json.Serialization;

namespace AutomaticAds.Models.Panorama;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum PanoramaPosition
{
    TopLeft,
    TopCenter,
    TopRight,
    CenterLeft,
    Center,
    CenterRight,
    BottomLeft,
    BottomCenter,
    BottomRight
}
