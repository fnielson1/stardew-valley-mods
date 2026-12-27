using System;
using Shared;
using StardewModdingAPI;

namespace ConfigurableHay;

/// <summary>Adds the mod settings to Generic Mod Config Menu, if it's installed.</summary>
internal class ConfigMenu
{
    /*********
    ** Fields
    *********/
    /// <summary>The unique ID of the Generic Mod Config Menu mod.</summary>
    private const string GenericModConfigMenuId = "spacechase0.GenericModConfigMenu";

    /// <summary>The SMAPI API for this mod.</summary>
    private readonly IModHelper Helper;

    /// <summary>This mod's manifest.</summary>
    private readonly IManifest Manifest;

    /// <summary>The mod settings.</summary>
    private readonly ModConfig Config;


    /*********
    ** Public methods
    *********/
    /// <summary>Construct an instance.</summary>
    /// <param name="helper">The SMAPI API for this mod.</param>
    /// <param name="manifest">This mod's manifest.</param>
    /// <param name="config">The mod settings.</param>
    public ConfigMenu(IModHelper helper, IManifest manifest, ModConfig config)
    {
        this.Helper = helper;
        this.Manifest = manifest;
        this.Config = config;
    }

    /// <summary>Add the settings to Generic Mod Config Menu, if it's installed.</summary>
    public void Register()
    {
        IGenericModConfigMenuApi? menu = this.Helper.ModRegistry.GetApi<IGenericModConfigMenuApi>(ConfigMenu.GenericModConfigMenuId);
        if (menu == null)
            return;

        menu.Register(
            mod: this.Manifest,
            reset: this.Config.Reset,
            save: () => this.Helper.WriteConfig(this.Config)
        );

        this.AddChance(menu, "basic-scythe", () => this.Config.BasicScytheHayChance, value => this.Config.BasicScytheHayChance = value);
        this.AddChance(menu, "golden-scythe", () => this.Config.GoldenScytheHayChance, value => this.Config.GoldenScytheHayChance = value);
        this.AddChance(menu, "iridium-scythe", () => this.Config.IridiumScytheHayChance, value => this.Config.IridiumScytheHayChance = value);
        this.AddAmount(menu, "hay-per-cut", () => this.Config.HayPerCut, value => this.Config.HayPerCut = value);
        this.AddAmount(menu, "blue-grass-hay-per-cut", () => this.Config.BlueGrassHayPerCut, value => this.Config.BlueGrassHayPerCut = value);
        this.AddChance(menu, "junimo-wheat-chance", () => this.Config.JunimoWheatHayChance, value => this.Config.JunimoWheatHayChance = value);
        this.AddAmount(menu, "junimo-wheat-amount", () => this.Config.JunimoWheatHayAmount, value => this.Config.JunimoWheatHayAmount = value);
    }


    /*********
    ** Private methods
    *********/
    /// <summary>Add a percentage chance setting.</summary>
    private void AddChance(IGenericModConfigMenuApi menu, string key, Func<int> getValue, Action<int> setValue)
    {
        this.AddNumber(menu, key, getValue, setValue, min: 0, max: 100, interval: 5, formatValue: value => $"{value}%");
    }

    /// <summary>Add an amount of hay setting.</summary>
    private void AddAmount(IGenericModConfigMenuApi menu, string key, Func<int> getValue, Action<int> setValue)
    {
        this.AddNumber(menu, key, getValue, setValue, min: 1, max: ModConfig.MaxHay, interval: 1, formatValue: value => value.ToString());
    }

    /// <summary>Add a number setting, with its name and tooltip from the translation file.</summary>
    private void AddNumber(IGenericModConfigMenuApi menu, string key, Func<int> getValue, Action<int> setValue, int min, int max, int interval, Func<int, string> formatValue)
    {
        menu.AddNumberOption(
            mod: this.Manifest,
            getValue: getValue,
            setValue: setValue,
            name: () => this.Helper.Translation.Get($"config.{key}.name"),
            tooltip: () => this.Helper.Translation.Get($"config.{key}.desc"),
            min: min,
            max: max,
            interval: interval,
            formatValue: formatValue
        );
    }
}
