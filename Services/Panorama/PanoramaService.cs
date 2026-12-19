using CounterStrikeSharp.API;
using CounterStrikeSharp.API.Core;

using AutomaticAds.Configs;
using AutomaticAds.Models.Panorama;
using AutomaticAds.Utils;

namespace AutomaticAds.Services.Panorama;

public class PanoramaService : FeatureService
{
    private const string LogCategory = "Panorama";
    // NOTE: A card that leaves comes back as the peek only after its fade; removing and adding is-open closer than ~0.3 s does not reach the client
    private const float FadeSeconds = 0.3f;
    private const float MinTimerSeconds = 0.1f;

    private readonly BaseConfig _config;
    private readonly PanoramaLayout _layout = new();
    private readonly Dictionary<int, PanoramaViewer> _viewers = new();

    public PanoramaService(BaseConfig config, BasePlugin plugin) : base(LogCategory, plugin)
    {
        _config = config;
    }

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
        if (!_viewers.Remove(player.Slot, out var viewer)) return;

        var layout = _layout.Find();
        if (layout != null) PanoramaCards.Clear(new PanoramaTarget(layout, player, viewer));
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
        var viewer = FindOrCreateViewer(player.Slot);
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
        string positionClass = PanoramaClasses.ForPosition(notification.Position);
        PanoramaCards.MoveTo(target, positionClass);
        PanoramaCards.MakeFront(target, target.Viewer.FrontCard);

        int generation = target.Viewer.StartFront(positionClass);
        ScheduleStep(target.Player.Slot, generation, notification.DisplayTime / PanoramaClasses.ProgressSteps);
    }

    private void ScheduleStep(int slot, int generation, float stepSeconds)
    {
        AddTimer(stepSeconds, () => StepProgress(slot, generation, stepSeconds));
    }

    private void StepProgress(int slot, int generation, float stepSeconds)
    {
        var target = FindTarget(slot);
        if (target == null || !target.Viewer.IsCurrent(generation)) return;

        if (PanoramaCards.StepFront(target) > 0)
        {
            ScheduleStep(slot, generation, stepSeconds);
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
        AddTimer(delay, () => ShowBack(slot));
    }

    private void ShowBack(int slot)
    {
        var target = FindTarget(slot);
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

    private PanoramaTarget? FindTarget(int slot)
    {
        if (!_viewers.TryGetValue(slot, out var viewer)) return null;

        var player = Utilities.GetPlayerFromSlot(slot);
        var layout = _layout.Find();
        if (layout == null || !player.IsValidPlayer()) return null;

        return new PanoramaTarget(layout, player!, viewer);
    }

    private PanoramaViewer FindOrCreateViewer(int slot)
    {
        if (_viewers.TryGetValue(slot, out var viewer)) return viewer;

        viewer = new PanoramaViewer();
        _viewers[slot] = viewer;
        return viewer;
    }
}
