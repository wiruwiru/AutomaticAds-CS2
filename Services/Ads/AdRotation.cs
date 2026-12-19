using AutomaticAds.Configs;

namespace AutomaticAds.Services.Ads;

public class AdRotation
{
    private readonly IReadOnlyList<AdConfig> _ads;
    private int _index;

    public AdRotation(IReadOnlyList<AdConfig> ads)
    {
        _ads = ads;
    }

    public AdConfig Current => _ads[_index];

    public void Advance() => _index = (_index + 1) % _ads.Count;
}
