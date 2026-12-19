namespace AutomaticAds.Models;

public sealed record DisplayRequest(DisplayType Type, bool IsOnDeath)
{
    public static DisplayRequest Chat { get; } = new(DisplayType.Chat, false);
}
