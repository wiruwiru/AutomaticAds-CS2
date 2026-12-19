using CounterStrikeSharp.API.Core.Translations;

using AutomaticAds.Configs;
using AutomaticAds.Models;
using AutomaticAds.Utils;

namespace AutomaticAds.Services.Messages;

public class MessageFormatter
{
    private const string PrefixVariable = "{prefix}";
    private const string ParagraphSeparator = "\u2029";

    private readonly BaseConfig _config;
    private readonly ServerVariableProvider _variables;

    public MessageFormatter(BaseConfig config, ServerVariableProvider variables)
    {
        _config = config;
        _variables = variables;
    }

    public string FormatPrefix() => Compose(_config.Prefix, string.Empty, _variables.GetVariables(_config.Prefix), null);

    public string Format(LocalizedText text, MessageContext context)
    {
        string message = text.Resolve(context.LanguageCode, _config.Language.Default);
        if (string.IsNullOrWhiteSpace(message)) return string.Empty;

        return Compose(message, _config.Prefix, _variables.GetVariables(message + _config.Prefix), context.Player);
    }

    internal static string Compose(string text, string prefix, IReadOnlyDictionary<string, string> variables, PlayerInfo? player)
    {
        text = text.Replace(PrefixVariable, prefix).ReplaceColorTags();
        text = ReplaceVariables(text, variables);
        if (player != null) text = ReplacePlayerVariables(text, player);
        return text.Replace("\n", ParagraphSeparator);
    }

    private static string ReplaceVariables(string text, IReadOnlyDictionary<string, string> variables)
    {
        foreach (var variable in variables)
        {
            text = text.Replace(variable.Key, variable.Value);
        }
        return text;
    }

    private static string ReplacePlayerVariables(string text, PlayerInfo player)
    {
        if (!string.IsNullOrWhiteSpace(player.Name)) text = text.Replace("{playername}", player.Name);

        return text
            .Replace("{id64}", player.SteamId)
            .Replace("{country}", player.CountryName ?? Constants.ErrorMessages.Unknown)
            .Replace("{country_code}", player.CountryCode ?? Constants.ErrorMessages.Unknown);
    }
}
