namespace AutomaticAds.Utils;

public static class MapMatcher
{
    private const string Wildcard = "*";

    public static bool Matches(string currentMap, string? configuredMap)
    {
        string effectiveMap = configuredMap ?? Constants.AllMapsKeyword;

        if (effectiveMap == Constants.AllMapsKeyword) return true;

        if (effectiveMap.EndsWith(Wildcard))
            return currentMap.StartsWith(effectiveMap.Replace(Wildcard, string.Empty));

        return currentMap.Equals(effectiveMap, StringComparison.OrdinalIgnoreCase);
    }
}
