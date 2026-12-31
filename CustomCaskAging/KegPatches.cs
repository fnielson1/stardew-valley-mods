using System;
using HarmonyLib;
using StardewValley.GameData.Machines;

namespace CustomCaskAging;

/// <summary>Records the speed each keg was filled at.</summary>
internal static class KegPatches
{
    /// <summary>Record the speed of a keg which just started working. Set by <see cref="Apply"/>.</summary>
    private static Action<StardewValley.Object> OnKegStarted = _ => { };

    /// <summary>Apply the patch.</summary>
    /// <param name="harmony">The Harmony instance for this mod.</param>
    /// <param name="onKegStarted">Record the speed of a keg which just started working.</param>
    public static void Apply(Harmony harmony, Action<StardewValley.Object> onKegStarted)
    {
        KegPatches.OnKegStarted = onKegStarted;
        harmony.Patch(
            original: AccessTools.Method(typeof(StardewValley.Object), nameof(StardewValley.Object.OutputMachine)),
            postfix: new HarmonyMethod(typeof(KegPatches), nameof(KegPatches.After_OutputMachine))
        );
    }

    /// <summary>Runs after a machine produces output, which is when its timer starts.</summary>
    private static void After_OutputMachine(StardewValley.Object __instance, bool __result, bool probe, bool heldObjectOnly)
    {
        if (__result && !probe && !heldObjectOnly && __instance.QualifiedItemId == KegRules.KegMachineId)
            KegPatches.OnKegStarted(__instance);
    }
}
