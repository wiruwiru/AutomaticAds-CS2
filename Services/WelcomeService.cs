using CounterStrikeSharp.API;
using CounterStrikeSharp.API.Core;

using AutomaticAds.Configs;
using AutomaticAds.Managers;
using AutomaticAds.Models;
using AutomaticAds.Services.Display;
using AutomaticAds.Services.Messages;
using AutomaticAds.Utils;

namespace AutomaticAds.Services;

public class WelcomeService : FeatureService
{
    private const string FeatureName = "Welcome";

    private readonly BaseConfig _config;
    private readonly MessageFormatter _formatter;
    private readonly PlayerInfoManager _playerInfo;
    private readonly MessageDisplay _display;
    private readonly HashSet<ulong> _welcomedPlayers = new();

    public WelcomeService(BaseConfig config, MessageFormatter formatter, PlayerInfoManager playerInfo, MessageDisplay display, BasePlugin plugin) : base(FeatureName, plugin)
    {
        _config = config;
        _formatter = formatter;
        _playerInfo = playerInfo;
        _display = display;
    }

    public void OnPlayerConnected(CCSPlayerController player)
    {
        if (!IsEnabled || player.IsBot || !_welcomedPlayers.Add(player.SteamID)) return;

        foreach (var welcome in _config.Welcome)
        {
            if (welcome.WelcomeMessage.IsEmpty || !player.CanViewMessage(welcome.ViewFlag, welcome.ExcludeFlag)) continue;

            ulong steamId = player.SteamID;
            AddTimer(_config.WelcomeDelay, () => SendWelcome(steamId, welcome));
        }
    }

    public void OnPlayerDisconnected(CCSPlayerController player) => _welcomedPlayers.Remove(player.SteamID);

    protected override void OnEnable()
    {
    }

    protected override void OnDisable() => _welcomedPlayers.Clear();

    private void SendWelcome(ulong steamId, WelcomeConfig welcome)
    {
        var player = Utilities.GetPlayerFromSteamId(steamId);
        if (!player.IsValidPlayer()) return;

        string message = _formatter.Format(welcome.WelcomeMessage, _playerInfo.CreateContext(player!));
        if (string.IsNullOrWhiteSpace(message)) return;

        _display.Show(player!, message, DisplayRequest.Chat);
        if (!welcome.DisableSound && !string.IsNullOrWhiteSpace(_config.GlobalPlaySound))
            _display.PlaySound(player!, _config.GlobalPlaySound);
    }
}
