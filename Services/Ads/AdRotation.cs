using AutomaticAds.Configs;

namespace AutomaticAds.Services.Ads;

public class AdRotation(IReadOnlyList<AdConfig> ads)
{
    private readonly IReadOnlyList<AdConfig> _ads = ads;
    private int _index;

    public AdConfig Current => _ads[_index];

    public void Advance() => _index = (_index + 1) % _ads.Count;
}
