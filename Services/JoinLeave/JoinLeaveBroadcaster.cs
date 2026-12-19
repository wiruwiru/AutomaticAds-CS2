using CounterStrikeSharp.API;

using AutomaticAds.Managers;
using AutomaticAds.Models;
using AutomaticAds.Services.Messages;
using AutomaticAds.Utils;

namespace AutomaticAds.Services.JoinLeave;

public class JoinLeaveBroadcaster
{
    private const string LogCategory = "JoinLeave";

    private readonly MessageFormatter _formatter;
    private readonly PlayerInfoManager _playerInfo;

    public JoinLeaveBroadcaster(MessageFormatter formatter, PlayerInfoManager playerInfo)
    {
        _formatter = formatter;
        _playerInfo = playerInfo;
    }

    public void Broadcast(LocalizedText text, PlayerInfo subject, ulong? excludedSteamId)
    {
        foreach (var target in Utilities.GetPlayers().GetValidPlayers())
        {
            if (target.SteamID == excludedSteamId) continue;

            try
            {
                var context = new MessageContext(subject, _playerInfo.FindLanguage(target));
                string message = _formatter.Format(text, context);
                if (!string.IsNullOrWhiteSpace(message)) target.PrintToChat(message);
            }
            catch (Exception exception)
            {
                Logger.LogError(LogCategory, $"Error sending a join/leave message to {target.PlayerName}: {exception.Message}");
            }
        }
    }
}
