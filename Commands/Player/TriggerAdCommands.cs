using CounterStrikeSharp.API;
using CounterStrikeSharp.API.Core;

using AutomaticAds.Configs;
using AutomaticAds.Services.Ads;
using AutomaticAds.Utils;

namespace AutomaticAds.Commands.Player;

public class TriggerAdCommands
{
    private readonly BasePlugin _plugin;
    private readonly BaseConfig _config;
    private readonly AdDelivery _delivery;

    public TriggerAdCommands(BasePlugin plugin, BaseConfig config, AdDelivery delivery)
    {
        _plugin = plugin;
        _config = config;
        _delivery = delivery;
    }

    public void Register()
    {
        foreach (var ad in _config.Ads.Where(ad => ad.TriggerAd?.Count > 0))
        {
            foreach (string command in ad.TriggerAd!)
            {
                _plugin.AddCommand(command, $"Sends the advertisement '{command}' to the user using the command.",
                    (player, _) => SendTo(player, ad));
            }
        }
    }

    private void SendTo(CCSPlayerController? player, AdConfig ad)
    {
        if (!player.IsValidPlayer()) return;

        Server.NextFrame(() =>
        {
            if (player.IsValidPlayer()) _delivery.Send(player!, ad);
        });
    }
}
