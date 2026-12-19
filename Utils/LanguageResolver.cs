namespace AutomaticAds.Utils;

public static class LanguageResolver
{
    public static string Resolve(string? countryCode, string defaultLanguage)
    {
        if (string.IsNullOrEmpty(countryCode)) return defaultLanguage;

        return CountryMapping.GetCountryLanguage(countryCode);
    }
}
