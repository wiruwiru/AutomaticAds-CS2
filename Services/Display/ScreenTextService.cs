using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Modules.Utils;

using AutomaticAds.Configs;
using AutomaticAds.Models;
using AutomaticAds.Utils;

namespace AutomaticAds.Services.Display;

public class ScreenTextService : FeatureService
{
    private const string FeatureName = "Screen";

    private readonly BaseConfig _config;
    private readonly Dictionary<int, uint> _textHandles = new();
    private readonly Dictionary<int, uint> _anchorHandles = new();

    public ScreenTextService(BaseConfig config, BasePlugin plugin) : base(FeatureName, plugin)
    {
        _config = config;
    }

    public void Show(CCSPlayerController player, string text, ScreenPosition position)
    {
        if (!IsEnabled || !player.IsValid || !player.PawnIsAlive) return;

        Hide(player);

        var anchor = FindOrCreateAnchor(player);
        if (anchor == null)
        {
            Logger.LogError(FeatureName, $"Could not create the anchor entity for {player.PlayerName}");
            return;
        }

        var textEntity = ScreenTextEntityFactory.CreateText(player, text, position, anchor);
        if (textEntity == null)
        {
            Logger.LogError(FeatureName, $"Could not create the text entity for {player.PlayerName}");
            return;
        }

        _textHandles[player.Slot] = textEntity.EntityHandle.Raw;
        AddTimer(_config.ScreenDisplayTime, () => Hide(player));
    }

    public void Hide(CCSPlayerController player) => RemoveEntity(_textHandles, player.Slot);

    public void OnPlayerDisconnect(CCSPlayerController player)
    {
        Hide(player);
        RemoveEntity(_anchorHandles, player.Slot);
    }

    public void RemoveAll()
    {
        RemoveAllEntities(_textHandles);
        RemoveAllEntities(_anchorHandles);
    }

    protected override void OnEnable()
    {
    }

    protected override void OnDisable() => RemoveAll();

    private CPointOrient? FindOrCreateAnchor(CCSPlayerController player)
    {
        if (_anchorHandles.TryGetValue(player.Slot, out uint handle))
        {
            var existing = new CHandle<CPointOrient>(handle).Value;
            if (existing?.IsValid == true) return existing;
        }

        var anchor = ScreenTextEntityFactory.CreateAnchor(player);
        if (anchor != null) _anchorHandles[player.Slot] = anchor.EntityHandle.Raw;
        return anchor;
    }

    private static void RemoveEntity(Dictionary<int, uint> handles, int slot)
    {
        if (!handles.Remove(slot, out uint handle)) return;

        var entity = new CHandle<CBaseEntity>(handle).Value;
        if (entity?.IsValid == true) entity.Remove();
    }

    private static void RemoveAllEntities(Dictionary<int, uint> handles)
    {
        foreach (int slot in handles.Keys.ToList())
        {
            RemoveEntity(handles, slot);
        }
    }
}
