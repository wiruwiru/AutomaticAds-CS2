using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Modules.Timers;
using CounterStrikeSharp.API.Modules.Utils;

using AutomaticAds.Configs;
using AutomaticAds.Models;
using AutomaticAds.Utils;

namespace AutomaticAds.Services.Ads;

public class AdService : FeatureService
{
    private const string FeatureName = "Ads";
    private const float MinimumPollSeconds = 1.0f;
    private const float PollFraction = 10.0f;
    private static readonly AdType[] AdTypes = [AdType.Interval, AdType.Spectator, AdType.OnDead];

    private readonly BaseConfig _config;
    private readonly AdDelivery _delivery;
    private readonly AdIntervalTracker _intervals = new();

    public AdService(BaseConfig config, AdDelivery delivery, BasePlugin plugin) : base(FeatureName, plugin)
    {
        _config = config;
        _delivery = delivery;
    }

    public void OnMapStart()
    {
        if (!IsEnabled) return;

        KillTimers();
        RunGuarded(ScheduleAll);
    }

    public void OnPlayerDeath(CCSPlayerController player)
    {
        if (!IsEnabled || !player.PawnIsAlive || player.Team == CsTeam.Spectator) return;

        RunGuarded(() => SendDeathAds(player));
    }

    protected override void OnDisable() => _intervals.Clear();

    private void ScheduleAll()
    {
        Logger.LogDebug(FeatureName, $"Scheduling {_config.Ads.List.Count} ads, in order={_config.Ads.SendInOrder}");
        foreach (var type in AdTypes)
        {
            var ads = AdEligibility.Select(_config.Ads.List, type);
            var ordered = _config.Ads.SendInOrder ? ads.Where(ad => !ad.IgnoreOrder).ToList() : [];

            if (ordered.Count > 0) ScheduleRotation(type, new AdRotation(ordered));
            foreach (var ad in ads.Except(ordered))
            {
                SchedulePolling(type, ad);
            }
        }
    }

    private void ScheduleRotation(AdType type, AdRotation rotation)
    {
        var ad = rotation.Current;
        AddTimer(ad.Interval.GetValueOrDefault(), () =>
        {
            TrySend(type, ad);
            rotation.Advance();
            ScheduleRotation(type, rotation);
        });
    }

    private void SchedulePolling(AdType type, AdConfig ad)
    {
        float pollSeconds = Math.Max(MinimumPollSeconds, ad.Interval.GetValueOrDefault() / PollFraction);
        AddTimer(pollSeconds, () => TrySend(type, ad), TimerFlags.REPEAT | TimerFlags.STOP_ON_MAPCHANGE);
    }

    private void TrySend(AdType type, AdConfig ad)
    {
        if (!AdEligibility.CanSchedule(ad) || !_intervals.IsElapsed(ad, DateTime.Now)) return;

        var targets = AdEligibility.FindTargets(type);
        if (targets.Count == 0) return;

        foreach (var player in targets.Where(player => AdEligibility.CanReach(player, ad)))
        {
            _delivery.Send(player, ad);
        }
        _intervals.MarkSent(ad, DateTime.Now);
    }

    private void SendDeathAds(CCSPlayerController player)
    {
        foreach (var ad in _config.Ads.List.Where(ad => ad.OnDeath && AdEligibility.CanReach(player, ad)))
        {
            if (!ad.SendAutomatically)
            {
                _delivery.Send(player, ad);
                continue;
            }

            if (!AdEligibility.CanSchedule(ad) || !_intervals.IsElapsed(ad, DateTime.Now)) continue;

            _delivery.Send(player, ad);
            _intervals.MarkSent(ad, DateTime.Now);
        }
    }
}
