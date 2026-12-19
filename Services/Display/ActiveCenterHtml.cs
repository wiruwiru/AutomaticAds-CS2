namespace AutomaticAds.Services.Display;

internal sealed record ActiveCenterHtml(string Html, DateTime ExpiresAt, bool IsOnDeath)
{
    public DateTime LastDrawnAt { get; set; }
}
