using AutomaticAds.Configs;

namespace AutomaticAds.Utils;

public static class ConfigValidator
{
    public static void ValidateConfig(BaseConfig config)
    {
        config.Ads.Interval = ClampInterval(config.Ads.Interval);
        foreach (var ad in config.Ads.List)
        {
            ad.Interval = ClampInterval(ad.Interval ?? config.Ads.Interval);
            ad.Commands = ad.Commands?.Distinct().ToList();
        }

        config.CenterHtml.DisplayTime = ClampDisplayTime(config.CenterHtml.DisplayTime);
        if (config.Prefix.Length > Constants.MaxPrefixLength) config.Prefix = Constants.DefaultPrefix;
    }

    private static float ClampInterval(float interval) => Math.Clamp(interval, Constants.MinInterval, Constants.MaxInterval);

    private static float ClampDisplayTime(float seconds) => Math.Clamp(seconds, Constants.MinDisplayTime, Constants.MaxDisplayTime);
}
