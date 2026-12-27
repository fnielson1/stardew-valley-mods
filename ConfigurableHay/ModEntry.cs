using HarmonyLib;
using StardewModdingAPI;

namespace ConfigurableHay;

/// <summary>The mod entry point.</summary>
internal sealed class ModEntry : Mod
{
    /*********
    ** Fields
    *********/
    /// <summary>The unique ID of the Hay Configurable mod, which changes the same hay from grass.</summary>
    private const string HayConfigurableId = "someoneinblue.HayConfigurable";


    /*********
    ** Public methods
    *********/
    /// <inheritdoc />
    public override void Entry(IModHelper helper)
    {
        ModConfig config = helper.ReadConfig<ModConfig>();

        bool patchGrass = !helper.ModRegistry.IsLoaded(ModEntry.HayConfigurableId);
        if (!patchGrass)
            this.Monitor.Log("Hay Configurable is installed, so the scythe and hay per cut settings here do nothing. Remove it from your Mods folder to use them.", LogLevel.Warn);

        HayPatches.Apply(new Harmony(this.ModManifest.UniqueID), config, this.Monitor, patchGrass);

        helper.Events.GameLoop.GameLaunched += (_, _) => new ConfigMenu(helper, this.ModManifest, config).Register();
    }
}
