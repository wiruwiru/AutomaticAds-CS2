using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Modules.Timers;
using Timer = CounterStrikeSharp.API.Modules.Timers.Timer;

using AutomaticAds.Utils;

namespace AutomaticAds.Services;

public abstract class FeatureService
{
    private readonly string _featureName;
    private readonly BasePlugin _plugin;
    private readonly List<Timer> _timers = new();

    protected FeatureService(string featureName, BasePlugin plugin)
    {
        _featureName = featureName;
        _plugin = plugin;
    }

    public bool IsEnabled { get; private set; }

    public void Enable()
    {
        if (IsEnabled) return;

        IsEnabled = true;
        RunGuarded(OnEnable);
    }

    public void Disable()
    {
        if (!IsEnabled) return;

        IsEnabled = false;
        KillTimers();
        OnDisable();
    }

    protected virtual void OnEnable()
    {
    }

    protected virtual void OnDisable()
    {
    }

    protected Timer AddTimer(float seconds, Action callback, TimerFlags flags = TimerFlags.STOP_ON_MAPCHANGE)
    {
        Timer? timer = null;
        timer = _plugin.AddTimer(seconds, () =>
        {
            if (!flags.HasFlag(TimerFlags.REPEAT)) _timers.Remove(timer!);
            RunGuarded(callback);
        }, flags);
        _timers.Add(timer);
        return timer;
    }

    protected void RunGuarded(Action action)
    {
        if (!IsEnabled) return;

        try
        {
            action();
        }
        catch (Exception exception)
        {
            DisableAfterError(exception);
        }
    }

    protected void DisableAfterError(Exception exception)
    {
        Logger.LogError(_featureName, $"Disabled after an unexpected error: {exception.Message}");
        Disable();
    }

    protected void KillTimers()
    {
        foreach (var timer in _timers)
        {
            timer.Kill();
        }
        _timers.Clear();
    }
}
