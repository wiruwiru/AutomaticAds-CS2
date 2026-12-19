using AutomaticAds.Configs;

namespace AutomaticAds.Services.Ads;

public class AdIntervalTracker
{
    private readonly Dictionary<AdConfig, DateTime> _lastSentAt = new();

    public bool IsElapsed(AdConfig ad, DateTime now)
    {
        if (!_lastSentAt.TryGetValue(ad, out var lastSentAt)) return true;

        return (int)(now - lastSentAt).TotalSeconds >= ad.Interval.GetValueOrDefault();
    }

    public void MarkSent(AdConfig ad, DateTime now) => _lastSentAt[ad] = now;

    public void Clear() => _lastSentAt.Clear();
}
