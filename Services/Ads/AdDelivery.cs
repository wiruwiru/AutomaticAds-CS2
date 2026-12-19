using CounterStrikeSharp.API.Core;

using AutomaticAds.Configs;
using AutomaticAds.Managers;
using AutomaticAds.Models;
using AutomaticAds.Services.Display;
using AutomaticAds.Services.Messages;
using AutomaticAds.Utils;

namespace AutomaticAds.Services.Ads;

public class AdDelivery
{
    private const string LogCategory = "Ads";

    private readonly BaseConfig _config;
    private readonly MessageFormatter _formatter;
    private readonly PlayerInfoManager _playerInfo;
    private readonly MessageDisplay _display;

    public AdDelivery(BaseConfig config, MessageFormatter formatter, PlayerInfoManager playerInfo, MessageDisplay display)
    {
        _config = config;
        _formatter = formatter;
        _playerInfo = playerInfo;
        _display = display;
    }

    public void Send(CCSPlayerController player, AdConfig ad)
    {
        try
        {
            var context = _playerInfo.CreateContext(player);
            string message = _formatter.Format(ad.Message, context);
            if (string.IsNullOrWhiteSpace(message)) return;

            _display.Show(player, message, CreateRequest(ad, context));
            PlaySound(player, ad);
        }
        catch (Exception exception)
        {
            Logger.LogError(LogCategory, $"Error sending an ad to {player.PlayerName}: {exception.Message}");
        }
    }

    private DisplayRequest CreateRequest(AdConfig ad, MessageContext context)
    {
        string title = ad.Title == null ? string.Empty : _formatter.Format(ad.Title, context);
        var position = ad.Position ?? _config.Panorama.Position;
        return new DisplayRequest(ad.DisplayType, ad.OnDeath, ad.DisplayTime.GetValueOrDefault(), title, position);
    }

    private void PlaySound(CCSPlayerController player, AdConfig ad)
    {
        string sound = ad.Sound ?? _config.Ads.Sound;
        if (!ad.PlaySound || string.IsNullOrWhiteSpace(sound)) return;

        _display.PlaySound(player, sound);
    }
}
