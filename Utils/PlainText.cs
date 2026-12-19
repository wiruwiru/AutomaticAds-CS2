namespace AutomaticAds.Utils;

public static class PlainText
{
    private const char ParagraphSeparator = '\u2029';
    private const char FirstPrintableCharacter = ' ';

    public static string FromChat(string formatted)
    {
        var characters = formatted
            .Replace(ParagraphSeparator, '\n')
            .Where(character => character == '\n' || character >= FirstPrintableCharacter)
            .ToArray();

        return new string(characters).Trim();
    }
}
