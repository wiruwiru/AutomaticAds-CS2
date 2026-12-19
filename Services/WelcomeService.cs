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

        foreach (var welcome in _config.Welcome.Messages)
        {
            if (welcome.Message.IsEmpty || !player.CanViewMessage(welcome.ViewFlag, welcome.ExcludeFlag)) continue;

            ulong steamId = player.SteamID;
            AddTimer(_config.Welcome.Delay, () => SendWelcome(steamId, welcome));
        }
    }

    public void OnPlayerDisconnected(CCSPlayerController player) => _welcomedPlayers.Remove(player.SteamID);

    protected override void OnDisable() => _welcomedPlayers.Clear();

    private void SendWelcome(ulong steamId, WelcomeMessageConfig welcome)
    {
        var player = Utilities.GetPlayerFromSteamId(steamId);
        if (!player.IsValidPlayer()) return;

        string message = _formatter.Format(welcome.Message, _playerInfo.CreateContext(player!));
        if (string.IsNullOrWhiteSpace(message)) return;

        _display.Show(player!, message, DisplayRequest.Chat);
        if (welcome.PlaySound && !string.IsNullOrWhiteSpace(_config.Ads.Sound))
            _display.PlaySound(player!, _config.Ads.Sound);
    }
}
