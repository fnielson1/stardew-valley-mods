using System;

namespace ConfigurableHay;

/// <summary>The mod settings, editable in <c>config.json</c> or through Generic Mod Config Menu. The defaults are the base game's values.</summary>
internal class ModConfig
{
    /// <summary>The most hay one cut or harvest can be set to give.</summary>
    public const int MaxHay = 10;

    /// <summary>The percentage chance to get hay when cutting grass with the basic scythe.</summary>
    public int BasicScytheHayChance { get; set; } = 50;

    /// <summary>The percentage chance to get hay when cutting grass with the golden scythe.</summary>
    public int GoldenScytheHayChance { get; set; } = 75;

    /// <summary>The percentage chance to get hay when cutting grass with the iridium scythe.</summary>
    public int IridiumScytheHayChance { get; set; } = 100;

    /// <summary>How much hay a successful cut of normal grass gives.</summary>
    public int HayPerCut { get; set; } = 1;

    /// <summary>How much hay a successful cut of blue grass gives.</summary>
    public int BlueGrassHayPerCut { get; set; } = 2;

    /// <summary>The percentage chance that a Junimo harvesting wheat also gets hay.</summary>
    public int JunimoWheatHayChance { get; set; } = 40;

    /// <summary>How much hay a Junimo gets when that happens.</summary>
    public int JunimoWheatHayAmount { get; set; } = 1;

    /// <summary>Get the chance to get hay from grass with a scythe, from 0 to 1.</summary>
    /// <param name="itemId">The scythe's item ID.</param>
    /// <param name="vanillaChance">The base game's chance, kept for scythes added by other mods.</param>
    public double GetScytheChance(string? itemId, double vanillaChance)
    {
        return itemId switch
        {
            "47" => ModConfig.ToChance(this.BasicScytheHayChance),
            "53" => ModConfig.ToChance(this.GoldenScytheHayChance),
            "66" => ModConfig.ToChance(this.IridiumScytheHayChance),
            _ => vanillaChance
        };
    }

    /// <summary>Get the chance that a Junimo harvesting wheat gets hay, from 0 to 1.</summary>
    public double GetJunimoWheatChance()
    {
        return ModConfig.ToChance(this.JunimoWheatHayChance);
    }

    /// <summary>Get how much hay a cut of grass gives.</summary>
    /// <param name="vanillaCount">The base game's count, which is 2 for blue grass and 1 otherwise.</param>
    public int GetGrassHay(int vanillaCount)
    {
        return ModConfig.ClampHay(vanillaCount == 2 ? this.BlueGrassHayPerCut : this.HayPerCut);
    }

    /// <summary>Get how much hay a Junimo gets from wheat.</summary>
    public int GetJunimoWheatAmount()
    {
        return ModConfig.ClampHay(this.JunimoWheatHayAmount);
    }

    /// <summary>Reset every setting to its default value.</summary>
    public void Reset()
    {
        ModConfig defaults = new();
        this.BasicScytheHayChance = defaults.BasicScytheHayChance;
        this.GoldenScytheHayChance = defaults.GoldenScytheHayChance;
        this.IridiumScytheHayChance = defaults.IridiumScytheHayChance;
        this.HayPerCut = defaults.HayPerCut;
        this.BlueGrassHayPerCut = defaults.BlueGrassHayPerCut;
        this.JunimoWheatHayChance = defaults.JunimoWheatHayChance;
        this.JunimoWheatHayAmount = defaults.JunimoWheatHayAmount;
    }

    /// <summary>Convert a percentage to a chance from 0 to 1.</summary>
    private static double ToChance(int percent)
    {
        return Math.Clamp(percent, 0, 100) / 100.0;
    }

    /// <summary>Limit an amount of hay to the range the mod accepts.</summary>
    private static int ClampHay(int amount)
    {
        return Math.Clamp(amount, 1, ModConfig.MaxHay);
    }
}
