using System.Collections.Generic;
using Vomplayer.UserData;

namespace Vomplayer.Tests;

[TestFixture]
public class ToneMappingTests
{
    private static IEnumerable<ToneMapping> AllModes()
    {
        return ToneMappingParser.All;
    }

    [TestCaseSource(nameof(AllModes))]
    public void Parse_ConfigString_RoundTrips(ToneMapping mode)
    {
        var warnings = new List<string>();
        Assert.That(ToneMappingParser.Parse(ToneMappingParser.ToConfigString(mode), warnings.Add), Is.EqualTo(mode));
        Assert.That(warnings, Is.Empty);
    }

    // The config strings live in users' files and the mpv strings are mpv's option vocabulary: both are external contracts, so exact.
    [TestCase(ToneMapping.Auto, "auto")]
    [TestCase(ToneMapping.Compositor, "compositor")]
    [TestCase(ToneMapping.Bt2390, "bt.2390")]
    [TestCase(ToneMapping.Hable, "hable")]
    [TestCase(ToneMapping.Mobius, "mobius")]
    [TestCase(ToneMapping.Reinhard, "reinhard")]
    [TestCase(ToneMapping.Clip, "clip")]
    public void ToConfigString_IsPersistedSpelling(ToneMapping mode, string expected)
    {
        Assert.That(ToneMappingParser.ToConfigString(mode), Is.EqualTo(expected));
    }

    [TestCase(ToneMapping.Compositor, "auto")]
    [TestCase(ToneMapping.Bt2390, "bt.2390")]
    [TestCase(ToneMapping.Hable, "hable")]
    [TestCase(ToneMapping.Mobius, "mobius")]
    [TestCase(ToneMapping.Reinhard, "reinhard")]
    [TestCase(ToneMapping.Clip, "clip")]
    public void MpvCurveName_IsMpvOptionValue(ToneMapping resolved, string expected)
    {
        Assert.That(ToneMappingParser.MpvCurveName(resolved), Is.EqualTo(expected));
    }

    [TestCase("  BT.2390 ", ToneMapping.Bt2390)]
    [TestCase("Compositor", ToneMapping.Compositor)]
    public void Parse_CaseAndWhitespace_Tolerated(string raw, ToneMapping expected)
    {
        var warnings = new List<string>();
        Assert.That(ToneMappingParser.Parse(raw, warnings.Add), Is.EqualTo(expected));
        Assert.That(warnings, Is.Empty);
    }

    [TestCase("bt2390")]
    [TestCase("")]
    [TestCase(null)]
    public void Parse_Unknown_FallsBackToAutoWithOneWarning(string? raw)
    {
        var warnings = new List<string>();
        Assert.That(ToneMappingParser.Parse(raw, warnings.Add), Is.EqualTo(ToneMapping.Auto));
        Assert.That(warnings, Has.Count.EqualTo(1));
    }

    [Test]
    public void MpvCurveName_Auto_Throws()
    {
        Assert.Throws<System.ArgumentOutOfRangeException>(() => ToneMappingParser.MpvCurveName(ToneMapping.Auto));
    }

    [TestCaseSource(nameof(AllModes))]
    public void MpvCurveName_EveryResolvedMode_Maps(ToneMapping mode)
    {
        Assert.DoesNotThrow(() => ToneMappingParser.MpvCurveName(ToneMappingParser.Resolve(mode)));
    }

    [Test]
    public void Resolve_Auto_IsCompositor()
    {
        Assert.That(ToneMappingParser.Resolve(ToneMapping.Auto), Is.EqualTo(ToneMapping.Compositor));
    }
}
