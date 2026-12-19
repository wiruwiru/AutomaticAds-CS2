namespace AutomaticAds.Models;

public sealed record DisplayRequest(DisplayType Type, float PositionX, float PositionY, bool IsOnDeath)
{
    public static DisplayRequest Chat { get; } = new(DisplayType.Chat, 0f, 0f, false);
}
