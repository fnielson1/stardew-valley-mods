using System.Collections.Generic;
using System.Globalization;
using HarmonyLib;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;
using StardewValley.GameData.Machines;
using StardewValley.Objects;

namespace CustomCaskAging;

/// <summary>The mod entry point.</summary>
internal sealed class ModEntry : Mod
{
    /*********
    ** Fields
    *********/
    /// <summary>The <c>modData</c> key for the speed a keg's time left was worked out for, if it isn't the base game's.</summary>
    private const string KegSpeedKey = "fnielson.CustomCaskAging/KegSpeed";

    /// <summary>The mod settings.</summary>
    private ModConfig Config = new();


    /*********
    ** Public methods
    *********/
    /// <inheritdoc />
    public override void Entry(IModHelper helper)
    {
        this.Config = helper.ReadConfig<ModConfig>();
        foreach (string ruleId in CaskRules.BaseGameRuleIds)
        {
            float configured = this.Config.GetConfiguredMultiplier(ruleId) ?? ModConfig.DefaultMultiplier;
            float effective = ModConfig.Clamp(configured);
            if (effective != configured)
                this.Monitor.Log($"The {ruleId} aging multiplier {configured} isn't between {ModConfig.MinMultiplier} and {ModConfig.MaxMultiplier}, so {effective} is used instead.", LogLevel.Warn);
        }

        foreach (string ruleId in KegRules.BaseGameRuleIds)
        {
            float configured = this.Config.GetConfiguredKegMultiplier(ruleId) ?? ModConfig.DefaultMultiplier;
            float effective = ModConfig.Clamp(configured);
            if (effective != configured)
                this.Monitor.Log($"The {ruleId} keg multiplier {configured} isn't between {ModConfig.MinMultiplier} and {ModConfig.MaxMultiplier}, so {effective} is used instead.", LogLevel.Warn);
        }

        KegPatches.Apply(new Harmony(this.ModManifest.UniqueID), this.OnKegStarted);

        helper.Events.Content.AssetRequested += this.OnAssetRequested;
        helper.Events.GameLoop.GameLaunched += (_, _) => new ConfigMenu(helper, this.ModManifest, this.Config, this.OnConfigSaved).Register();

        // a cask keeps the rate, and a keg the time left, it got when something was put in it, so bring the ones
        // already in use up to date before they progress: when a save loads, and before each night (which passes
        // after DayEnding)
        helper.Events.GameLoop.SaveLoaded += (_, _) => this.UpdateMachinesInUse();
        helper.Events.GameLoop.DayEnding += (_, _) => this.UpdateMachinesInUse();
    }


    /*********
    ** Private methods
    *********/
    /// <inheritdoc cref="IContentEvents.AssetRequested" />
    private void OnAssetRequested(object? sender, AssetRequestedEventArgs e)
    {
        // late, so every mod's cask and keg rules are already in place and this mod only has to skip the ones it doesn't own
        if (!e.NameWithoutLocale.IsEquivalentTo("Data/Machines"))
            return;

        e.Edit(asset =>
        {
            IDictionary<string, MachineData> machines = asset.AsDictionary<string, MachineData>().Data;
            this.EditCask(machines);
            this.EditKeg(machines);
        }, AssetEditPriority.Late);
    }

    /// <summary>Speed up or slow down the base game's keg rules.</summary>
    /// <param name="machines">The machine data to edit.</param>
    private void EditKeg(IDictionary<string, MachineData> machines)
    {
        if (!machines.TryGetValue(KegRules.KegMachineId, out MachineData? keg) || keg.OutputRules == null)
        {
            this.Monitor.Log("Couldn't find the keg in the game's machine data, so keg times are unchanged.", LogLevel.Warn);
            return;
        }

        foreach (MachineOutputRule rule in keg.OutputRules)
        {
            float? multiplier = this.Config.GetEffectiveKegMultiplier(rule.Id);
            if (multiplier.HasValue && ModEntry.IsTimedInMinutes(rule))
                rule.MinutesUntilReady = KegRules.ScaleMinutes(rule.MinutesUntilReady, multiplier.Value);
        }
    }

    /// <summary>Get whether a rule's time is set in minutes, rather than days.</summary>
    /// <param name="rule">The output rule.</param>
    private static bool IsTimedInMinutes(MachineOutputRule rule)
    {
        return rule.DaysUntilReady < 0 && rule.MinutesUntilReady > 0;
    }

    /// <summary>Get the speed the settings call for in a keg which is working.</summary>
    /// <param name="keg">The keg.</param>
    /// <returns>Returns the speed, or <c>null</c> if it's working on a rule this mod doesn't change.</returns>
    private float? GetKegSpeed(StardewValley.Object keg)
    {
        string? ruleId = keg.lastOutputRuleId.Value;
        MachineOutputRule? rule = keg.GetMachineData()?.OutputRules?.Find(p => p.Id == ruleId);
        return rule != null && ModEntry.IsTimedInMinutes(rule)
            ? this.Config.GetEffectiveKegMultiplier(ruleId)
            : null;
    }

    /// <summary>Record the speed a keg was filled at.</summary>
    /// <param name="keg">The keg.</param>
    private void OnKegStarted(StardewValley.Object keg)
    {
        this.SetRecordedSpeed(keg, this.GetKegSpeed(keg) ?? 1f);
    }

