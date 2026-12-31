namespace HighlightCrops;

/// <summary>Decides which patches of tilled soil and which trees the overlay highlights.</summary>
internal static class HighlightRules
{
    /// <summary>Get whether to highlight a patch of tilled soil.</summary>
    /// <param name="hasObject">Whether something is placed on it, like a sprinkler or scarecrow.</param>
    /// <param name="hasCrop">Whether anything is planted in it.</param>
    /// <param name="isDead">Whether what's planted in it has died.</param>
    /// <param name="readyForHarvest">Whether what's planted in it can be harvested now.</param>
    /// <param name="highlightEmpty">Whether to highlight soil with nothing planted in it.</param>
    /// <param name="highlightReady">Whether to highlight crops which are ready to harvest.</param>
    public static bool ShouldHighlight(bool hasObject, bool hasCrop, bool isDead, bool readyForHarvest, bool highlightEmpty, bool highlightReady)
    {
        if (hasObject)
            return false;

        if (!hasCrop)
            return highlightEmpty;

        return highlightReady && readyForHarvest && !isDead;
    }

    /// <summary>Get whether to highlight a tree which a tapper can be put on but isn't on yet. This follows the game's own rules for placing one.</summary>
    /// <param name="canBeTapped">Whether this type of tree gives anything when tapped.</param>
    /// <param name="isGrown">Whether the tree is fully grown.</param>
    /// <param name="isStump">Whether it's been chopped down to a stump.</param>
    /// <param name="hasObject">Whether something is already on its tile, like a tapper.</param>
    /// <param name="isSummerGreenRainTree">Whether it's a green rain's temporary tree during summer, which can't be tapped.</param>
    /// <param name="highlightTappable">Whether to highlight trees which can be tapped.</param>
    public static bool ShouldHighlightTree(bool canBeTapped, bool isGrown, bool isStump, bool hasObject, bool isSummerGreenRainTree, bool highlightTappable)
    {
        return highlightTappable && canBeTapped && isGrown && !isStump && !hasObject && !isSummerGreenRainTree;
    }
}
