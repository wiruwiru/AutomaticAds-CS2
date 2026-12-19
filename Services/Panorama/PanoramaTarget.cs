using CounterStrikeSharp.API.Core;

namespace AutomaticAds.Services.Panorama;

public sealed record PanoramaTarget(CCSCustomHudLayout Layout, CCSPlayerController Player, PanoramaViewer Viewer);
