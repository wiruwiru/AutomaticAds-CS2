using AutomaticAds.Models.Panorama;
using AutomaticAds.Utils;

namespace AutomaticAds.Services.Panorama;

public sealed class PanoramaViewer
{
    public const int MaxWaiting = 3;
    private const int CardCount = 2;

    private readonly Queue<PanoramaNotification> _waiting = new();
    private readonly int[] _progressSteps = new int[CardCount];

    public bool IsShowing { get; private set; }
    public bool IsBackShown { get; private set; }
    public int FrontCard { get; private set; }
    public int BackCard => 1 - FrontCard;
    public int Generation { get; private set; }
    public string? PositionClass { get; private set; }
    public float BackReadyAt { get; private set; }
    public int WaitingCount => _waiting.Count;
    public PanoramaNotification? NextWaiting => _waiting.Count > 0 ? _waiting.Peek() : null;

    public int StartFront(string positionClass)
    {
        IsShowing = true;
        Generation++;
        PositionClass = positionClass;
        return Generation;
    }

    public bool IsCurrent(int generation) => generation == Generation;

    public bool TryEnqueue(PanoramaNotification notification)
    {
        if (_waiting.Count >= MaxWaiting) return false;

        _waiting.Enqueue(notification);
        return true;
    }

    public void MarkBackShown() => IsBackShown = true;

    public PanoramaNotification? FinishFront(float backReadyAt)
    {
        BackReadyAt = backReadyAt;
        if (!_waiting.TryDequeue(out var next))
        {
            IsShowing = false;
            return null;
        }

        FrontCard = BackCard;
        IsBackShown = false;
        return next;
    }

    public int ProgressStepOf(int card) => _progressSteps[card];

    public int ResetProgress(int card)
    {
        int previous = _progressSteps[card];
        _progressSteps[card] = PanoramaClasses.ProgressSteps;
        return previous;
    }

    public int StepDown()
    {
        _progressSteps[FrontCard] = Math.Max(0, _progressSteps[FrontCard] - 1);
        return _progressSteps[FrontCard];
    }
}
