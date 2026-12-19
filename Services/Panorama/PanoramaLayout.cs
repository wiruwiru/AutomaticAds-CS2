using CounterStrikeSharp.API;
using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Modules.Extensions;
using CounterStrikeSharp.API.Modules.Utils;

using AutomaticAds.Configs;
using AutomaticAds.Models.Panorama;
using AutomaticAds.Utils;

namespace AutomaticAds.Services.Panorama;

public sealed class PanoramaLayout
{
    public const string StackPanelId = "AutomaticAdsStack";

    public static readonly PanoramaCard[] Cards =
    [
        new("AutomaticAdsCardA", "title_a", "message_a"),
        new("AutomaticAdsCardB", "title_b", "message_b")
    ];

    private const string DesignerName = "custom_hud_layout";
    // NOTE: Not verified in game yet; change only this line if the client fails to load the layout
    private const string LayoutPath = "panorama/layout/custom_game/automaticads/notify.vxml_c";

    private uint? _handle;

    public CCSCustomHudLayout? Find()
    {
        if (_handle == null) return null;

        var layout = new CHandle<CCSCustomHudLayout>(_handle.Value).Value;
        return layout is { IsValid: true } ? layout : null;
    }

    public CCSCustomHudLayout Spawn(PanoramaConfig config)
    {
        var layout = Utilities.CreateEntityByName<CCSCustomHudLayout>(DesignerName);
        if (layout is not { IsValid: true }) throw new InvalidOperationException($"Could not create the {DesignerName} entity");

        layout.StrLayout = LayoutPath;
        layout.DispatchSpawn();
        ApplyLook(layout, config);
        _handle = layout.EntityHandle.Raw;
        return layout;
    }

    public void Forget() => _handle = null;

    public void Remove()
    {
        Find()?.Remove();
        _handle = null;
    }

    private static void ApplyLook(CCSCustomHudLayout layout, PanoramaConfig config)
    {
        layout.SetHasClass(StackPanelId, PanoramaClasses.ForTheme(config.Theme), true);
        layout.SetHasClass(StackPanelId, PanoramaClasses.ForAccent(config.Accent), true);
        layout.SetHasClass(StackPanelId, PanoramaClasses.ForSize(config.Size), true);
        layout.SetHasClass(StackPanelId, PanoramaClasses.HasProgress, config.ShowProgressBar);
    }
}
