using System.Text.Json.Serialization;

namespace AutomaticAds.Models;

[JsonConverter(typeof(LocalizedTextJsonConverter))]
public sealed class LocalizedText
{
    private const string FallbackLanguage = "en";

    private LocalizedText(string? singleText, IReadOnlyList<KeyValuePair<string, string>> translations)
    {
        SingleText = singleText;
        Translations = translations;
    }

    public string? SingleText { get; }
    public IReadOnlyList<KeyValuePair<string, string>> Translations { get; }

    public bool IsEmpty => string.IsNullOrWhiteSpace(Resolve(FallbackLanguage));

    public static LocalizedText FromText(string text) => new(text, []);

    public static LocalizedText FromTranslations(IReadOnlyList<KeyValuePair<string, string>> translations) => new(null, translations);

    public string Resolve(string languageCode)
    {
        if (SingleText != null) return SingleText;

        return FindTranslation(languageCode)
            ?? FindTranslation(FallbackLanguage)
            ?? Translations.FirstOrDefault().Value
            ?? string.Empty;
    }

    private string? FindTranslation(string languageCode)
    {
        foreach (var translation in Translations)
        {
            if (translation.Key == languageCode) return translation.Value;
        }
        return null;
    }
}
