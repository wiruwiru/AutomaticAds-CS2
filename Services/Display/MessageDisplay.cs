using CounterStrikeSharp.API;
using CounterStrikeSharp.API.Core;

using AutomaticAds.Models;
using AutomaticAds.Utils;

namespace AutomaticAds.Services.Display;

public class MessageDisplay
{
    private const string LogCategory = "Display";

    private readonly CenterHtmlService _centerHtml;
    private readonly ScreenTextService _screenText;

    public MessageDisplay(CenterHtmlService centerHtml, ScreenTextService screenText)
    {
        _centerHtml = centerHtml;
        _screenText = screenText;
    }

    public void Show(CCSPlayerController player, string message, DisplayRequest request)
    {
        if (!player.IsValidPlayer() || string.IsNullOrWhiteSpace(message)) return;

        Server.NextFrame(() => ShowNow(player, message, request));
    }

    public void PlaySound(CCSPlayerController player, string soundName)
    {
        if (!player.IsValidPlayer() || string.IsNullOrWhiteSpace(soundName)) return;

        Server.NextFrame(() => PlaySoundNow(player, soundName));
    }

    private void ShowNow(CCSPlayerController player, string message, DisplayRequest request)
    {
        if (!player.IsValidPlayer()) return;

        try
        {
            ShowByType(player, message, request);
        }
        catch (Exception exception)
        {
            Logger.LogError(LogCategory, $"Error showing a message to {player.PlayerName}: {exception.Message}");
        }
    }

    // NOTE: Screen text needs a living pawn to attach to, so dead players get the message in chat
    private void ShowByType(CCSPlayerController player, string message, DisplayRequest request)
    {
        switch (request.Type)
        {
            case DisplayType.Center:
                player.PrintToCenterAlert(message);
                break;
            case DisplayType.CenterHtml:
                _centerHtml.Start(player, message, request.IsOnDeath);
                break;
            case DisplayType.Screen when player.PawnIsAlive:
                _screenText.Show(player, message, new ScreenPosition(request.PositionX, request.PositionY));
                break;
            default:
                player.PrintToChat(message);
                break;
        }
    }

    private static void PlaySoundNow(CCSPlayerController player, string soundName)
    {
        if (!player.IsValidPlayer()) return;

        try
        {
            player.ExecuteClientCommand($"play {soundName}");
        }
        catch (Exception exception)
        {
            Logger.LogError(LogCategory, $"Error playing a sound to {player.PlayerName}: {exception.Message}");
        }
    }
}
