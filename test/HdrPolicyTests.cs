using System.Collections.Generic;
using Vomplayer.UserData;
using Vomplayer.Wayland;

namespace Vomplayer.Tests;

[TestFixture]
public class HdrPolicyTests
{
    // Luminance headroom is how modern KWin reports an HDR output; equal max/ref is SDR.
    private static readonly OutputImageDescription HdrOutput = new(HasTfNamed: false, TfNamed: 0, HasPrimariesNamed: false, PrimariesNamed: 0, HasLuminances: true, MinLum: 0, MaxLum: 1000, RefLum: 203);
    private static readonly OutputImageDescription SdrOutput = new(HasTfNamed: false, TfNamed: 0, HasPrimariesNamed: false, PrimariesNamed: 0, HasLuminances: true, MinLum: 0, MaxLum: 200, RefLum: 200);

    private static IEnumerable<ToneMapping> AllModes()
    {
        return ToneMappingParser.All;
    }

    private static IEnumerable<ToneMapping> Curves()
    {
        foreach (var mode in ToneMappingParser.All)
        {
            if (mode != ToneMapping.Auto && mode != ToneMapping.Compositor)
            {
                yield return mode;
            }
        }
    }

    [TestCaseSource(nameof(AllModes))]
    public void Decide_SdrSource_NeverTagsPq(ToneMapping mode)
    {
        foreach (OutputImageDescription? output in new OutputImageDescription?[] { null, SdrOutput, HdrOutput })
        {
            var d = HdrPolicy.Decide(false, true, output, mode);
            Assert.That(d.TagPq, Is.False);
            Assert.That(d.Mapper, Is.EqualTo(HdrToneMapper.None));
        }
    }

    [TestCase(ToneMapping.Auto)]
    [TestCase(ToneMapping.Compositor)]
    public void Decide_HdrSourceUnderCompositor_TagsPqOnEveryOutput(ToneMapping mode)
    {
        foreach (OutputImageDescription? output in new OutputImageDescription?[] { null, SdrOutput, HdrOutput })
        {
            var d = HdrPolicy.Decide(true, true, output, mode);
            Assert.That(d.TagPq, Is.True);
            Assert.That(d.Mapper, Is.EqualTo(HdrToneMapper.Compositor));
        }
    }

    [TestCaseSource(nameof(Curves))]
    public void Decide_HdrSourceUnderCurve_MpvOnSdrOutputOnly(ToneMapping curve)
    {
        var sdr = HdrPolicy.Decide(true, true, SdrOutput, curve);
        Assert.That(sdr.TagPq, Is.False);
        Assert.That(sdr.Mapper, Is.EqualTo(HdrToneMapper.Mpv));
        Assert.That(sdr.Curve, Is.EqualTo(curve));

        Assert.That(HdrPolicy.Decide(true, true, HdrOutput, curve).TagPq, Is.True, "HDR output passes through");
        var unknown = HdrPolicy.Decide(true, true, null, curve);
        Assert.That(unknown.TagPq, Is.True, "unknown output stays PQ until it resolves");
        Assert.That(unknown.Mapper, Is.EqualTo(HdrToneMapper.Compositor));
    }

    [TestCaseSource(nameof(AllModes))]
    public void Decide_NoHdrSink_MpvWithResolvedCurve(ToneMapping mode)
    {
        var d = HdrPolicy.Decide(true, false, HdrOutput, mode);
        Assert.That(d.TagPq, Is.False);
        Assert.That(d.Mapper, Is.EqualTo(HdrToneMapper.Mpv));
        Assert.That(d.Curve, Is.EqualTo(ToneMappingParser.Resolve(mode)));
    }
}
