using System;

namespace Vomplayer.UserData;

// Who converts an HDR source for an SDR display, and with which curve. Compositor = the compositor tone-maps; the curve values = mpv's gl_video tone-maps with that curve. Auto is the default and means whatever Resolve says, so the default can move without rewriting users' config files. Declaration order is the preferences dropdown's row order.
//
// The config spellings are mpv's (and libplacebo's) curve names, but the config string and the mpv option value are separate contracts: ToConfigString and MpvCurveName are kept apart on purpose. Config strings are in users' files: never rename or remove one.
public enum ToneMapping
{
    Auto,
    Compositor,
    Bt2390,
    Hable,
    Mobius,
    Reinhard,
    Clip,
}

// Pure helpers for ToneMapping, GTK-free so UserConfig and tests can use them. Same raw-string-in-config / parse-later pattern as ThemeModeParser.
public static class ToneMappingParser
{
    // Every value, in declaration order.
    public static ToneMapping[] All { get; } = Enum.GetValues<ToneMapping>();

    // What Auto currently means. The one place to change when the default tonemapper changes.
    public static ToneMapping Resolve(ToneMapping mode)
    {
        if (mode == ToneMapping.Auto)
        {
            return ToneMapping.Compositor;
        }
        return mode;
    }

    // Parse the config string form. Case-insensitive; trims surrounding whitespace. Anything unrecognized (including empty) falls back to Auto and reports via warn.
    public static ToneMapping Parse(string? raw, Action<string> warn)
    {
        if (warn == null)
        {
            throw new ArgumentNullException(nameof(warn));
        }
        var trimmed = (raw ?? string.Empty).Trim();
        foreach (var mode in All)
        {
            if (string.Equals(trimmed, ToConfigString(mode), StringComparison.OrdinalIgnoreCase))
            {
                return mode;
            }
        }
        warn($"config: unrecognized hdr_tone_mapping \"{raw}\"; falling back to auto");
        return ToneMapping.Auto;
    }

    // The string written to config.toml.
    public static string ToConfigString(ToneMapping mode)
    {
        switch (mode)
        {
            case ToneMapping.Auto:
                return "auto";
            case ToneMapping.Compositor:
                return "compositor";
            case ToneMapping.Bt2390:
                return "bt.2390";
            case ToneMapping.Hable:
                return "hable";
            case ToneMapping.Mobius:
                return "mobius";
            case ToneMapping.Reinhard:
                return "reinhard";
            case ToneMapping.Clip:
                return "clip";
            default:
                throw new ArgumentOutOfRangeException(nameof(mode), mode, "unknown ToneMapping");
        }
    }

    // The value for mpv's `tone-mapping` option, for a mode Resolve has already resolved. Compositor gives mpv's own default ("auto", which gl_video treats as bt.2390): it only takes effect where mpv must tone-map anyway (GLArea path, compositor refused the PQ tag). Auto is refused because what it means is Resolve's call, not mpv's.
    public static string MpvCurveName(ToneMapping resolved)
    {
        switch (resolved)
        {
            case ToneMapping.Compositor:
                return "auto";
            case ToneMapping.Bt2390:
                return "bt.2390";
            case ToneMapping.Hable:
                return "hable";
            case ToneMapping.Mobius:
                return "mobius";
            case ToneMapping.Reinhard:
                return "reinhard";
            case ToneMapping.Clip:
                return "clip";
            default:
                throw new ArgumentOutOfRangeException(nameof(resolved), resolved, "ToneMapping must be resolved (ToneMappingParser.Resolve) before mapping to an mpv curve");
        }
    }
}
