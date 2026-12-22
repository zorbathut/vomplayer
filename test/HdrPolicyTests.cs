using Vomplayer.Wayland;

namespace Vomplayer.Tests;

[TestFixture]
public class HdrPolicyTests
{
    [Test]
    public void Decide_SdrSource_NoPq()
    {
        var d = HdrPolicy.Decide(false);
        Assert.That(d.TagPq, Is.False);
        Assert.That(d.Mapper, Is.EqualTo(HdrToneMapper.None));
    }

    [Test]
    public void Decide_HdrSource_TagsPq()
    {
        var d = HdrPolicy.Decide(true);
        Assert.That(d.TagPq, Is.True);
        Assert.That(d.Mapper, Is.EqualTo(HdrToneMapper.Compositor));
    }
}
