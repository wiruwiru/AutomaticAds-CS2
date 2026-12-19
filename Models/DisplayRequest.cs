using AutomaticAds.Models.Panorama;

namespace AutomaticAds.Models;

public sealed record DisplayRequest(DisplayType Type, bool IsOnDeath, float DisplayTime, string Title, PanoramaPosition Position)
{
    public static DisplayRequest Chat { get; } = new(DisplayType.Chat, false, 0f, string.Empty, PanoramaPosition.TopRight);
}
