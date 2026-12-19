using CounterStrikeSharp.API;
using CounterStrikeSharp.API.Modules.Admin;
using CounterStrikeSharp.API.Modules.Cvars;

using AutomaticAds.Configs;
using AutomaticAds.Utils;

namespace AutomaticAds.Services.Messages;

public class ServerVariableProvider
{
    private const string DefaultPort = "27015";
    private const string NoAdmins = "None";
    private const string DefaultAdminFlag = "@css/generic";

    private readonly BaseConfig _config;
    private readonly Dictionary<string, Func<string>> _readers;

    public ServerVariableProvider(BaseConfig config)
    {
        _config = config;
        _readers = new Dictionary<string, Func<string>>
        {
            { "{ip}", ReadAddress },
            { "{port}", ReadPort },
            { "{hostname}", () => ConVar<string>.Find("hostname")?.ValueAsString ?? Constants.ErrorMessages.Unknown },
            { "{map}", () => Server.MapName },
            { "{time}", () => DateTime.Now.ToString("HH:mm") },
            { "{date}", () => DateTime.Now.ToString("yyyy-MM-dd") },
            { "{players}", () => Utilities.GetPlayers().Count(player => !player.IsBot && !player.IsHLTV).ToString() },
            { "{maxplayers}", ReadMaxPlayers },
            { "{admincount}", () => FindAdminNames().Count.ToString() },
            { "{adminnames}", FormatAdminNames }
        };
    }

    public IReadOnlyDictionary<string, string> GetVariables(string text)
    {
        var variables = new Dictionary<string, string>();
        foreach (var (name, read) in _readers)
        {
            if (text.Contains(name)) variables[name] = read();
        }
        return variables;
    }

    private static string ReadAddress()
    {
        string ip = ConVar<string>.Find("ip")?.ValueAsString ?? Constants.ErrorMessages.Unknown;
        return $"{ip}:{ReadPort()}";
    }

    private static string ReadPort() => ConVar<int>.Find("hostport")?.ValueAsString ?? DefaultPort;

    private static string ReadMaxPlayers() => Server.MaxPlayers.ToString();

    private string FormatAdminNames()
    {
        var adminNames = FindAdminNames();
        return adminNames.Count > 0 ? string.Join(", ", adminNames) : NoAdmins;
    }

    private List<string> FindAdminNames()
    {
        string adminFlag = _config.AdminFlag ?? DefaultAdminFlag;
        return [.. Utilities.GetPlayers()
            .Where(player => player.IsValidPlayer() && AdminManager.PlayerHasPermissions(player, adminFlag))
            .Select(player => player.PlayerName)];
    }
}
