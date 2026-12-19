using System.Text.Json.Serialization;

namespace AutomaticAds.Models;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum DisplayType
{
    Chat,
    Center,
    CenterHtml,
    Panorama
}
