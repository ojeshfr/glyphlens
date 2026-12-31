using GlyphLens.Core.Models;
namespace GlyphLens.Core.Tests.Models;
public sealed class ScreenTextRegionBoundsValidationTests
{
    private static ScreenTextRegion Make(int x,int y,int width,int height)=>new(Guid.NewGuid(),"synthetic",x,y,width,height,DetectionSource.Ocr,null,null,DateTimeOffset.UnixEpoch);
    [Fact]
    public void RejectsOverflowingRightAndBottomEdges()
    {
        Assert.Equal("width",Assert.Throws<ArgumentOutOfRangeException>(()=>Make(int.MaxValue-10,0,20,1)).ParamName);
        Assert.Equal("height",Assert.Throws<ArgumentOutOfRangeException>(()=>Make(0,int.MaxValue-10,1,20)).ParamName);
    }
    [Fact]
    public void PreservesBoundaryAndNegativeOrigin()
    {
        Assert.Equal(int.MaxValue,Make(int.MaxValue-10,0,10,1).X+10);
        var negative=Make(-10,-20,20,30);
        Assert.Equal(-10,negative.X);Assert.Equal(-20,negative.Y);
        Assert.Equal(10,negative.X+negative.Width);
    }
}
