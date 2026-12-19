using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Modules.Cvars;

using AutomaticAds.Configs;
using AutomaticAds.Services.Ads;
using AutomaticAds.Utils;

namespace AutomaticAds.Commands.Player;

public class TriggerAdCommands(BasePlugin plugin, BaseConfig config, AdDelivery delivery)
{
    private const string LogCategory = "Commands";

    private readonly BasePlugin _plugin = plugin;
    private readonly BaseConfig _config = config;
    private readonly AdDelivery _delivery = delivery;

    public void Register()
    {
        foreach (var ad in _config.Ads.List.Where(ad => ad.Commands?.Count > 0))
        {
            foreach (string command in ad.Commands!)
            {
                RegisterCommand(command, ad);
            }
        }
    }

    private void RegisterCommand(string command, AdConfig ad)
    {
        if (ConVar<string>.Find(command) != null)
        {
            Logger.LogWarning(LogCategory, $"Skipping command '{command}': a ConVar with that name already exists");
            return;
        }

        _plugin.AddCommand(command, $"Sends the advertisement '{command}' to the user using the command.",
            (player, _) => SendTo(player, ad));
    }

    private void SendTo(CCSPlayerController? player, AdConfig ad)
    {
        if (player.IsValidPlayer()) _delivery.Send(player!, ad);
    }
}
