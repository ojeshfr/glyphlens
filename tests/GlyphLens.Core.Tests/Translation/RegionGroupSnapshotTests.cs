using GlyphLens.Core.Models;
using GlyphLens.Core.Translation;
namespace GlyphLens.Core.Tests.Translation;
public sealed class RegionGroupSnapshotTests
{
    [Fact]
    public void GroupKeepsSnapshotWhenCallerClearsList()
    {
        var first = new ScreenTextRegion(Guid.NewGuid(), "first", 0, 0, 30, 10, DetectionSource.Ocr, null, null, DateTimeOffset.UnixEpoch);
        var second = new ScreenTextRegion(Guid.NewGuid(), "second", 0, 12, 30, 10, DetectionSource.Ocr, null, null, DateTimeOffset.UnixEpoch);
        var source = new List<ScreenTextRegion>{first, second};
        var group = new RegionGroup(source, 0);
        source.Clear();
        Assert.Equal(2, group.Members.Count);
        Assert.Same(first, group.Members[0]);
        Assert.Same(second, group.Members[1]);
        Assert.Throws<NotSupportedException>(() => ((IList<ScreenTextRegion>)group.Members).Clear());
        var single = new RegionGroup(new[]{first}, 1);
        Assert.Same(first, single.Region);
        Assert.Same(first, single.Members[0]);
    }
}
