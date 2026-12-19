using CounterStrikeSharp.API;
using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Modules.Utils;

using AutomaticAds.Configs;
using AutomaticAds.Managers;
using AutomaticAds.Models;
using AutomaticAds.Utils;

namespace AutomaticAds.Services.Ads;

public class AdEligibility
{
    private readonly MapStateManager _mapState;

    public AdEligibility(MapStateManager mapState)
    {
        _mapState = mapState;
    }

    public static IReadOnlyList<AdConfig> Select(IEnumerable<AdConfig> ads, AdType type)
    {
        return type switch
        {
            AdType.Spectator => ads.Where(ad => !ad.DisableInterval && ad.onlySpec).ToList(),
            AdType.OnDead => ads.Where(ad => !ad.DisableInterval && ad.onDead).ToList(),
            _ => ads.Where(ad => !ad.DisableInterval && !ad.onDead && !ad.onlySpec).ToList()
        };
    }

    public bool CanSchedule(AdConfig ad)
    {
        return !ad.DisableInterval && !ad.Message.IsEmpty && IsMapAndPhaseValid(ad);
    }

    public bool CanReach(CCSPlayerController player, AdConfig ad)
    {
        if (!player.CanViewMessage(ad.ViewFlag, ad.ExcludeFlag)) return false;
        if (ad.onlySpec && player.Team != CsTeam.Spectator) return false;

        return IsMapAndPhaseValid(ad);
    }

    public IReadOnlyList<CCSPlayerController> FindTargets(AdType type)
    {
        var players = Utilities.GetPlayers().GetValidPlayers();
        return type switch
        {
            AdType.OnDead => players.Where(player => !player.PawnIsAlive && player.Team != CsTeam.Spectator).ToList(),
            AdType.Spectator => players.Where(player => player.Team == CsTeam.Spectator).ToList(),
            _ => players
        };
    }

    private bool IsMapAndPhaseValid(AdConfig ad)
    {
        if (!MapMatcher.Matches(_mapState.CurrentMap, ad.Map)) return false;

        return !ad.OnlyInWarmup || _mapState.IsWarmup;
    }
}
