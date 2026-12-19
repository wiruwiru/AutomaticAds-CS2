namespace AutomaticAds.Models;

public sealed record DisplayRequest(DisplayType Type, bool IsOnDeath, float DisplayTime)
{
    public static DisplayRequest Chat { get; } = new(DisplayType.Chat, false, 0f);
}
