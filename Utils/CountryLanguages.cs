namespace AutomaticAds.Utils;

public static class CountryLanguages
{
    private const string FallbackLanguage = "en";

    // NOTE: Countries missing here fall back to English, so English-speaking countries are not listed
    private static readonly Dictionary<string, string> CountriesByLanguage = new()
    {
        { "fr", "BF BI BJ BL CD CF CG CI CM DJ FR GA GF GN GP HT LU MC MF ML MQ NC NE PF PM RE SN TD TF TG WF YT" },
        { "ar", "AE BH DZ EG EH IQ JO KM KW LB LY MA MR OM PS QA SA SD SY TN YE" },
        { "es", "AR BO CL CO CR CU DO EC ES GQ GT HN MX NI PA PE PR PY SV UY VE" },
        { "pt", "AO BR CV GW MZ PT ST TL" },
        { "nl", "AW BE BQ CW NL SR SX" },
        { "de", "AT CH DE LI" },
        { "zh", "CN HK MO TW" },
        { "it", "IT SM VA" },
        { "no", "BV NO SJ" },
        { "el", "CY GR" },
        { "fa", "AF IR" },
        { "ko", "KP KR" },
        { "ms", "BN MY" },
        { "ro", "MD RO" },
        { "sr", "ME RS" },
        { "sv", "AX SE" },
        { "sw", "KE TZ" },
        { "am", "ET" },
        { "az", "AZ" },
        { "be", "BY" },
        { "bg", "BG" },
        { "bn", "BD" },
        { "bs", "BA" },
        { "ca", "AD" },
        { "cs", "CZ" },
        { "da", "DK" },
        { "dv", "MV" },
        { "dz", "BT" },
        { "et", "EE" },
        { "fi", "FI" },
        { "fo", "FO" },
        { "he", "IL" },
        { "hi", "IN" },
        { "hr", "HR" },
        { "hu", "HU" },
        { "hy", "AM" },
        { "id", "ID" },
        { "is", "IS" },
        { "ja", "JP" },
        { "ka", "GE" },
        { "kk", "KZ" },
        { "kl", "GL" },
        { "km", "KH" },
        { "ky", "KG" },
        { "lo", "LA" },
        { "lt", "LT" },
        { "lv", "LV" },
        { "mg", "MG" },
        { "mk", "MK" },
        { "mn", "MN" },
        { "mt", "MT" },
        { "my", "MM" },
        { "ne", "NP" },
        { "pl", "PL" },
        { "ru", "RU" },
        { "rw", "RW" },
        { "si", "LK" },
        { "sk", "SK" },
        { "sl", "SI" },
        { "sm", "WS" },
        { "so", "SO" },
        { "sq", "AL" },
        { "tg", "TJ" },
        { "th", "TH" },
        { "ti", "ER" },
        { "tk", "TM" },
        { "tr", "TR" },
        { "uk", "UA" },
        { "ur", "PK" },
        { "uz", "UZ" },
        { "vi", "VN" }
    };

    private static readonly Dictionary<string, string> LanguageByCountry = CountriesByLanguage
        .SelectMany(entry => entry.Value.Split(' ').Select(country => (country, language: entry.Key)))
        .ToDictionary(pair => pair.country, pair => pair.language);

    public static string Find(string countryCode)
    {
        if (string.IsNullOrWhiteSpace(countryCode)) return FallbackLanguage;

        return LanguageByCountry.GetValueOrDefault(countryCode.ToUpperInvariant(), FallbackLanguage);
    }
}
