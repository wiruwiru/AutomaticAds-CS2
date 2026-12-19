using System.Drawing;
using CounterStrikeSharp.API;
using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Modules.Utils;

using AutomaticAds.Models;

namespace AutomaticAds.Services.Display;

public static class ScreenTextEntityFactory
{
    private const int FontSize = 25;
    private const string FontName = "Tahoma Bold";
    private const float DistanceInFront = 7.0f;
    private const float DefaultFov = 90f;
    private const float WorldUnitsPerPixel = 0.0085f;
    private const float BackgroundWorldToUv = 0.01f;
    private const float BackgroundBorder = 0.1f;

    public static CPointOrient? CreateAnchor(CCSPlayerController player)
    {
        var pawn = FindViewPawn(player);
        if (pawn == null) return null;

        var anchor = Utilities.CreateEntityByName<CPointOrient>("point_orient");
        if (anchor == null || !anchor.IsValid) return null;

        anchor.DispatchSpawn();
        anchor.AcceptInput("SetParent", pawn, null, "!activator");
        return anchor;
    }

    public static CPointWorldText? CreateText(CCSPlayerController player, string text, ScreenPosition position, CPointOrient anchor)
    {
        var pawn = FindViewPawn(player);
        if (pawn == null) return null;

        var entity = Utilities.CreateEntityByName<CPointWorldText>("point_worldtext");
        if (entity == null || !entity.IsValid) return null;

        ConfigureText(entity, text);
        entity.DispatchSpawn();
        entity.Teleport(CalculateOrigin(player, pawn, position), CalculateAngle(pawn), null);
        entity.AcceptInput("SetParent", anchor, null, "!activator");
        return entity;
    }

    private static void ConfigureText(CPointWorldText entity, string text)
    {
        entity.MessageText = text;
        entity.Enabled = true;
        entity.FontSize = FontSize;
        entity.FontName = FontName;
        entity.Fullbright = true;
        entity.Color = Color.Yellow;
        entity.WorldUnitsPerPx = WorldUnitsPerPixel;
        entity.BackgroundWorldToUV = BackgroundWorldToUv;
        entity.JustifyHorizontal = PointWorldTextJustifyHorizontal_t.POINT_WORLD_TEXT_JUSTIFY_HORIZONTAL_LEFT;
        entity.JustifyVertical = PointWorldTextJustifyVertical_t.POINT_WORLD_TEXT_JUSTIFY_VERTICAL_CENTER;
        entity.ReorientMode = PointWorldTextReorientMode_t.POINT_WORLD_TEXT_REORIENT_NONE;
        entity.RenderMode = RenderMode_t.kRenderNormal;
        entity.DrawBackground = true;
        entity.BackgroundBorderHeight = BackgroundBorder;
        entity.BackgroundBorderWidth = BackgroundBorder;
        entity.DepthOffset = 0.0f;
    }

    private static Vector CalculateOrigin(CCSPlayerController player, CCSPlayerPawn pawn, ScreenPosition position)
    {
        Vector forward = new(), right = new(), up = new();
        NativeAPI.AngleVectors(pawn.EyeAngles.Handle, forward.Handle, right.Handle, up.Handle);

        var scaled = ScaleForFov(player, position);
        Vector offset = forward * DistanceInFront + right * scaled.X + up * scaled.Y;
        return pawn.AbsOrigin! + offset + new Vector(0, 0, pawn.ViewOffset.Z);
    }

    private static QAngle CalculateAngle(CCSPlayerPawn pawn)
    {
        QAngle eyeAngles = pawn.EyeAngles;
        return new QAngle { X = 0.0f, Y = eyeAngles.Y + 270.0f, Z = 90.0f - eyeAngles.X };
    }

    private static ScreenPosition ScaleForFov(CCSPlayerController player, ScreenPosition position)
    {
        float fov = player.DesiredFOV == 0 ? DefaultFov : player.DesiredFOV;
        if (fov == DefaultFov) return position;

        float scale = (float)(Math.Tan(fov / 2 * Math.PI / 180) / Math.Tan(DefaultFov / 2 * Math.PI / 180));
        return new ScreenPosition(position.X * scale, position.Y * scale);
    }

    // NOTE: A dead player sees through their observer target, so the text follows that pawn instead
    private static CCSPlayerPawn? FindViewPawn(CCSPlayerController player)
    {
        if (player.Pawn.Value is not CBasePlayerPawn pawn) return null;
        if (pawn.LifeState != (byte)LifeState_t.LIFE_DEAD) return pawn.As<CCSPlayerPawn>();

        return pawn.ObserverServices?.ObserverTarget.Value?.As<CBasePlayerPawn>()?.As<CCSPlayerPawn>();
    }
}
