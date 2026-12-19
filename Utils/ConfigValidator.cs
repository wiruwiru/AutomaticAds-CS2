using AutomaticAds.Configs;

namespace AutomaticAds.Utils;

public static class ConfigValidator
{
    private const float DefaultCenterHtmlDisplayTime = 5.0f;

    public static void ValidateConfig(BaseConfig config)
    {
        config.GlobalInterval = ClampInterval(config.GlobalInterval);
        foreach (var ad in config.Ads)
        {
            ValidateAd(ad, config.GlobalInterval);
        }

        if (config.ChatPrefix.Length > Constants.MaxPrefixLength) config.ChatPrefix = Constants.DefaultPrefix;
        if (string.IsNullOrWhiteSpace(config.GlobalPlaySound)) config.GlobalPlaySound = string.Empty;
        if (config.centerHtmlDisplayTime <= 0) config.centerHtmlDisplayTime = DefaultCenterHtmlDisplayTime;
    }

    private static void ValidateAd(AdConfig ad, float globalInterval)
    {
        if (ad.IntervalRaw.HasValue) ad.IntervalRaw = ClampInterval(ad.IntervalRaw.Value);
        ad.Interval = ad.GetEffectiveInterval(globalInterval);
        ad.TriggerAd = ad.TriggerAd?.Distinct().ToList();
    }

    private static float ClampInterval(float interval) => Math.Clamp(interval, Constants.MinInterval, Constants.MaxInterval);
}
