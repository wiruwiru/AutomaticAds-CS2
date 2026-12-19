using CounterStrikeSharp.API;
using CounterStrikeSharp.API.Core;

using AutomaticAds.Configs;
using AutomaticAds.Managers;
using AutomaticAds.Models;
using AutomaticAds.Services.Messages;
using AutomaticAds.Utils;

namespace AutomaticAds.Services;

public class JoinLeaveService
{
    private const string LogCategory = "JoinLeave";

    private readonly BaseConfig _config;
    private readonly MessageFormatter _messageFormatter;
    private readonly PlayerManager _playerManager;
    private readonly IIPQueryService _ipQueryService;
    private readonly HashSet<ulong> _processedJoins = new();
    private readonly HashSet<ulong> _processedLeaves = new();
    private readonly TimerManager _timerManager;

    public JoinLeaveService(BaseConfig config, MessageFormatter messageFormatter, PlayerManager playerManager, IIPQueryService ipQueryService, TimerManager timerManager)
    {
        _config = config;
        _messageFormatter = messageFormatter;
        _playerManager = playerManager;
        _ipQueryService = ipQueryService;
        _timerManager = timerManager;
    }

    public void HandlePlayerJoin(CCSPlayerController player)
    {
        if (!_config.EnableJoinLeaveMessages)
            return;

        if (!ShouldProcessJoinLeaveMessage(player))
            return;

        ulong steamId;
        string? playerName = null;
        string playerIp = string.Empty;

        try
        {
            steamId = player.SteamID;
            playerName = player.PlayerName;
            playerIp = player.GetPlayerIpAddress();
            Logger.LogDebug(LogCategory, $"HandlePlayerJoin: steamId={steamId}, name={playerName}, ip={playerIp}");
        }
        catch
        {
            return;
        }

        if (_processedJoins.Contains(steamId))
        {
            Logger.LogDebug(LogCategory, $"HandlePlayerJoin: Already processed join for {steamId}");
            return;
        }

        _processedJoins.Add(steamId);

        var joinConfig = _config.JoinLeave.FirstOrDefault();
        if (joinConfig == null || joinConfig.JoinMessage.IsEmpty)
        {
            _processedJoins.Remove(steamId);
            return;
        }

        try
        {
            PlayerInfo joiningPlayerInfo;

            if (_config.UseMultiLang)
            {
                joiningPlayerInfo = _playerManager.GetOrCreatePlayerInfo(player, _ipQueryService);
            }
            else
            {
                joiningPlayerInfo = _playerManager.GetBasicPlayerInfo(player);
                joiningPlayerInfo.CountryCode = Utils.Constants.ErrorMessages.Unknown;
                joiningPlayerInfo.CountryName = Utils.Constants.ErrorMessages.Unknown;
            }

            Logger.LogDebug(LogCategory, $"HandlePlayerJoin: Player {playerName} country={joiningPlayerInfo.CountryCode}");

            Server.NextFrame(() =>
            {
                try
                {
                    if (player.IsValidPlayer())
                    {
                        var validPlayers = _playerManager.GetValidPlayers();

                        foreach (var targetPlayer in validPlayers)
                        {
                            try
                            {
                                var targetLanguage = _playerManager.CreateContext(_playerManager.GetBasicPlayerInfo(targetPlayer)).LanguageCode;
                                string joinMessage = _messageFormatter.Format(joinConfig.JoinMessage, new MessageContext(joiningPlayerInfo, targetLanguage));
                                if (!string.IsNullOrWhiteSpace(joinMessage))
                                {
                                    targetPlayer.PrintToChat(joinMessage);
                                }
                            }
                            catch (Exception ex)
                            {
                                Logger.LogError(LogCategory, $"Error sending join message to player {targetPlayer.PlayerName ?? "Unknown"}: {ex.Message}");
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Logger.LogError(LogCategory, $"Error in HandlePlayerJoin NextFrame: {ex.Message}");
                }
                finally
                {
                    _timerManager.AddTimer(5.0f, () => _processedJoins.Remove(steamId));
                }
            });
        }
        catch (Exception ex)
        {
            Logger.LogError(LogCategory, $"Error in HandlePlayerJoin: Player '{playerName ?? "Unknown"}': {ex.Message}");
            _processedJoins.Remove(steamId);
        }
    }

    public void HandlePlayerLeave(CCSPlayerController player)
    {
        if (!_config.EnableJoinLeaveMessages)
            return;

        if (!ShouldProcessJoinLeaveMessage(player))
            return;

        ulong steamId;
        string? playerName = null;
        string playerIp = string.Empty;

        try
        {
            steamId = player.SteamID;
            playerName = player.PlayerName;
            playerIp = player.GetPlayerIpAddress();
            Logger.LogDebug(LogCategory, $"HandlePlayerLeave: steamId={steamId}, name={playerName}");
        }
        catch
        {
            return;
        }

        if (_processedLeaves.Contains(steamId))
        {
            Logger.LogDebug(LogCategory, $"HandlePlayerLeave: Already processed leave for {steamId}");
            return;
        }

        _processedLeaves.Add(steamId);

        var leaveConfig = _config.JoinLeave.FirstOrDefault();
        if (leaveConfig == null || leaveConfig.LeaveMessage.IsEmpty)
        {
            _processedLeaves.Remove(steamId);
            return;
        }

        try
        {
            PlayerInfo leavingPlayerInfo;

            if (_config.UseMultiLang)
            {
                leavingPlayerInfo = _playerManager.GetOrCreatePlayerInfo(player, _ipQueryService);
            }
            else
            {
                leavingPlayerInfo = _playerManager.GetBasicPlayerInfo(player);
                leavingPlayerInfo.CountryCode = Utils.Constants.ErrorMessages.Unknown;
                leavingPlayerInfo.CountryName = Utils.Constants.ErrorMessages.Unknown;
            }

            Server.NextFrame(() =>
            {
                try
                {
                    var validPlayers = _playerManager.GetValidPlayers().Where(p => p.SteamID != steamId).ToList();
                    foreach (var targetPlayer in validPlayers)
                    {
                        try
                        {
                            var targetLanguage = _playerManager.CreateContext(_playerManager.GetBasicPlayerInfo(targetPlayer)).LanguageCode;
                            string leaveMessage = _messageFormatter.Format(leaveConfig.LeaveMessage, new MessageContext(leavingPlayerInfo, targetLanguage));
                            if (!string.IsNullOrWhiteSpace(leaveMessage))
                            {
                                targetPlayer.PrintToChat(leaveMessage);
                            }
                        }
                        catch (Exception ex)
                        {
                            Logger.LogError(LogCategory, $"Error sending leave message to player {targetPlayer.PlayerName ?? "Unknown"}: {ex.Message}");
                        }
                    }
                }
                catch (Exception ex)
                {
                    Logger.LogError(LogCategory, $"Error in HandlePlayerLeave NextFrame: {ex.Message}");
                }
                finally
                {
                    _processedLeaves.Remove(steamId);
                }
            });
        }
        catch (Exception ex)
        {
            Logger.LogError(LogCategory, $"Error in HandlePlayerLeave: Player '{playerName ?? "Unknown"}': {ex.Message}");
            _processedLeaves.Remove(steamId);
        }
    }

    public void OnPlayerDisconnect(CCSPlayerController player)
    {
        if (player?.IsValid == true)
        {
            try
            {
                ulong steamId = player.SteamID;
                _processedJoins.Remove(steamId);
                _processedLeaves.Remove(steamId);
            }
            catch
            {
                Logger.LogError(LogCategory, $"Error processing player disconnect: Player object is invalid.");
            }
        }
    }

    private bool ShouldProcessJoinLeaveMessage(CCSPlayerController player)
    {
        return _config.JoinLeave.Any() && player.IsValidPlayer();
    }
}