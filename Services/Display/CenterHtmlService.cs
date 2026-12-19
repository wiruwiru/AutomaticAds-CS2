using CounterStrikeSharp.API;
using CounterStrikeSharp.API.Core;

using AutomaticAds.Configs;

namespace AutomaticAds.Services.Display;

public class CenterHtmlService : FeatureService
{
    private const string FeatureName = "CenterHtml";
    private const double RedrawMilliseconds = 40;

    private readonly BaseConfig _config;
    private readonly Dictionary<int, ActiveCenterHtml> _activeMessages = new();
    private readonly List<int> _expiredSlots = new();

    public CenterHtmlService(BaseConfig config, BasePlugin plugin) : base(FeatureName, plugin)
    {
        _config = config;
    }

    public void Start(CCSPlayerController player, string html, bool isOnDeath)
    {
        if (!IsEnabled || !player.IsValid) return;

        var now = DateTime.Now;
        _activeMessages[player.Slot] = new ActiveCenterHtml(html, now, isOnDeath) { LastDrawnAt = now };
        player.PrintToCenterHtml(html);
    }

    public void Stop(CCSPlayerController player) => _activeMessages.Remove(player.Slot);

    public void OnPlayerSpawn(CCSPlayerController player)
    {
        if (_activeMessages.TryGetValue(player.Slot, out var message) && message.IsOnDeath)
            Stop(player);
    }

    public void OnMapEnd() => _activeMessages.Clear();

    // NOTE: CS2 clears center HTML after a moment, so active messages are redrawn until their display time ends
    public void OnTick()
    {
        if (!IsEnabled || _activeMessages.Count == 0) return;

        try
        {
            RedrawActiveMessages(DateTime.Now);
        }
        catch (Exception exception)
        {
            DisableAfterError(exception);
        }
    }

    protected override void OnEnable()
    {
    }

    protected override void OnDisable() => _activeMessages.Clear();

    private void RedrawActiveMessages(DateTime now)
    {
        foreach (var player in Utilities.GetPlayers())
        {
            if (!player.IsValid || player.IsBot) continue;
            if (!_activeMessages.TryGetValue(player.Slot, out var message)) continue;

            RedrawOrExpire(player, message, now);
        }

        foreach (int slot in _expiredSlots)
        {
            _activeMessages.Remove(slot);
        }
        _expiredSlots.Clear();
    }

    private void RedrawOrExpire(CCSPlayerController player, ActiveCenterHtml message, DateTime now)
    {
        if ((now - message.StartedAt).TotalSeconds >= _config.centerHtmlDisplayTime)
        {
            _expiredSlots.Add(player.Slot);
            return;
        }

        if ((now - message.LastDrawnAt).TotalMilliseconds < RedrawMilliseconds) return;

        player.PrintToCenterHtml(message.Html);
        message.LastDrawnAt = now;
    }
}
