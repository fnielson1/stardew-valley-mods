using Xunit;

namespace HighlightCrops.Tests;

public class HighlightRulesTests
{
    [Theory]
    [InlineData(true, true)]
    [InlineData(true, false)]
    [InlineData(false, true)]
    [InlineData(false, false)]
    public void ShouldHighlight_EmptySoil_FollowsHighlightEmpty(bool highlightEmpty, bool highlightReady)
    {
        Assert.Equal(highlightEmpty, HighlightRules.ShouldHighlight(hasObject: false, hasCrop: false, isDead: false, readyForHarvest: false, highlightEmpty, highlightReady));
    }

    [Theory]
    [InlineData(true, true)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(false, false)]
    public void ShouldHighlight_ReadyCrop_FollowsHighlightReady(bool highlightEmpty, bool highlightReady)
    {
        Assert.Equal(highlightReady, HighlightRules.ShouldHighlight(hasObject: false, hasCrop: true, isDead: false, readyForHarvest: true, highlightEmpty, highlightReady));
    }

    [Fact]
    public void ShouldHighlight_GrowingCrop_IsNotHighlighted()
    {
        Assert.False(HighlightRules.ShouldHighlight(hasObject: false, hasCrop: true, isDead: false, readyForHarvest: false, highlightEmpty: true, highlightReady: true));
    }

    [Fact]
    public void ShouldHighlight_DeadCrop_IsNotHighlighted()
    {
        Assert.False(HighlightRules.ShouldHighlight(hasObject: false, hasCrop: true, isDead: true, readyForHarvest: true, highlightEmpty: true, highlightReady: true));
    }

    [Fact]
    public void ShouldHighlightTree_GrownUntappedTree_IsHighlighted()
    {
        Assert.True(HighlightRules.ShouldHighlightTree(canBeTapped: true, isGrown: true, isStump: false, hasObject: false, isSummerGreenRainTree: false, highlightTappable: true));
    }

    [Theory]
    [InlineData(false, true, false, false, false, true)] // a type which can't be tapped
    [InlineData(true, false, false, false, false, true)] // still growing
    [InlineData(true, true, true, false, false, true)] // a stump
    [InlineData(true, true, false, true, false, true)] // already has a tapper or something else on it
    [InlineData(true, true, false, false, true, true)] // a green rain tree in summer
    [InlineData(true, true, false, false, false, false)] // turned off
    public void ShouldHighlightTree_OtherTrees_AreNotHighlighted(bool canBeTapped, bool isGrown, bool isStump, bool hasObject, bool isSummerGreenRainTree, bool highlightTappable)
    {
        Assert.False(HighlightRules.ShouldHighlightTree(canBeTapped, isGrown, isStump, hasObject, isSummerGreenRainTree, highlightTappable));
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void ShouldHighlight_SoilWithObject_IsNotHighlighted(bool hasCrop, bool readyForHarvest)
    {
        Assert.False(HighlightRules.ShouldHighlight(hasObject: true, hasCrop, isDead: false, readyForHarvest, highlightEmpty: true, highlightReady: true));
    }
}
