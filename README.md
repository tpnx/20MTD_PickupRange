# 20MTD_PickupRange

![20MTD_PickupRange](https://raw.githubusercontent.com/tpnx/20MTD_PickupRange/main/docs/banner.jpg)

**[Download on Nexus Mods](https://www.nexusmods.com/20minutestildawn/mods/111)** · [GitHub releases](https://github.com/tpnx/20MTD_PickupRange/releases/latest) · [More mods by tpnx](https://www.nexusmods.com/profile/tpnx)

Larger pickup range for **20 Minutes Till Dawn**, as a [BepInEx](https://github.com/BepInEx/BepInEx) plugin.

Less running after experience. Your character collects pickups from much further away, 10 times the normal range by default.

## Features

| Setting | What it does | Default |
|---|---|---|
| **Factor** | Multiplies the pickup range of your character, from 1 (the original game) to 100. | 10 |

- Pickup range upgrades still count.
- Applies to experience and healing pickups.

You change the factor in `BepInEx\config\pickuprange.cfg`, which is created when the game first starts with the mod. Restart the game afterwards.

## Requirements

- [BepInEx 5](https://github.com/BepInEx/BepInEx/releases) for Windows x64 (tested with 5.4.23.6)

## Installation

### With Vortex

1. Manage the game with the [20 Minutes Till Dawn Vortex Extension](https://www.nexusmods.com/site/mods/2702). It installs BepInEx.
2. Download the mod from [Nexus Mods](https://www.nexusmods.com/20minutestildawn/mods/111) or `20MTD_PickupRange-<version>.zip` from the [latest release](https://github.com/tpnx/20MTD_PickupRange/releases/latest).
3. Install it in Vortex and deploy.

### Manual

1. Extract BepInEx into the game folder, next to `MinutesTillDawn.exe`.
2. Download `20MTD_PickupRange-<version>.zip` from the [latest release](https://github.com/tpnx/20MTD_PickupRange/releases/latest).
3. Extract it into `20MinuteTillDawn\BepInEx\plugins\` (create the `plugins` folder if it does not exist).

Start the game.

To uninstall, remove the mod in Vortex or delete the `20MTD_PickupRange` folder.

## How it works

Pickups fly to you once they touch an invisible circle around your character. The plugin patches `flanne.PlayerController.Start` with Harmony and enlarges the radius of that circle. The game's own upgrades change the size of the object that holds the circle, so they add up with the mod. No game files are changed.

## Known limitations

- With a high factor, many pickups move at the same time. Lower the factor if the game stutters.
- A game update can rename the patched parts. The mod then does nothing and writes an error to `BepInEx\LogOutput.log`.

## AI disclosure

This mod was made by tpnx with the help of AI: [Claude Code](https://claude.com/claude-code) by Anthropic.

- **AI-generated:** the C# code, the analysis of the game's code and this README, written by Claude based on tpnx's design and requests.
- **Done by a human:** the feature design, decisions and testing in the game, all by tpnx.
- **Images:** the banner at the top of this README and the header and title images of the mod page were created with Claude Code: a drawn emblem and text over a blurred game screenshot.
- **Not included:** the mod files contain no AI-generated images, audio, voices or models. The mod only uses the game's own data and visuals.

Commits made with AI help name Claude as co-author.

## License

[MIT](LICENSE): you may use, change and share this mod, also in your own mods, as long as the copyright notice is kept. 20 Minutes Till Dawn and all game data belong to their owners and are not covered by this license.
