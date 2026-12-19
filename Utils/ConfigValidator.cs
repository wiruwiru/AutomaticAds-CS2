using AutomaticAds.Configs;
using AutomaticAds.Models;

namespace AutomaticAds.Utils;

public static class ConfigValidator
{
    public static void ValidateConfig(BaseConfig config)
    {
        config.Ads.Interval = ClampInterval(config.Ads.Interval);
        config.CenterHtml.DisplayTime = ClampDisplayTime(config.CenterHtml.DisplayTime);
        config.Panorama.DisplayTime = ClampDisplayTime(config.Panorama.DisplayTime);
        foreach (var ad in config.Ads.List)
        {
            ValidateAd(ad, config);
        }

        if (config.Prefix.Length > Constants.MaxPrefixLength) config.Prefix = Constants.DefaultPrefix;
    }

    private static void ValidateAd(AdConfig ad, BaseConfig config)
    {
        ad.Interval = ClampInterval(ad.Interval ?? config.Ads.Interval);
        ad.Commands = ad.Commands?.Distinct().ToList();
        if (ad.DisplayType == DisplayType.CenterHtml)
            ad.DisplayTime = ClampDisplayTime(ad.DisplayTime ?? config.CenterHtml.DisplayTime);
        if (ad.DisplayType == DisplayType.Panorama)
            ValidatePanoramaAd(ad, config.Panorama);
    }

    private static void ValidatePanoramaAd(AdConfig ad, PanoramaConfig panorama)
    {
        ad.DisplayTime = ClampDisplayTime(ad.DisplayTime ?? panorama.DisplayTime);
        ad.Position ??= panorama.Position;
    }

    private static float ClampInterval(float interval) => Math.Clamp(interval, Constants.MinInterval, Constants.MaxInterval);

    private static float ClampDisplayTime(float seconds) => Math.Clamp(seconds, Constants.MinDisplayTime, Constants.MaxDisplayTime);
}
