using CounterStrikeSharp.API.Core;

using AutomaticAds.Models;
using AutomaticAds.Models.Panorama;
using AutomaticAds.Services.Panorama;
using AutomaticAds.Utils;

namespace AutomaticAds.Services.Display;

public class MessageDisplay
{
    private const string LogCategory = "Display";

    private readonly CenterHtmlService _centerHtml;
    private readonly PanoramaService _panorama;

    public MessageDisplay(CenterHtmlService centerHtml, PanoramaService panorama)
    {
        _centerHtml = centerHtml;
        _panorama = panorama;
    }

    public void Show(CCSPlayerController player, string message, DisplayRequest request)
    {
        if (!player.IsValidPlayer() || string.IsNullOrWhiteSpace(message)) return;

        try
        {
            ShowByType(player, message, request);
        }
        catch (Exception exception)
        {
            Logger.LogError(LogCategory, $"Error showing a message to {player.PlayerName}: {exception.Message}");
        }
    }

    public void PlaySound(CCSPlayerController player, string soundName)
    {
        if (!player.IsValidPlayer() || string.IsNullOrWhiteSpace(soundName)) return;

        try
        {
            player.ExecuteClientCommand($"play {soundName}");
        }
        catch (Exception exception)
        {
            Logger.LogError(LogCategory, $"Error playing a sound to {player.PlayerName}: {exception.Message}");
        }
    }

    private static PanoramaNotification CreateNotification(string message, DisplayRequest request)
    {
        return new PanoramaNotification(PlainText.FromChat(request.Title), PlainText.FromChat(message), request.Position, request.DisplayTime);
    }

    private void ShowByType(CCSPlayerController player, string message, DisplayRequest request)
    {
        switch (request.Type)
        {
            case DisplayType.Center:
                player.PrintToCenterAlert(message);
                break;
            case DisplayType.CenterHtml:
                _centerHtml.Start(player, message, request);
                break;
            case DisplayType.Panorama:
                _panorama.Show(player, CreateNotification(message, request));
                break;
            default:
                player.PrintToChat(message);
                break;
        }
    }
}
