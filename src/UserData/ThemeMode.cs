using System;

namespace Vomplayer.UserData;

// Which light/dark appearance the user wants. Auto follows the desktop; Light/Dark force GTK's two appearance settings (`gtk-application-prefer-dark-theme` and, on GTK 4.20+, `gtk-interface-color-scheme`) one way or the other. See ThemeModeParser for the string<->enum mapping and the prefer-dark resolution; the GTK application lives in MainWindow.
public enum ThemeMode
{
    Auto,
    Light,
    Dark,
}

// Pure helpers for ThemeMode. They make no GTK calls (Gtk.InterfaceColorScheme is a plain managed enum), so they're usable from UserConfig (which loads before gtk_init) and unit-testable in isolation. Mirrors the raw-string-in-config / parse-later pattern used by Hotkeys.
public static class ThemeModeParser
{
    // Parse the config string form. Case-insensitive; trims surrounding whitespace. Anything unrecognized (including empty) falls back to Auto and reports via warn — never a silent fallback, per the project's no-silent-error policy.
    public static ThemeMode Parse(string? raw, Action<string> warn)
    {
        if (warn == null)
        {
            throw new ArgumentNullException(nameof(warn));
        }
        var trimmed = (raw ?? string.Empty).Trim();
        switch (trimmed.ToLowerInvariant())
        {
            case "auto":
                return ThemeMode.Auto;
            case "light":
                return ThemeMode.Light;
            case "dark":
                return ThemeMode.Dark;
            default:
                warn($"config: unrecognized theme \"{raw}\"; falling back to auto");
                return ThemeMode.Auto;
        }
    }

    // The string written to config.toml. Stable, lowercase, human-friendly.
    public static string ToConfigString(ThemeMode mode)
    {
        switch (mode)
        {
            case ThemeMode.Auto:
                return "auto";
            case ThemeMode.Light:
                return "light";
            case ThemeMode.Dark:
                return "dark";
            default:
                throw new ArgumentOutOfRangeException(nameof(mode), mode, "unknown ThemeMode");
        }
    }

    // In Auto, the value to force onto `gtk-application-prefer-dark-theme` given the desktop's reported `gtk-interface-color-scheme`, or null to leave the desktop's own legacy boolean in force. A reported Light/Dark is the modern, portal-backed signal and wins over the legacy boolean, which is often a stale settings.ini leftover. Default is treated as no preference, like Unsupported and any value added after 4.20: on GNOME that leaves a stale prefer-dark=true winning over the Default style, but treating Default as light would turn light every desktop that signals dark only through settings.ini while its portal says Default (sway, i3).
    public static bool? ResolveAutoPreferDark(Gtk.InterfaceColorScheme reported)
    {
        switch (reported)
        {
            case Gtk.InterfaceColorScheme.Light:
                return false;
            case Gtk.InterfaceColorScheme.Dark:
                return true;
            default:
                return null;
        }
    }
}
