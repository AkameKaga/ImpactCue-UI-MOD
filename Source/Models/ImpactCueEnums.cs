namespace Dizzlow.ImpactCue
{
internal enum MarkerStyleMode
    {
        ClassicX,
        Cross,
        Corner,
        Minimal
    }

    internal enum KillFeedAnimationPreset
    {
        Clean,
        Slide,
        SlidePulse,
        Lift,
        Snap,
        ReverseSlide,
        Drop,
        Shock,
        Stagger
    }

    internal enum DamageSpreadPattern
    {
        Smart,
        Alternating,
        Vertical,
        None
    }

    internal enum KillFeedAnchorPreset
    {
        Custom,
        TopLeft,
        TopCenter,
        TopRight,
        BottomLeft,
        BottomCenter,
        BottomRight
    }

    internal enum KillFeedHeaderMode
    {
        Hidden,
        EditModeOnly,
        Always
    }

    internal enum VictimHighlightStyle
    {
        None,
        Pulse,
        Flash,
        Flicker,
        BracketBlink
    }
}
