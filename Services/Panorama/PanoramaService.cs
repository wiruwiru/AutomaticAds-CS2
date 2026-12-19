using CounterStrikeSharp.API;
using CounterStrikeSharp.API.Core;

using AutomaticAds.Configs;
using AutomaticAds.Models.Panorama;
using AutomaticAds.Utils;

namespace AutomaticAds.Services.Panorama;

public class PanoramaService(BaseConfig config, BasePlugin plugin) : FeatureService(LogCategory, plugin)
{
    private const string LogCategory = "Panorama";
    // NOTE: A card that leaves comes back as the peek only after its fade; removing and adding is-open closer than ~0.3 s does not reach the client
    private const float FadeSeconds = 0.3f;
    private const float MinTimerSeconds = 0.1f;

    private readonly BaseConfig _config = config;
    private readonly PanoramaLayout _layout = new();
    private readonly Dictionary<(int Slot, PanoramaPosition Position), PanoramaViewer> _viewers = [];

    public void Show(CCSPlayerController player, PanoramaNotification notification)
    {
        if (!IsEnabled || !player.IsValidPlayer()) return;

        try
        {
            Accept(player, notification);
        }
        catch (Exception exception)
        {
            Logger.LogError(LogCategory, $"Error showing a notification to {player.PlayerName}: {exception.Message}");
        }
    }

    public void Hide(CCSPlayerController player)
    {
        var layout = _layout.Find();
        foreach (var position in Enum.GetValues<PanoramaPosition>())
        {
            if (!_viewers.Remove((player.Slot, position), out var viewer) || layout == null) continue;

            PanoramaCards.Clear(new PanoramaTarget(layout, player, viewer));
        }
    }

    public void Reset()
    {
        _layout.Forget();
        _viewers.Clear();
    }

    protected override void OnDisable()
    {
        _layout.Remove();
        _viewers.Clear();
    }

    private void Accept(CCSPlayerController player, PanoramaNotification notification)
    {
        var viewer = FindOrCreateViewer(player.Slot, notification.Position);
        if (viewer.IsShowing)
        {
            Enqueue(player.Slot, viewer, notification);
            return;
        }

        var target = new PanoramaTarget(_layout.Find() ?? _layout.Spawn(_config.Panorama), player, viewer);
        PanoramaCards.Fill(target, viewer.FrontCard, notification);
        StartFront(target, notification);
    }

    private void Enqueue(int slot, PanoramaViewer viewer, PanoramaNotification notification)
    {
        if (!viewer.TryEnqueue(notification)) return;
        if (viewer.WaitingCount == 1) ScheduleBack(slot, viewer);
    }

    private void StartFront(PanoramaTarget target, PanoramaNotification notification)
    {
        PanoramaCards.MakeFront(target, target.Viewer.FrontCard);

        var step = new PanoramaStep(target.Player.Slot, target.Viewer.Position, target.Viewer.StartFront());
        ScheduleStep(step, notification.DisplayTime / PanoramaClasses.ProgressSteps);
    }

    private void ScheduleStep(PanoramaStep step, float stepSeconds)
    {
        AddTimer(stepSeconds, () => StepProgress(step, stepSeconds));
    }

    private void StepProgress(PanoramaStep step, float stepSeconds)
    {
        var target = FindTarget(step.Slot, step.Position);
        if (target == null || !target.Viewer.IsCurrent(step.Generation)) return;

        if (PanoramaCards.StepFront(target) > 0)
        {
            ScheduleStep(step, stepSeconds);
            return;
        }

        FinishFront(target);
    }

    private void FinishFront(PanoramaTarget target)
    {
        var viewer = target.Viewer;
        PanoramaCards.Close(target, viewer.FrontCard);

        bool wasBackShown = viewer.IsBackShown;
        var next = viewer.FinishFront(Server.CurrentTime + FadeSeconds);
        if (next == null) return;

        if (!wasBackShown) PanoramaCards.Fill(target, viewer.FrontCard, next);
        StartFront(target, next);
        if (viewer.WaitingCount > 0) ScheduleBack(target.Player.Slot, viewer);
    }

    private void ScheduleBack(int slot, PanoramaViewer viewer)
    {
        float delay = Math.Max(MinTimerSeconds, viewer.BackReadyAt - Server.CurrentTime);
        AddTimer(delay, () => ShowBack(slot, viewer.Position));
    }

    private void ShowBack(int slot, PanoramaPosition position)
    {
        var target = FindTarget(slot, position);
        if (target == null) return;

        var viewer = target.Viewer;
        var next = viewer.NextWaiting;
        if (!viewer.IsShowing || viewer.IsBackShown || next == null) return;
        if (Server.CurrentTime < viewer.BackReadyAt)
        {
            ScheduleBack(slot, viewer);
            return;
        }

        PanoramaCards.Fill(target, viewer.BackCard, next);
        PanoramaCards.MakeBack(target, viewer.BackCard);
        viewer.MarkBackShown();
    }

    private PanoramaTarget? FindTarget(int slot, PanoramaPosition position)
    {
        if (!_viewers.TryGetValue((slot, position), out var viewer)) return null;

        var player = Utilities.GetPlayerFromSlot(slot);
        var layout = _layout.Find();
        if (layout == null || !player.IsValidPlayer()) return null;

        return new PanoramaTarget(layout, player!, viewer);
    }

    private PanoramaViewer FindOrCreateViewer(int slot, PanoramaPosition position)
    {
        if (_viewers.TryGetValue((slot, position), out var viewer)) return viewer;

        viewer = new PanoramaViewer(position);
        _viewers[(slot, position)] = viewer;
        return viewer;
    }
}
