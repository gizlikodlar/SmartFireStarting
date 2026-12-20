# Smart Fire Starting

[![Version](https://img.shields.io/github/v/release/gizlikodlar/SmartFireStarting.svg?style=flat&label=Version&labelColor=41454a&color=28679b)](https://github.com/gizlikodlar/SmartFireStarting/releases/latest)
[![Total Downloads](https://img.shields.io/github/downloads/gizlikodlar/SmartFireStarting/SmartFireStarting.dll.svg?style=flat&label=Total%20Downloads&labelColor=41454a&color=18743a&displayAssetName=false)](https://github.com/gizlikodlar/SmartFireStarting/releases)
[![Latest Downloads](https://img.shields.io/github/downloads/gizlikodlar/SmartFireStarting/latest/SmartFireStarting.dll.svg?style=flat&label=Latest%20Downloads&labelColor=41454a&color=28679b&displayAssetName=false)](https://github.com/gizlikodlar/SmartFireStarting/releases/latest)
[![Stars](https://img.shields.io/github/stars/gizlikodlar/SmartFireStarting.svg?style=flat&label=Stars&labelColor=41454a&color=925c00)](https://github.com/gizlikodlar/SmartFireStarting/stargazers)
[![Watchers](https://img.shields.io/github/watchers/gizlikodlar/SmartFireStarting.svg?style=flat&label=Watchers&labelColor=41454a&color=6741a6)](https://github.com/gizlikodlar/SmartFireStarting/watchers)

Smart Fire Starting selects usable default materials when you open the fire-starting screen in The Long Dark. You can change each selection manually. Opening the screen again reapplies the priorities.

[![Download Mod](docs/badges/download-mod.svg)](https://github.com/gizlikodlar/SmartFireStarting/releases/latest)
[![Optional Test Kit](docs/badges/optional-test-kit.svg)](https://github.com/gizlikodlar/SmartFireStarting/releases/tag/testkit-v1.0.0)
[![All Releases](docs/badges/all-releases.svg)](https://github.com/gizlikodlar/SmartFireStarting/releases)

The Test Kit is optional and intended for testing.

## Default selection priorities

| ![Priority](docs/badges/priority.svg) | ![Fire Starter](docs/badges/fire-starter.svg) | ![Tinder](docs/badges/tinder.svg) | ![Fuel](docs/badges/fuel.svg) | ![Accelerant](docs/badges/accelerant.svg) |
| ---: | --- | --- | --- | --- |
| 1 | Burning Torch | Tinder Plug | Fully read research book | Accelerant (excluded) |
| 2 | Burning Flare (red) | Newsprint | Ordinary book | Gunpowder (excluded) |
| 3 | Burning Marine Flare (blue) | Newsprint Roll | Stick | Lamp Oil (excluded) |
| 4 | Magnifying Lens | Cat Tail Head | Reclaimed Wood |  |
| 5 | Firestriker | Birch Bark (excluded) | Cedar Firewood |  |
| 6 | Wooden Matches | | Fir Firewood |  |
| 7 | Cardboard Matches | | Torch (excluded) |  |
| 8 | | | Unread or partially read research book (excluded) |  |

| Selection | Rule |
| --- | --- |
| Burning Torch and Flares | Only already-burning torches, red flares, and blue marine flares are eligible for automatic selection. |
| Magnifying Lens | Automatically selected only when there is sufficient direct sunlight and the current location allows its use. Skipped at night, indoors, or when weather conditions prevent its use. |
| Tinder | Defaults to None when tinder is optional, starting at Fire Starting level 3. |
| Accelerant | The default order is Accelerant, Gunpowder, then Lamp Oil. When all three are excluded, the panel selects **None**. |
| Research books | Fully read, unread, and partially read books are identified by their reading progress. Unread and partially read books share one category that is excluded by default. |

Fire-starting success chances, duration, experience, and other game mechanics remain unchanged.

## Priority Editor

**ModSettings is optional.** Smart Fire Starting works with its default priorities and exclusions without it. Install [ModSettings 2.2.6](https://github.com/DigitalzombieTLD/ModSettings/releases/tag/v2.2.6) only if you want to customize your settings in the Priority Editor.

![Smart Fire Starting Priority Editor showing research book status in Survival](docs/images/priority-editor.jpg)

### Open the editor

| From the main menu | During Survival |
| --- | --- |
| 1. Select **Options**. | 1. Press **Esc** to pause, then select **Options**. |
| 2. Open **Mod Settings** and select **Smart Fire Starting**. | 2. Open **Mod Settings** and select **Smart Fire Starting**. |
| 3. Click **Open Editor**. | 3. Click **Open Editor**. |

![Smart Fire Starting selected in Mod Settings with the Open Editor button visible](docs/images/open-editor.jpg)

### Set priorities and exclusions

- Click the **up arrow** to move an item one position higher, or the **down arrow** to move it one position lower. Each list is read from top to bottom. The first usable item that is included is selected when the fire panel opens.
- Check **Exclude** to skip an item during automatic selection. You can still choose it manually in the fire panel if the game allows it. For example, leave Birch Bark excluded to save it for tea, or choose it manually when you need tinder.
- **Excluded by default** are Birch Bark, Torch fuel, unread or partially read research books, Accelerant, Gunpowder, and Lamp Oil. When all accelerants are excluded, the panel selects **None**. Clear Exclude beside Lamp Oil if you want the mod to consider it automatically.
- The green **Fully Read** label identifies research books whose reading is complete. The orange **Unread / Partially Read** label covers books with reading left. Clear Exclude on that row if you want those books eligible for automatic fuel selection. You can also check Exclude on the Fully Read row to skip finished research books during automatic selection. Both groups remain available for manual selection. Ordinary books have their own row.
- A **Torch** in the Fuel list is considered only when the game lists it as usable fuel. **Burning Torch** remains a separate Fire Starter entry.

### Save or discard your changes

**Changes take effect in the same Survival session.** Click **Confirm**, return to your game, and open the fire-starting panel to use your new settings. No restart or trip to the main menu is needed.

| Button | What it does |
| --- | --- |
| **Reset to Defaults** | Previews the original order and exclusions. Press Confirm to save that preview. |
| **Confirm** | Saves the displayed settings. They apply the next time you open a fire panel and persist across restarts. |
| **Cancel** | Discards the draft and keeps your last confirmed settings. |

## Why These Priorities?

- **Burning Torch and Flares.** Use a torch, red flare, or blue marine flare that's already burning and save a fresh starter.
- **Magnifying Lens.** When there's enough direct sunlight, the lens starts a fire without using up a finite starter.
- **Firestriker before Matches.** Use an available firestriker before spending wooden or cardboard matches.
- **Birch Bark.** Keep birch bark available for brewing Birch Bark Tea. Enable it in the editor if you want it considered as tinder.
- **Fully read research books.** Finished books are easy to forget in your pack. Once their research is complete, they can serve as fuel.
- **Unread and partially read research books.** Exclude them by default to preserve the skill gains they still offer.
- **Fuel priorities.** After books, favor easy-to-find fuel such as sticks and reclaimed wood, keeping more valuable firewood for later.
- **No accelerant by default.** Leave the slot empty to avoid consuming accelerants accidentally. Clear Exclude for the ones you want selected automatically.

The goal is to cut unnecessary clicks, save supplies, and keep every choice in the player's hands.

## Requirements and compatibility

| Requirement | Tested configuration |
| --- | --- |
| The Long Dark | 2.61 on Steam for Windows |
| Mod loader | [MelonLoader 0.7.2](https://github.com/LavaGang/MelonLoader/releases/tag/v0.7.2) |
| DLC and additional mods | None required |
| Optional settings editor | [ModSettings 2.2.6](https://github.com/DigitalzombieTLD/ModSettings/releases/tag/v2.2.6) |

## Installation

1. Install [MelonLoader 0.7.2](https://github.com/LavaGang/MelonLoader/releases/tag/v0.7.2) for The Long Dark. Launch the game once to create the `Mods` folder, then close it.
2. Download `SmartFireStarting.dll` from the [latest release](https://github.com/gizlikodlar/SmartFireStarting/releases/latest).
3. Copy the DLL to the game's `Mods` folder and launch the game.

To uninstall, close the game and remove `SmartFireStarting.dll` from `Mods`.

## Optional Test Kit

This separate tool adds fire-starting supplies for testing selection priorities. Normal gameplay only requires the main Smart Fire Starting DLL.

1. Install [DeveloperConsole 1.8.8](https://github.com/DigitalzombieTLD/TLD-Developer-Console/releases/tag/v1.8.8) for F1 console access and its dependency [ModSettings 2.2.6](https://github.com/DigitalzombieTLD/ModSettings/releases/tag/v2.2.6).
2. Download `SmartFireTestKit.dll` from the [Optional Test Kit pre-release](https://github.com/gizlikodlar/SmartFireStarting/releases/tag/testkit-v1.0.0) and place it in the game's `Mods` folder.
3. Load a save, open the console with F1, and enter `smartfire_testkit`. The command adds starters, tinder, fuel, accelerants, and fully read, partially read, and unread research books. Equip and light one of the supplied torches to test burning-torch priority.

To uninstall the kit, close the game and remove `SmartFireTestKit.dll` from `Mods`.

## Building from source

Run `Build.ps1 -Compiler <path-to-Roslyn-csc.dll>` with a compatible .NET 6 runtime and the game's MelonLoader interop assemblies. The output is written to `dist`.

## Feedback and license

Report bugs or suggest improvements in [GitHub Issues](https://github.com/gizlikodlar/SmartFireStarting/issues). Include your game version, MelonLoader version, and relevant log output when reporting a bug.

The mod is free for personal use under the terms of the [LICENSE](LICENSE). See the [CHANGELOG](CHANGELOG.md) for release history.
