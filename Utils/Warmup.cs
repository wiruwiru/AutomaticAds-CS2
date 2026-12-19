using CounterStrikeSharp.API;
using CounterStrikeSharp.API.Core;

namespace AutomaticAds.Utils;

public static class Warmup
{
    private const string GameRulesDesignerName = "cs_gamerules";

    public static bool IsActive()
    {
        return Utilities.FindAllEntitiesByDesignerName<CCSGameRulesProxy>(GameRulesDesignerName)
            .FirstOrDefault()?.GameRules?.WarmupPeriod ?? false;
    }
}
