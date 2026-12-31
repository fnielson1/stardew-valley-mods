# Brewing Speed
**[Download the latest version](https://www.nexusmods.com/stardewvalley/mods/55589)**, then unzip it into your game's `Mods` folder.

Makes everything a cask takes age faster or slower, with a multiplier of its own for each: wine, cheese, goat cheese, mead, pale ale and beer. Set wine to 2x and it ages twice as fast, so gold wine becomes iridium in 14 days instead of 28.

Kegs have their own settings, separate from the casks': wine, juice, beer, pale ale, mead, green tea, coffee and vinegar.

It needs [SMAPI](https://smapi.io) and Stardew Valley 1.6. It works with or without [Custom Cask Mod](https://www.nexusmods.com/stardewvalley/mods/2642): this mod only changes the base game's cask and keg rules, so anything Custom Cask Mod adds, or that you set in its `CaskData.json`, keeps its own rate.

## Settings
Every setting goes from 0.25 to 10, where 1 is the base game's speed.

Edit `config.json` in the mod's folder, or use [Generic Mod Config Menu](https://www.nexusmods.com/stardewvalley/mods/5098) in game.

### Casks
| Setting | Default | What it does |
| --- | --- | --- |
| Cheese aging speed (`CheeseMultiplier`) | 1 | How many times faster than the base game cheese ages, from 0.25 to 10. 1 is the base game's speed, 2 takes half as long, 2.25 takes a little under half the time, and 0.5 takes twice as long. |
| Goat cheese aging speed (`GoatCheeseMultiplier`) | 1 | The same, for goat cheese. |
| Wine aging speed (`WineMultiplier`) | 1 | The same, for wine. |
| Mead aging speed (`MeadMultiplier`) | 1 | The same, for mead. |
| Pale ale aging speed (`PaleAleMultiplier`) | 1 | The same, for pale ale. |
| Beer aging speed (`BeerMultiplier`) | 1 | The same, for beer. |

### Kegs
| Setting | Default | What it does |
| --- | --- | --- |
| Wine speed (`KegWineMultiplier`) | 1 | How many times faster than the base game a keg makes wine. |
| Juice speed (`KegJuiceMultiplier`) | 1 | How many times faster than the base game a keg makes juice. |
| Beer speed (`KegBeerMultiplier`) | 1 | How many times faster than the base game a keg makes beer. |
| Pale ale speed (`KegPaleAleMultiplier`) | 1 | How many times faster than the base game a keg makes pale ale. |
| Mead speed (`KegMeadMultiplier`) | 1 | How many times faster than the base game a keg makes mead. |
| Green tea speed (`KegGreenTeaMultiplier`) | 1 | How many times faster than the base game a keg makes green tea. |
| Coffee speed (`KegCoffeeMultiplier`) | 1 | How many times faster than the base game a keg makes coffee. |
| Vinegar speed (`KegVinegarMultiplier`) | 1 | How many times faster than the base game a keg makes vinegar. |

## Things to know
- **It multiplies each item's own speed.** The base game doesn't age everything equally: cheese ages 4 times as fast as wine, for example. Each setting multiplies its own item's speed, so cheese at 2x is twice as fast as before. At the default of 1x nothing changes.
- **It speeds up what's already in your casks.** A cask remembers its rate when you put something in, so the mod brings every cask which already has something in it up to date when a save loads, before each night's aging, and when you save the setting in Generic Mod Config Menu. If you edit `config.json` by hand, restart the game or wait for the next night.
- **It speeds up what's already in your kegs, too.** It happens at the same times as for casks, and only the time left changes: a keg halfway done stays halfway done.
- **In multiplayer, everyone should install it.** The settings of whoever fills a machine are used at first, and the host's take over overnight. A player without the mod who refills a keg you changed can leave it with the wrong time.
- **Custom Cask Mod's own rates aren't multiplied.** If its `CaskData.json` lists an item or category, that rate is used for it as written.

---
Part of [stardew-valley-mods](../README.md), which has how to build and contribute.
