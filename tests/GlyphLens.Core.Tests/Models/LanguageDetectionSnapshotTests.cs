using GlyphLens.Core.Models;
namespace GlyphLens.Core.Tests.Models;
public sealed class LanguageDetectionSnapshotTests
{
    [Fact]
    public void DetectedPreservesCallerOwnedCandidateList()
    {
        var first = new LanguageCandidate("fr", .8);
        var second = new LanguageCandidate("de", .2);
        var candidates = new List<LanguageCandidate>{first, second};
        var result = LanguageDetectionResult.Detected("fr", .8, candidates);
        candidates.Clear();
        Assert.Equal(2, result.Alternatives.Count);
        Assert.Same(first, result.Alternatives[0]);
        Assert.Same(second, result.Alternatives[1]);
        Assert.Throws<NotSupportedException>(() => ((IList<LanguageCandidate>)result.Alternatives).Clear());
    }
    [Fact]
    public void UndeterminedPreservesOriginalSnapshotAndEmptyLists()
    {
        var first = new LanguageCandidate("fr", .3);
        var candidates = new[] { first };
        var result = LanguageDetectionResult.Undetermined(LanguageDetectionIssue.Unknown, candidates);
        candidates[0] = new LanguageCandidate("de", .2);
        Assert.Same(first, result.Alternatives[0]);
        Assert.Equal(0, LanguageDetectionResult.Detected("en", .9).Alternatives.Count);
        Assert.Equal(0, LanguageDetectionResult.Undetermined(LanguageDetectionIssue.Unknown).Alternatives.Count);
    }
}
