using GlyphLens.Core.Capture;
using GlyphLens.Core.Models;
namespace GlyphLens.Core.Tests.Capture;
public sealed class LatestFrameMailboxReleaseTests
{
    private static CapturedFrame Frame(long sequence, Action<byte[]>? release = null) => new(new FrameMetadata("synthetic",1,1,4,PixelFormat.Bgra8,DateTimeOffset.UnixEpoch,sequence),new byte[4],release);
    [Fact]
    public async Task PublishSignalsWaiterEvenWhenPreviousReleaseThrows()
    {
        using var mailbox = new LatestFrameMailbox();
        var expected = new InvalidOperationException("synthetic release");
        mailbox.Publish(Frame(1,_=>throw expected));
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(2));
        var wait = mailbox.WaitForNewerAsync(1, timeout.Token).AsTask();
        Assert.Same(expected, Assert.Throws<InvalidOperationException>(()=>mailbox.Publish(Frame(2))));
        var latest = await wait;
        Assert.Equal(2L, latest!.Value.Version);
        latest.Value.Frame.Dispose();
    }
    [Fact]
    public async Task DisposeSignalsWaiterEvenWhenReleaseThrows()
    {
        using var mailbox = new LatestFrameMailbox();
        var expected = new InvalidOperationException("synthetic release");
        mailbox.Publish(Frame(1,_=>throw expected));
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(2));
        var wait = mailbox.WaitForNewerAsync(1, timeout.Token).AsTask();
        Assert.Same(expected, Assert.Throws<InvalidOperationException>(()=>mailbox.Dispose()));
        Assert.Null(await wait);
    }
}
