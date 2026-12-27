using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using StardewModdingAPI;
using StardewValley;
using StardewValley.Characters;
using StardewValley.TerrainFeatures;

namespace ConfigurableHay;

/// <summary>Harmony patches which replace the base game's hard-coded hay chances and amounts with the settings.</summary>
/// <remarks>Each patch checks that the code looks as expected, and leaves the method unchanged otherwise. Other mods patch these methods too, so they match on what the code does rather than on positions.</remarks>
internal static class HayPatches
{
    /*********
    ** Fields
    *********/
    /// <summary>The mod settings.</summary>
    private static ModConfig Config = new();

    /// <summary>Writes messages to the SMAPI log.</summary>
    private static IMonitor Monitor = null!;


    /*********
    ** Public methods
    *********/
    /// <summary>Apply the patches.</summary>
    /// <param name="harmony">The Harmony instance.</param>
    /// <param name="config">The mod settings, read each time hay is given.</param>
    /// <param name="monitor">Writes messages to the SMAPI log.</param>
    /// <param name="patchGrass">Whether to change the hay from cutting grass.</param>
    public static void Apply(Harmony harmony, ModConfig config, IMonitor monitor, bool patchGrass)
    {
        HayPatches.Config = config;
        HayPatches.Monitor = monitor;

        if (patchGrass)
        {
            harmony.Patch(
                original: AccessTools.Method(typeof(Grass), nameof(Grass.TryDropItemsOnCut)),
                transpiler: new HarmonyMethod(typeof(HayPatches), nameof(HayPatches.TranspileGrassCut))
            );
        }

        harmony.Patch(
            original: AccessTools.Method(typeof(Crop), nameof(Crop.harvest)),
            transpiler: new HarmonyMethod(typeof(HayPatches), nameof(HayPatches.TranspileHarvest))
        );
    }


    /*********
    ** Private methods
    *********/
    /// <summary>Change the hay chance of each scythe and the hay each cut gives, in <see cref="Grass.TryDropItemsOnCut"/>.</summary>
    private static IEnumerable<CodeInstruction> TranspileGrassCut(IEnumerable<CodeInstruction> instructions)
    {
        List<CodeInstruction> original = instructions.ToList();
        List<CodeInstruction> code = original.Select(p => new CodeInstruction(p)).ToList();

        // the chance of each scythe: a constant for the iridium, golden and any other scythe
        foreach (double vanillaChance in new[] { 1.0, 0.75, 0.5 })
        {
            int index = code.FindIndex(p => p.opcode == OpCodes.Ldc_R8 && p.operand is double value && value == vanillaChance);
            if (index < 0)
                return HayPatches.Fail(original, "scythe hay chances");

            CodeInstruction loadTool = new(OpCodes.Ldarg_1);
            loadTool.MoveLabelsFrom(code[index]);
            code.Insert(index, loadTool);
            code.Insert(index + 2, new CodeInstruction(OpCodes.Call, AccessTools.Method(typeof(HayPatches), nameof(HayPatches.GetScytheChance))));
        }

        // the amount: change the local count after it's set, so both the silo and the on-screen message use it
        int store = code.FindIndex(p => p.opcode == OpCodes.Call && p.operand is MethodInfo { Name: nameof(GameLocation.StoreHayInAnySilo) });
        if (store < 4 || !code[store - 4].IsStloc() || !code[store - 3].IsLdloc())
            return HayPatches.Fail(original, "hay per cut");

        code.InsertRange(store - 3, new[]
        {
            new CodeInstruction(code[store - 3].opcode, code[store - 3].operand),
            new CodeInstruction(OpCodes.Call, AccessTools.Method(typeof(HayPatches), nameof(HayPatches.GetGrassHay))),
            new CodeInstruction(code[store - 4].opcode, code[store - 4].operand)
        });
        return code;
    }

    /// <summary>Change the hay a Junimo gets from harvesting wheat, in <see cref="Crop.harvest"/>. The player's own wheat harvest is unchanged.</summary>
    private static IEnumerable<CodeInstruction> TranspileHarvest(IEnumerable<CodeInstruction> instructions, MethodBase original)
    {
        List<CodeInstruction> originalCode = instructions.ToList();
        List<CodeInstruction> code = originalCode.Select(p => new CodeInstruction(p)).ToList();
        int junimoArg = 1 + original.GetParameters().ToList().FindIndex(p => p.ParameterType == typeof(JunimoHarvester));

        // the wheat branch is `if (random.NextDouble() < 0.4)`, then the hay is created and given to the Junimo or dropped
        int hay = code.FindIndex(p => p.opcode == OpCodes.Ldstr && p.operand is "(O)178");
        int chance = hay < 0 ? -1 : code.FindLastIndex(hay, p => p.opcode == OpCodes.Ldc_R8 && p.operand is double value && value == 0.4);
        int deposit = hay < 0 ? -1 : code.FindIndex(hay, p => p.operand is MethodInfo { Name: nameof(JunimoHarvester.tryToAddItemToHut) });
        if (junimoArg < 1 || chance < 0 || deposit < 1 || code[deposit - 1].operand is not MethodInfo { Name: nameof(Item.getOne) })
            return HayPatches.Fail(originalCode, "Junimo wheat hay");

        // only the Junimo's copy of the hay gets the configured amount
        code[deposit - 1].opcode = OpCodes.Call;
        code[deposit - 1].operand = AccessTools.Method(typeof(HayPatches), nameof(HayPatches.CreateJunimoHay));

        CodeInstruction loadJunimo = new(OpCodes.Ldarg, junimoArg);
        loadJunimo.MoveLabelsFrom(code[chance]);
        code.Insert(chance, loadJunimo);
        code.Insert(chance + 2, new CodeInstruction(OpCodes.Call, AccessTools.Method(typeof(HayPatches), nameof(HayPatches.GetWheatChance))));
        return code;
    }

    /// <summary>Log that part of the game's code wasn't as expected, and keep it unchanged.</summary>
    private static List<CodeInstruction> Fail(List<CodeInstruction> original, string setting)
    {
        HayPatches.Monitor.Log($"Couldn't change the {setting}, because the game's code isn't as expected (maybe after a game update, or because of another mod). It works as usual instead.", LogLevel.Error);
        return original;
    }

    /// <summary>Get the chance to get hay from grass with a scythe.</summary>
    private static double GetScytheChance(Tool tool, double vanillaChance)
    {
        return HayPatches.Config.GetScytheChance(tool?.ItemId, vanillaChance);
    }

    /// <summary>Get how much hay a cut of grass gives.</summary>
    private static int GetGrassHay(int vanillaCount)
    {
        return HayPatches.Config.GetGrassHay(vanillaCount);
    }

    /// <summary>Get the chance of hay from a wheat harvest.</summary>
    private static double GetWheatChance(JunimoHarvester? junimo, double vanillaChance)
    {
        return junimo != null
            ? HayPatches.Config.GetJunimoWheatChance()
            : vanillaChance;
    }

    /// <summary>Create the hay a Junimo takes to its hut.</summary>
    private static Item CreateJunimoHay(Item hay)
    {
        Item copy = hay.getOne();
        copy.Stack = HayPatches.Config.GetJunimoWheatAmount();
        return copy;
    }
}
