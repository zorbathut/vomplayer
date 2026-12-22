using Vomplayer.UserData;

namespace Vomplayer.Wayland;

// Who ends up converting the source for the display.
public enum HdrToneMapper
{
    // SDR source: nothing to convert.
    None,
    // Surface tagged PQ: the compositor passes it through to an HDR output or tone-maps it for an SDR one.
    Compositor,
    // Surface left SDR: mpv's gl_video tone-maps with Curve.
    Mpv,
}

// Curve: the resolved ToneMapping whose mpv curve is in effect (with Compositor meaning mpv's default curve, used only where mpv tone-maps anyway). Reason is for diagnostics.
public readonly record struct HdrDecision(HdrToneMapper Mapper, ToneMapping Curve, string Reason)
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

// Pure decision for the HDR-viewport question; VideoContext.ApplyHdrPolicy carries it out. Policy:
//  - SDR source: SDR tag, nothing to tone-map.
//  - No HDR sink (GLArea path, or before the Wayland surface attaches): mpv always tone-maps, with the chosen curve.
//  - HDR output: PQ passthrough whatever the setting; the setting is about SDR outputs only.
//  - Compositor: PQ, the compositor tone-maps for SDR outputs (and per output when the window spans several).
//  - A curve on a known-SDR output: SDR tag, mpv tone-maps.
//  - A curve on an unknown output (no wl_surface.enter yet, probe pending, compositor without color management): PQ as under Compositor. Under a curve, startup can therefore go PQ then SDR once the output resolves; treating unknown as SDR would only move that flash to HDR monitors.
public static class HdrPolicy
{
    public static HdrDecision Decide(bool sourceHdr, bool hasHdrSink, OutputImageDescription? output, ToneMapping mode)
    {
        var resolved = ToneMappingParser.Resolve(mode);
        if (!sourceHdr)
        {
            return new HdrDecision(HdrToneMapper.None, resolved, "SDR source");
        }
        if (!hasHdrSink)
        {
            return new HdrDecision(HdrToneMapper.Mpv, resolved, "no HDR sink");
        }
        if (output.HasValue && HdrClassifier.IsHdr(output.Value))
        {
            return new HdrDecision(HdrToneMapper.Compositor, resolved, "HDR output: PQ passthrough");
        }
        if (resolved == ToneMapping.Compositor)
        {
            return new HdrDecision(HdrToneMapper.Compositor, resolved, "compositor tone-maps");
        }
        if (!output.HasValue)
        {
            return new HdrDecision(HdrToneMapper.Compositor, resolved, "output unknown: PQ until it resolves");
        }
        return new HdrDecision(HdrToneMapper.Mpv, resolved, "SDR output: mpv tone-maps");
    }
}
