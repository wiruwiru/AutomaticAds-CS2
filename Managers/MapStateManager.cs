using CounterStrikeSharp.API;
using CounterStrikeSharp.API.Core;

namespace AutomaticAds.Managers;

public class MapStateManager
{
    private const string GameRulesDesignerName = "cs_gamerules";

    public string CurrentMap { get; private set; } = string.Empty;

    public bool IsWarmup => FindGameRules()?.WarmupPeriod ?? false;

    public void OnMapStart(string mapName) => CurrentMap = mapName;

    private static CCSGameRules? FindGameRules()
    {
        return Utilities.FindAllEntitiesByDesignerName<CCSGameRulesProxy>(GameRulesDesignerName)
            .FirstOrDefault()?.GameRules;
    }
}
