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
            string message = _formatter.Format(ad.Message, _playerInfo.CreateContext(player));
            if (string.IsNullOrWhiteSpace(message)) return;

            _display.Show(player, message, CreateRequest(ad));
            PlaySound(player, ad);
        }
        catch (Exception exception)
        {
            Logger.LogError(LogCategory, $"Error sending an ad to {player.PlayerName}: {exception.Message}");
        }
    }

    private DisplayRequest CreateRequest(AdConfig ad)
    {
        return new DisplayRequest(
            ad.DisplayType,
            ad.GetEffectivePositionX(_config.GlobalPositionX),
            ad.GetEffectivePositionY(_config.GlobalPositionY),
            ad.onDead);
    }

    private void PlaySound(CCSPlayerController player, AdConfig ad)
    {
        string sound = ad.PlaySoundName ?? _config.GlobalPlaySound ?? string.Empty;
        if (ad.DisableSound || string.IsNullOrWhiteSpace(sound)) return;

        _display.PlaySound(player, sound);
    }
}
