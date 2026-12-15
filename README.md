# Warm Fishing Holes

[![Total Downloads](https://img.shields.io/github/downloads/leatherneck6017/TLD-WarmFishingHoles/total.svg?label=total%20downloads)](https://github.com/leatherneck6017/TLD-WarmFishingHoles/releases)
[![Latest Downloads](https://img.shields.io/github/downloads/leatherneck6017/TLD-WarmFishingHoles/latest/total.svg?label=latest%20downloads)](https://github.com/leatherneck6017/TLD-WarmFishingHoles/releases/latest)

Ice fishing holes freeze over again on their own, and a hole you cut next to a roaring fire does it just as fast as one out in the cold. Warm Fishing Holes fixes that. While a fire (or any other heat source) is burning close to a hole, the ice doesn't grow back.

It's built for tip-ups. Set them out by a fire, go off and do something else, and the holes are still open when you come back. Holes you're just fishing at by hand are covered too.

## Features

- A hole counts as warm when the heat sources close to it add up to enough heat. By default that's 20 C from sources within 5 m.
- Any heat source counts by default, so fires, wood stoves and barrels all work. You can limit it to fires if you want.
- Pause mode (the default) stops the ice from growing while the hole is warm.
- Thaw mode also melts the ice back while the hole is warm. A bigger or closer fire melts the hole faster.
- Works on holes with a tip-up out and on idle holes.
- Sleeping and waiting are handled. If a fire runs out of fuel partway through, the hole only stays warm until then, and the rest of the time freezes as normal.
- Coming back to a hole after being away: if the fire is still going, the hole stayed warm the whole time.
- Only the heat near the hole counts. A big fire far away does nothing.

## Settings

Open OPTIONS > MOD SETTINGS > WARM FISHING HOLES. Settings are saved in `Mods/WarmFishingHoles/WarmFishingHoles.json`.

- ENABLED (default on): turns the mod on or off without uninstalling it.
- HEAT SOURCES (default ANY HEAT SOURCE): choose ANY HEAT SOURCE or FIRES ONLY.
- MINIMUM HEAT (default 20 C): how much heat the sources near the hole need to add up to before it counts as warm. From 1 to 50.
- MAXIMUM DISTANCE (default 5 M): only heat sources this close to the hole count. From 1 to 15.
- MODE (default PAUSE): PAUSE stops the ice from growing. THAW melts it back too.
- THAW RATE (default 25%): how much of a hole melts in one game hour when it's just warm enough. More heat melts it faster, up to three times this rate. Only shows up in THAW mode. From 5 to 100.
- DEBUG LOG (default off): writes to the MelonLoader log when a hole starts or stops being warm. Turn this on if something doesn't work, and include `MelonLoader/Latest.log` when you report it.

## Requirements

- The Long Dark (tested on v2.61)
- MelonLoader 0.7.2
- [ModSettings](https://github.com/DigitalzombieTLD/ModSettings)

## Installation

<details><summary>Instructions</summary>

1. Download the latest release and extract it.
2. Copy the `WarmFishingHoles` folder into your game's `Mods` folder (for example, `E:\SteamLibrary\steamapps\common\TheLongDark\Mods`), so it looks like this:

   ```
   TheLongDark
   └── Mods
       └── WarmFishingHoles
           ├── WarmFishingHoles.dll
           └── manifest.json
   ```

   MelonLoader only loads a mod in a subfolder when `manifest.json` is next to the DLL, so keep both files together.
3. Make sure ModSettings is installed too.
4. Launch the game and set your options under OPTIONS > MOD SETTINGS > WARM FISHING HOLES.

</details>

## Good to know

- The heat is what the game itself works out at the hole. A fire that's burning low gives less, so if a hole near a dying fire starts freezing again, that's why. Lower MINIMUM HEAT if you want it to hold on longer.
- The ice is held the moment the heat is enough, and it picks up again the moment it isn't.
- If a fire burned out while you were away from the area, the game doesn't remember how long it lasted, so the hole freezes as normal for all of that time. A fire that's still going when you come back keeps it open for the whole time.
- In THAW mode, a hole that had frozen all the way over can melt open again without breaking the ice.
- When you come back to a hole after being away, THAW mode melts it using the heat at the hole when you come back, since the game doesn't keep track of the heat while you were gone.

## Building from Source

<details><summary>Instructions</summary>

1. Clone or open the project in Visual Studio / .NET SDK targeting `net6.0`.
2. Update `TLDPath` in `src/WarmFishingHoles/WarmFishingHoles.csproj` to point to your The Long Dark installation directory (currently set to `E:\SteamLibrary\steamapps\common\TheLongDark`).
3. Build the project so references from `$(TLDPath)\MelonLoader\net6\*.dll`, `$(TLDPath)\MelonLoader\Il2CppAssemblies\*.dll` and `$(TLDPath)\Mods\ModSettings.dll` resolve.
4. On a successful build, `BuildActions.targets` copies `WarmFishingHoles.dll` and `manifest.json` into `Mods\WarmFishingHoles\` automatically.

</details>

## Credits

- Hinterland Studio for creating this amazing game
- Other TLD modders for inspiration and reference materials
- The TLD Modding Discord server for guidance, testing, and feedback
- Modding Framework and Libraries: MelonLoader, Harmony (HarmonyLib), Il2CppInterop, and ModSettings

## Issues

If you encounter any, please report them on the [GitHub Issues](https://github.com/leatherneck6017/TLD-WarmFishingHoles/issues) page or contact me directly on the [TLD Modding Discord](https://discord.gg/tldmodding) (@leatherneck6017).

## AI Disclaimer

AI tools were consulted during the development of this mod as part of my learning process for exploring The Long Dark's IL2CPP APIs and troubleshooting. All code was tested and verified in-game.

## License

This project is open source and available under the [MIT License](LICENSE.txt).
