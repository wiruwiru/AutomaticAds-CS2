using CounterStrikeSharp.API.Core;

using AutomaticAds.Configs;
using AutomaticAds.Services.Ads;
using AutomaticAds.Utils;

namespace AutomaticAds.Commands.Player;

public class TriggerAdCommands(BasePlugin plugin, BaseConfig config, AdDelivery delivery)
{
    private readonly BasePlugin _plugin = plugin;
    private readonly BaseConfig _config = config;
    private readonly AdDelivery _delivery = delivery;

    public void Register()
    {
        foreach (var ad in _config.Ads.List.Where(ad => ad.Commands?.Count > 0))
        {
            foreach (string command in ad.Commands!)
            {
                _plugin.AddCommand(command, $"Sends the advertisement '{command}' to the user using the command.",
                    (player, _) => SendTo(player, ad));
            }
        }
    }

    private void SendTo(CCSPlayerController? player, AdConfig ad)
    {
        if (player.IsValidPlayer()) _delivery.Send(player!, ad);
    }
}
