using System.Text.Json.Serialization;

namespace AutomaticAds.Models;

[JsonConverter(typeof(LocalizedTextJsonConverter))]
public sealed class LocalizedText
{
    private LocalizedText(string? singleText, IReadOnlyList<KeyValuePair<string, string>> translations)
    {
        SingleText = singleText;
        Translations = translations;
    }

    public string? SingleText { get; }
    public IReadOnlyList<KeyValuePair<string, string>> Translations { get; }

    public bool IsEmpty => SingleText != null ? string.IsNullOrWhiteSpace(SingleText) : Translations.All(translation => string.IsNullOrWhiteSpace(translation.Value));

    public static LocalizedText FromText(string text) => new(text, []);

    public static LocalizedText FromTranslations(IReadOnlyList<KeyValuePair<string, string>> translations) => new(null, translations);

    public string Resolve(string languageCode, string fallbackLanguage)
    {
        if (SingleText != null) return SingleText;

        return FindTranslation(languageCode)
            ?? FindTranslation(fallbackLanguage)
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
