namespace AutomaticAds.Utils;

public static class LanguageResolver
{
    public static string Resolve(string? countryCode, string defaultLanguage)
    {
        if (string.IsNullOrEmpty(countryCode) || countryCode == Constants.ErrorMessages.Unknown) return defaultLanguage;

        return CountryLanguages.Find(countryCode);
    }
}
