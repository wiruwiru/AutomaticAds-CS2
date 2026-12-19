using System.Text.Json;
using System.Text.Json.Serialization;

namespace AutomaticAds.Models;

public sealed class LocalizedTextJsonConverter : JsonConverter<LocalizedText>
{
    public override LocalizedText Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var document = JsonDocument.ParseValue(ref reader);
        var element = document.RootElement;

        if (element.ValueKind == JsonValueKind.String)
            return LocalizedText.FromText(element.GetString() ?? string.Empty);

        if (element.ValueKind != JsonValueKind.Object)
            return LocalizedText.FromText(string.Empty);

        return LocalizedText.FromTranslations(ReadTranslations(element));
    }

    public override void Write(Utf8JsonWriter writer, LocalizedText value, JsonSerializerOptions options)
    {
        if (value.SingleText != null)
        {
            writer.WriteStringValue(value.SingleText);
            return;
        }

        writer.WriteStartObject();
        foreach (var translation in value.Translations)
        {
            writer.WriteString(translation.Key, translation.Value);
        }
        writer.WriteEndObject();
    }

    private static List<KeyValuePair<string, string>> ReadTranslations(JsonElement element)
    {
        var translations = new List<KeyValuePair<string, string>>();
        foreach (var property in element.EnumerateObject())
        {
            if (property.Value.ValueKind != JsonValueKind.String) continue;
            translations.Add(new(property.Name, property.Value.GetString() ?? string.Empty));
        }
        return translations;
    }
}
