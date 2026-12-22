namespace Vomplayer.Wayland;

// Who ends up converting the source for the display.
public enum HdrToneMapper
{
    // SDR source: nothing to convert.
    None,
    // Surface tagged PQ: the compositor passes it through to an HDR output or tone-maps it for an SDR one.
    Compositor,
}

// Reason is for diagnostics.
public readonly record struct HdrDecision(HdrToneMapper Mapper, string Reason)
{
    // Whether to tag the video surface PQ/BT.2020 and move mpv to PQ targets.
    public bool TagPq
    {
        get
        {
            return Mapper == HdrToneMapper.Compositor;
        }
    }
}

// Pure decision for the HDR-viewport question; VideoContext.ApplyHdrPolicy carries it out. Policy: PQ tag iff the source is HDR, regardless of the display's HDR capability. mpv-via-libmpv is limited to the older gl_video pipeline, whose tone-map curve clips highlights hard at the source mastering-display peak, so an HDR source is tagged PQ with mpv emitting pass-through PQ and the compositor does HDR→SDR conversion for SDR outputs. A window spanning HDR + SDR outputs is correct by construction: the compositor passes through on the HDR side and tone-maps on the SDR side.
public static class HdrPolicy
{
    public static HdrDecision Decide(bool sourceHdr)
    {
        if (!sourceHdr)
        {
            return new HdrDecision(HdrToneMapper.None, "SDR source");
        }
        return new HdrDecision(HdrToneMapper.Compositor, "compositor tone-maps");
    }
}