    /// <summary>Record the speed a keg's time left was worked out for.</summary>
    /// <param name="keg">The keg.</param>
    /// <param name="speed">The speed.</param>
    private void SetRecordedSpeed(StardewValley.Object keg, float speed)
    {
        // nothing is recorded at the base game's speed, which leaves the save as it was
        if (speed == 1f)
            keg.modData.Remove(ModEntry.KegSpeedKey);
        else
            keg.modData[ModEntry.KegSpeedKey] = KegRules.FormatSpeed(speed);
    }

    /// <summary>Speed up or slow down the aging of the base game's cask rules.</summary>
    /// <param name="machines">The machine data to edit.</param>
    private void EditCask(IDictionary<string, MachineData> machines)
    {
        if (!machines.TryGetValue(CaskRules.CaskMachineId, out MachineData? cask) || cask.OutputRules == null)
        {
            this.Monitor.Log("Couldn't find the cask in the game's machine data, so aging rates are unchanged.", LogLevel.Warn);
            return;
        }

        foreach (MachineOutputRule rule in cask.OutputRules)
        {
            float? multiplier = this.Config.GetEffectiveMultiplier(rule.Id);
            if (!multiplier.HasValue || rule.OutputItem == null)
                continue;

            foreach (MachineItemOutput output in rule.OutputItem)
            {
                output.CustomData ??= new Dictionary<string, string>();
                output.CustomData.TryGetValue(CaskRules.AgingMultiplierKey, out string? current);
                output.CustomData[CaskRules.AgingMultiplierKey] = CaskRules.Scale(current, multiplier.Value, CultureInfo.CurrentCulture);
            }
        }
    }

    /// <summary>Give the casks and kegs which already have something in them the speed the settings now call for, so a change applies to what's already in them.</summary>
    private void UpdateMachinesInUse()
    {
        // machines are synced to the other players, so only the host changes them
        if (!Context.IsMainPlayer)
            return;

        int casks = 0;
        int kegs = 0;
        Utility.ForEachLocation(location =>
        {
            foreach (StardewValley.Object obj in location.objects.Values)
            {
                if (obj is Cask cask)
                {
                    if (this.UpdateCask(cask, location))
                        casks++;
                }
                else if (obj.QualifiedItemId == KegRules.KegMachineId && this.UpdateKeg(obj))
                    kegs++;
            }
            return true;
        });

        if (casks > 0)
            this.Monitor.Log($"Updated the aging rate of {casks} {(casks == 1 ? "cask" : "casks")}.", LogLevel.Debug);
        if (kegs > 0)
            this.Monitor.Log($"Updated the time left in {kegs} {(kegs == 1 ? "keg" : "kegs")}.", LogLevel.Debug);
    }

    /// <summary>Change the time left in a working keg to match the speed the settings now call for.</summary>
    /// <param name="keg">The keg.</param>
    /// <returns>Returns whether the keg's time left changed.</returns>
    private bool UpdateKeg(StardewValley.Object keg)
    {
        if (keg.heldObject.Value == null || keg.readyForHarvest.Value || keg.MinutesUntilReady <= 0)
            return false;

        float? speed = this.GetKegSpeed(keg);
        keg.modData.TryGetValue(ModEntry.KegSpeedKey, out string? text);
        float recorded = KegRules.ParseSpeed(text);
        if (!speed.HasValue || speed.Value == recorded)
            return false;

        keg.MinutesUntilReady = KegRules.RescaleMinutes(keg.MinutesUntilReady, recorded, speed.Value);
        this.SetRecordedSpeed(keg, speed.Value);
        return true;
    }

    /// <summary>Give a cask the rate the settings now call for.</summary>
    /// <remarks>It asks the game which rule the item in the cask matches, the same way it does when you put something in, so an item that matches one of another mod's rules, like Custom Cask Mod's, is left alone.</remarks>
    /// <param name="cask">The cask.</param>
    /// <param name="location">The location containing the cask.</param>
    /// <returns>Returns whether the cask's rate changed.</returns>
    private bool UpdateCask(Cask cask, GameLocation location)
    {
        StardewValley.Object? held = cask.heldObject.Value;
        if (held == null || held.Quality >= 4)
            return false;

        MachineData? data = cask.GetMachineData();
        if (data == null || !MachineDataUtility.TryGetMachineOutputRule(cask, data, MachineOutputTrigger.ItemPlacedInMachine, held, Game1.player, location, out MachineOutputRule? rule, out _, out _, out _) || !CaskRules.IsBaseGameRule(rule.Id))
            return false;

        MachineItemOutput? output = MachineDataUtility.GetOutputData(cask, data, rule, held, Game1.player, location);
        string? text = null;
        output?.CustomData?.TryGetValue(CaskRules.AgingMultiplierKey, out text);
        if (!CaskRules.TryParseRate(text, CultureInfo.CurrentCulture, out float rate) || cask.agingRate.Value == rate)
            return false;

        cask.agingRate.Value = rate;
        return true;
    }

    /// <summary>Apply the settings after they're saved in Generic Mod Config Menu.</summary>
    private void OnConfigSaved()
    {
        this.Helper.WriteConfig(this.Config);
        this.Helper.GameContent.InvalidateCache("Data/Machines");
        if (Context.IsWorldReady)
            this.UpdateMachinesInUse();
    }
}
