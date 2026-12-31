using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace CustomCaskAging;

/// <summary>Which of the keg's output rules this mod changes, and how.</summary>
/// <remarks>
/// Unlike a cask, a keg has no aging rate: each output rule says how many minutes it takes, and the keg counts that down. So this mod shortens or lengthens the base game's rules, and records on each keg the speed it was filled at, to work out the time left if the setting changes.
/// </remarks>
internal static class KegRules
{
    /// <summary>The machine ID of the keg in <c>Data/Machines</c>.</summary>
    public const string KegMachineId = "(BC)12";

    /// <summary>The IDs of the keg's output rules in the base game: what the keg takes without any mod.</summary>
    public static readonly IReadOnlyList<string> BaseGameRuleIds = new[]
    {
        "Default_Wine",
        "Default_Juice",
        "Default_Wheat",
        "Default_Hops",
        "Default_Honey",
        "Default_TeaLeaves",
        "Default_CoffeeBeans",
        "Default_Rice"
    };

    /// <summary>Get whether a keg output rule is one of the base game's, so this mod should change how long it takes.</summary>
    /// <param name="ruleId">The rule's ID.</param>
    public static bool IsBaseGameRule(string? ruleId)
    {
        return ruleId != null && KegRules.BaseGameRuleIds.Contains(ruleId);
    }

    /// <summary>Get how many minutes something takes at a given speed.</summary>
    /// <param name="minutes">The minutes it takes at the base game's speed.</param>
    /// <param name="multiplier">How many times faster to make it.</param>
    public static int ScaleMinutes(int minutes, float multiplier)
    {
        return Math.Max(1, (int)Math.Round(minutes / (double)multiplier));
    }

    /// <summary>Get the minutes left for a keg which is already working, when its speed changes.</summary>
    /// <param name="remaining">The minutes left at the old speed.</param>
    /// <param name="oldMultiplier">The speed the minutes left were worked out for.</param>
    /// <param name="newMultiplier">The speed to change to.</param>
    public static int RescaleMinutes(int remaining, float oldMultiplier, float newMultiplier)
    {
        return Math.Max(1, (int)Math.Round(remaining * (double)oldMultiplier / newMultiplier));
    }

    /// <summary>Get the text which records a keg's speed. It's saved with the keg, so it doesn't depend on the player's number format.</summary>
    /// <param name="multiplier">The speed.</param>
    public static string FormatSpeed(float multiplier)
    {
        return multiplier.ToString("R", CultureInfo.InvariantCulture);
    }

    /// <summary>Read a keg's recorded speed. A keg without a usable one was filled at the base game's speed.</summary>
    /// <param name="text">The recorded text, if any.</param>
    public static float ParseSpeed(string? text)
    {
        return float.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out float speed) && speed > 0f && float.IsFinite(speed)
            ? speed
            : 1f;
    }
}
