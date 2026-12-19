using CounterStrikeSharp.API;
using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Modules.Utils;

using AutomaticAds.Configs;
using AutomaticAds.Models;
using AutomaticAds.Utils;

namespace AutomaticAds.Services.Ads;

public static class AdEligibility
{
    public static IReadOnlyList<AdConfig> Select(IEnumerable<AdConfig> ads, AdType type)
    {
        return type switch
        {
            AdType.Spectator => ads.Where(ad => ad.SendAutomatically && ad.OnlySpectators).ToList(),
            AdType.OnDead => ads.Where(ad => ad.SendAutomatically && ad.OnDeath).ToList(),
            _ => ads.Where(ad => ad.SendAutomatically && !ad.OnDeath && !ad.OnlySpectators).ToList()
        };
    }

    public static bool CanSchedule(AdConfig ad)
    {
        return ad.SendAutomatically && !ad.Message.IsEmpty && IsMapAndPhaseValid(ad);
    }

    public static bool CanReach(CCSPlayerController player, AdConfig ad)
    {
        if (!player.CanViewMessage(ad.ViewFlag, ad.ExcludeFlag)) return false;
        if (ad.OnlySpectators && player.Team != CsTeam.Spectator) return false;

        return IsMapAndPhaseValid(ad);
    }

    public static IReadOnlyList<CCSPlayerController> FindTargets(AdType type)
    {
        var players = Utilities.GetPlayers().GetValidPlayers();
        return type switch
        {
            AdType.OnDead => players.Where(player => !player.PawnIsAlive && player.Team != CsTeam.Spectator).ToList(),
            AdType.Spectator => players.Where(player => player.Team == CsTeam.Spectator).ToList(),
            _ => players
        };
    }

    private static bool IsMapAndPhaseValid(AdConfig ad)
    {
        if (!MapMatcher.Matches(Server.MapName, ad.Map)) return false;

        return !ad.OnlyInWarmup || Warmup.IsActive();
    }
}
