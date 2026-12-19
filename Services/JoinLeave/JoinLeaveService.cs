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

    public void OnPlayerConnected(CCSPlayerController player)
    {
        var joinMessage = _config.JoinLeave.JoinMessage;
        if (!IsEnabled || joinMessage.IsEmpty) return;

        RunGuarded(() => _broadcaster.Broadcast(joinMessage, _playerInfo.GetInfo(player), null));
    }

    public void OnPlayerDisconnected(CCSPlayerController player)
    {
        var leaveMessage = _config.JoinLeave.LeaveMessage;
        if (!IsEnabled || leaveMessage.IsEmpty) return;

        var subject = _playerInfo.GetInfo(player);
        ulong steamId = player.SteamID;
        // NOTE: Deferred so the leaving player is no longer counted in {players}
        Server.NextFrame(() => RunGuarded(() => _broadcaster.Broadcast(leaveMessage, subject, steamId)));
    }

    public void SuppressDefaultDisconnectMessage(GameEventInfo info)
    {
        if (IsEnabled) info.DontBroadcast = true;
    }
}
