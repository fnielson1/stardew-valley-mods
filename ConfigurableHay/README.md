# Configurable Hay
Set how often and how much hay you get from cutting grass, and how much your Junimos get from harvesting wheat.

Download it from [Nexus Mods](https://www.nexusmods.com/stardewvalley/mods/57940). It needs [SMAPI](https://smapi.io) and Stardew Valley 1.6.

## Settings
Edit `config.json` in the mod's folder, or use [Generic Mod Config Menu](https://www.nexusmods.com/stardewvalley/mods/5098) in game. The defaults are the base game's values.

| Setting | Default | What it does |
| --- | --- | --- |
| Basic scythe hay chance (`BasicScytheHayChance`) | 50 | Percentage chance of hay when cutting grass with the basic scythe, from 0 to 100. |
| Golden scythe hay chance (`GoldenScytheHayChance`) | 75 | The same, for the golden scythe. |
| Iridium scythe hay chance (`IridiumScytheHayChance`) | 100 | The same, for the iridium scythe. |
| Hay per cut (`HayPerCut`) | 1 | Hay from normal grass when a cut gives hay, from 1 to 10. |
| Blue grass hay per cut (`BlueGrassHayPerCut`) | 2 | The same, for blue grass. |
| Junimo wheat hay chance (`JunimoWheatHayChance`) | 40 | Percentage chance that a Junimo harvesting wheat also takes hay to its hut. |
| Junimo wheat hay amount (`JunimoWheatHayAmount`) | 1 | Hay the Junimo takes when that happens, from 1 to 10. |

## Things to know
- **Junimos don't cut grass.** Their hay comes only from wheat, and goes into the Junimo Hut, not the silo.
- **Your own wheat harvest is unchanged.**
- **Winter reduces the scythe chances** to about a third, as in the base game.
- **Scythes added by other mods are unaffected.**
- **In multiplayer,** the Junimo settings are the host's, and each player's scythe settings are their own.
- **Don't run it with Hay Configurable.** If that's installed, it stays in charge of grass, and only the Junimo settings here apply.

---
Part of [stardew-valley-mods](../README.md), which has how to build and contribute.
