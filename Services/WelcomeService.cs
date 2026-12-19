using CounterStrikeSharp.API.Core;

using AutomaticAds.Configs;
using AutomaticAds.Managers;
using AutomaticAds.Models;
using AutomaticAds.Services.Display;
using AutomaticAds.Services.Messages;
using AutomaticAds.Utils;

namespace AutomaticAds.Services;

public class WelcomeService
{
    private const string LogCategory = "Welcome";

    private readonly BaseConfig _config;
    private readonly MessageFormatter _messageFormatter;
    private readonly TimerManager _timerManager;
    private readonly PlayerInfoManager _playerInfo;
    private readonly MessageDisplay _display;
    private readonly HashSet<ulong> _processedPlayers = new();

    public WelcomeService(BaseConfig config, MessageFormatter messageFormatter, TimerManager timerManager, PlayerInfoManager playerInfo, MessageDisplay display)
    {
        _config = config;
        _messageFormatter = messageFormatter;
        _timerManager = timerManager;
        _playerInfo = playerInfo;
        _display = display;
    }

    public void SendWelcomeMessage(CCSPlayerController player)
    {
        if (!_config.EnableWelcomeMessage || player.IsBot)
            return;

        if (_processedPlayers.Contains(player.SteamID))
            return;

        _processedPlayers.Add(player.SteamID);

        foreach (var welcome in _config.Welcome)
        {
            ValidateWelcomeFlags(welcome);

            if (welcome.WelcomeMessage.IsEmpty)
                continue;

            if (player.CanViewMessage(welcome.ViewFlag, welcome.ExcludeFlag))
            {
                _timerManager.AddTimer(_config.WelcomeDelay, () =>
                {
                    if (!player.IsValidPlayer())
                    {
                        return;
                    }

                    SendWelcomeToPlayer(player, welcome);
                });
            }
        }
    }

    public void OnPlayerDisconnect(CCSPlayerController player)
    {
        if (player?.IsValid == true)
        {
            _processedPlayers.Remove(player.SteamID);
        }
    }

    private void ValidateWelcomeFlags(WelcomeConfig welcome)
    {
        if (string.IsNullOrWhiteSpace(welcome.ViewFlag))
        {
            welcome.ViewFlag = Utils.Constants.AllPlayersFlag;
        }

        if (string.IsNullOrWhiteSpace(welcome.ExcludeFlag))
        {
            welcome.ExcludeFlag = string.Empty;
        }
    }

    private void SendWelcomeToPlayer(CCSPlayerController player, WelcomeConfig welcome)
    {
        try
        {
            string welcomeMessage = _messageFormatter.Format(welcome.WelcomeMessage, _playerInfo.CreateContext(player));

            if (!string.IsNullOrWhiteSpace(welcomeMessage))
            {
                _display.Show(player, welcomeMessage, DisplayRequest.Chat);

                if (!welcome.DisableSound && !string.IsNullOrWhiteSpace(_config.GlobalPlaySound))
                {
                    _display.PlaySound(player, _config.GlobalPlaySound);
                }
            }
        }
        catch (Exception ex)
        {
            Logger.LogError(LogCategory, $"Error sending welcome message to player {player.PlayerName ?? "Unknown"}: {ex.Message}");
        }
    }
}
