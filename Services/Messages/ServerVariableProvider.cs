using CounterStrikeSharp.API;
using CounterStrikeSharp.API.Modules.Admin;
using CounterStrikeSharp.API.Modules.Cvars;

using AutomaticAds.Configs;
using AutomaticAds.Managers;
using AutomaticAds.Utils;

namespace AutomaticAds.Services.Messages;

public class ServerVariableProvider
{
    private const string LogCategory = "Messages";
    private const double CacheSeconds = 5;
    private const string UnknownAddress = "Unknown:27015";
    private const string DefaultPort = "27015";
    private const string NoAdmins = "None";

    private readonly BaseConfig _config;
    private readonly MapStateManager _mapState;
    private Dictionary<string, string> _cachedVariables = new();
    private DateTime _lastUpdate = DateTime.MinValue;

    public ServerVariableProvider(BaseConfig config, MapStateManager mapState)
    {
        _config = config;
        _mapState = mapState;
    }

    public IReadOnlyDictionary<string, string> GetVariables()
    {
        bool isCacheFresh = (DateTime.Now - _lastUpdate).TotalSeconds <= CacheSeconds && _cachedVariables.Count > 0;
        if (isCacheFresh) return _cachedVariables;

        try
        {
            _cachedVariables = ReadVariables();
            _lastUpdate = DateTime.Now;
        }
        catch (Exception exception)
        {
            Logger.LogError(LogCategory, $"Error updating server variables: {exception.Message}");
            if (_cachedVariables.Count == 0) _cachedVariables = CreateFallbackVariables();
        }

        return _cachedVariables;
    }

    private Dictionary<string, string> ReadVariables()
    {
        var variables = CreateFallbackVariables();
        variables["{map}"] = _mapState.CurrentMap;
        variables["{players}"] = Utilities.GetPlayers().Count(p => p.IsValid && !p.IsBot && !p.IsHLTV).ToString();
        variables["{maxplayers}"] = Server.MaxPlayers.ToString();
        AddAddressVariables(variables);
        AddAdminVariables(variables);
        return variables;
    }

    private static void AddAddressVariables(Dictionary<string, string> variables)
    {
        var ipConVar = ConVar<string>.Find("ip");
        var portConVar = ConVar<int>.Find("hostport");
        var hostnameConVar = ConVar<string>.Find("hostname");

        if (ipConVar != null && portConVar != null)
        {
            variables["{ip}"] = $"{ipConVar.ValueAsString}:{portConVar.ValueAsString}";
            variables["{port}"] = portConVar.ValueAsString;
        }

        if (hostnameConVar != null) variables["{hostname}"] = hostnameConVar.ValueAsString;
    }

    private void AddAdminVariables(Dictionary<string, string> variables)
    {
        var adminNames = FindAdminNames();
        variables["{admincount}"] = adminNames.Count.ToString();
        variables["{adminnames}"] = adminNames.Count > 0 ? string.Join(", ", adminNames) : NoAdmins;
    }

    private List<string> FindAdminNames()
    {
        string adminFlag = _config.AdminFlag ?? "@css/generic";
        return Utilities.GetPlayers()
            .Where(player => player.IsValidPlayer() && AdminManager.PlayerHasPermissions(player, adminFlag))
            .Select(player => player.PlayerName ?? Constants.ErrorMessages.Unknown)
            .ToList();
    }

    private static Dictionary<string, string> CreateFallbackVariables()
    {
        return new Dictionary<string, string>
        {
            { "{ip}", UnknownAddress },
            { "{port}", DefaultPort },
            { "{hostname}", Constants.ErrorMessages.Unknown },
            { "{map}", Server.MapName ?? Constants.ErrorMessages.Unknown },
            { "{time}", DateTime.Now.ToString("HH:mm") },
            { "{date}", DateTime.Now.ToString("yyyy-MM-dd") },
            { "{players}", "0" },
            { "{maxplayers}", "0" },
            { "{admincount}", "0" },
            { "{adminnames}", NoAdmins }
        };
    }
}
