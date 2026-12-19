using CounterStrikeSharp.API.Modules.Extensions;

using AutomaticAds.Models.Panorama;
using AutomaticAds.Utils;

namespace AutomaticAds.Services.Panorama;

public static class PanoramaCards
{
    public static void Fill(PanoramaTarget target, int card, PanoramaNotification notification)
    {
        var panel = PanoramaLayout.Cards[card];
        target.Layout.SetDialogVariableStringForPlayer(target.Player, panel.PanelId, panel.TitleVariable, notification.Title);
        target.Layout.SetDialogVariableStringForPlayer(target.Player, panel.PanelId, panel.MessageVariable, notification.Message);

        if (string.IsNullOrWhiteSpace(notification.Title)) RemoveClass(target, panel.PanelId, PanoramaClasses.HasTitle);
        else AddClass(target, panel.PanelId, PanoramaClasses.HasTitle);

        int previousStep = target.Viewer.ResetProgress(card);
        RemoveClass(target, panel.PanelId, PanoramaClasses.ForProgress(previousStep));
        AddClass(target, panel.PanelId, PanoramaClasses.ForProgress(PanoramaClasses.ProgressSteps));
    }

    public static void MakeFront(PanoramaTarget target, int card)
    {
        string panelId = PanoramaLayout.Cards[card].PanelId;
        RemoveClass(target, panelId, PanoramaClasses.Back);
        AddClass(target, panelId, PanoramaClasses.Front);
        AddClass(target, panelId, PanoramaClasses.Open);
    }

    public static void MakeBack(PanoramaTarget target, int card)
    {
        string panelId = PanoramaLayout.Cards[card].PanelId;
        RemoveClass(target, panelId, PanoramaClasses.Front);
        AddClass(target, panelId, PanoramaClasses.Back);
        AddClass(target, panelId, PanoramaClasses.Open);
    }

    public static void Close(PanoramaTarget target, int card)
    {
        RemoveClass(target, PanoramaLayout.Cards[card].PanelId, PanoramaClasses.Open);
    }

    public static int StepFront(PanoramaTarget target)
    {
        int card = target.Viewer.FrontCard;
        string panelId = PanoramaLayout.Cards[card].PanelId;
        RemoveClass(target, panelId, PanoramaClasses.ForProgress(target.Viewer.ProgressStepOf(card)));
        int step = target.Viewer.StepDown();
        AddClass(target, panelId, PanoramaClasses.ForProgress(step));
        return step;
    }

    public static void MoveTo(PanoramaTarget target, string positionClass)
    {
        string? previous = target.Viewer.PositionClass;
        if (previous != null) RemoveClass(target, PanoramaLayout.StackPanelId, previous);
        AddClass(target, PanoramaLayout.StackPanelId, positionClass);
    }

    public static void Clear(PanoramaTarget target)
    {
        for (int card = 0; card < PanoramaLayout.Cards.Length; card++)
        {
            ClearCard(target, card);
        }

        string? position = target.Viewer.PositionClass;
        if (position != null) RemoveClass(target, PanoramaLayout.StackPanelId, position);
    }

    private static void ClearCard(PanoramaTarget target, int card)
    {
        string panelId = PanoramaLayout.Cards[card].PanelId;
        RemoveClass(target, panelId, PanoramaClasses.Open);
        RemoveClass(target, panelId, PanoramaClasses.Front);
        RemoveClass(target, panelId, PanoramaClasses.Back);
        RemoveClass(target, panelId, PanoramaClasses.HasTitle);
        RemoveClass(target, panelId, PanoramaClasses.ForProgress(target.Viewer.ProgressStepOf(card)));
    }

    private static void AddClass(PanoramaTarget target, string panelId, string className)
    {
        target.Layout.SetHasClassForPlayer(target.Player, panelId, className, true);
    }

    private static void RemoveClass(PanoramaTarget target, string panelId, string className)
    {
        target.Layout.SetHasClassForPlayer(target.Player, panelId, className, false);
    }
}
