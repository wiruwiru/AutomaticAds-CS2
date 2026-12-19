namespace AutomaticAds.Services.Display;

internal sealed record ActiveCenterHtml(string Html, DateTime StartedAt, bool IsOnDeath)
{
    public DateTime LastDrawnAt { get; set; }
}
