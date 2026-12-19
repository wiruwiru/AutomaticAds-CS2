using CounterStrikeSharp.API;
using CounterStrikeSharp.API.Core;

using AutomaticAds.Configs;
using AutomaticAds.Managers;

namespace AutomaticAds.Services.JoinLeave;

public class JoinLeaveService : FeatureService
{
    private const string FeatureName = "JoinLeave";

    private readonly BaseConfig _config;
    private readonly PlayerInfoManager _playerInfo;
    private readonly JoinLeaveBroadcaster _broadcaster;

    public JoinLeaveService(BaseConfig config, PlayerInfoManager playerInfo, JoinLeaveBroadcaster broadcaster, BasePlugin plugin) : base(FeatureName, plugin)
    {
        _config = config;
        _playerInfo = playerInfo;
        _broadcaster = broadcaster;
    }

    // NOTE: v1 accepted a list of join/leave messages but only ever used the first entry
    private JoinLeaveConfig? Messages => _config.JoinLeave.FirstOrDefault();

    public void OnPlayerConnected(CCSPlayerController player)
    {
        var messages = Messages;
        if (!IsEnabled || messages == null || messages.JoinMessage.IsEmpty) return;

        RunGuarded(() => _broadcaster.Broadcast(messages.JoinMessage, _playerInfo.GetInfo(player), null));
    }

    public void OnPlayerDisconnected(CCSPlayerController player)
    {
        var messages = Messages;
        if (!IsEnabled || messages == null || messages.LeaveMessage.IsEmpty) return;

        var subject = _playerInfo.GetInfo(player);
        ulong steamId = player.SteamID;
        // NOTE: Deferred so the leaving player is no longer counted in {players}
        Server.NextFrame(() => RunGuarded(() => _broadcaster.Broadcast(messages.LeaveMessage, subject, steamId)));
    }

    public void SuppressDefaultDisconnectMessage(GameEventInfo info)
    {
        if (IsEnabled) info.DontBroadcast = true;
    }
}
