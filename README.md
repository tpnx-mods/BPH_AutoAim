# BPH_AutoAim

![BPH_AutoAim](https://raw.githubusercontent.com/tpnx-mods/BPH_AutoAim/main/docs/banner.jpg)

**[Download](https://github.com/tpnx-mods/BPH_AutoAim/releases/latest)** · [GitHub releases](https://github.com/tpnx-mods/BPH_AutoAim/releases/latest) · [More mods by tpnx](https://www.nexusmods.com/profile/tpnx)

Auto aim for **Booster Pack Heroes**, as a [BepInEx](https://github.com/BepInEx/BepInEx) plugin.

The mod moves the game's own cursor for you. It opens what lies on the table first and then works on the monsters that threaten your tower. You can take over at any time.

## Features

| What it does | When |
|---|---|
| Aims at a boss's flying hammer to parry it | for the moment in which it can be parried |
| Aims at boss totems, which make their boss immune | while a boss totem shields its boss |
| Breaks ice cubes | cubes with a frozen hero right after the totems, other cubes along with the booster packs |
| Aims at booster packs, booster boxes, spells and spell books (tomes) | whenever one is on screen |
| With a healing cursor (nature realm): aims at the most hurt hero, before the loot below half health | while a hero is hurt |
| Aims at monsters the heroes cannot see (bandits), which only the cursor can hit | when there is nothing to open |
| Aims at the monster closest to the tower, preferring wounded ones | when there is nothing to open |
| Plays spell cards from your hand and accepts the "use spell" panel after 1.5 seconds | while monsters are there, unless the spell sacrifices heroes |
| Pauses for 3 seconds | as soon as you move a stick or the mouse, or press a button |
| Switches off and on | **F8** |

A nearly dead monster wins against a healthy one that is up to about 2.9 times closer to the tower.

## Requirements

- [BepInEx 6](https://builds.bepinex.dev/projects/bepinex_be) bleeding edge, **Unity IL2CPP win-x64** (tested with build 794; the 6.0.0 pre-releases do not support this game's Unity version)

Tested on Linux with Proton and a controller. Not tested on Windows.

## Installation

### With Vortex

Install the [Booster Pack Heroes Vortex Extension](https://www.nexusmods.com/site/mods/3371), manage the game and let it install BepInEx. Then add `BPH_AutoAim-<version>.zip` with **Install From File**, enable it and deploy. On Linux or Steam Deck, set the launch option from step 2 below.

### Manual

1. Extract BepInEx into the game folder, next to `Booster Pack Heroes.exe`.
2. On Linux or Steam Deck, set the Steam launch option `WINEDLLOVERRIDES="winhttp=n,b" %command%`.
3. Start the game once and wait for the main menu. The first start takes a few minutes and needs an internet connection. Then quit.
4. Download `BPH_AutoAim-<version>.zip` from the [latest release](https://github.com/tpnx-mods/BPH_AutoAim/releases/latest) and extract it into the game folder (the zip already contains the path `BepInEx\plugins\`).

Start the game.

To uninstall, delete `BepInEx\plugins\BPH_AutoAim`. To remove BepInEx as well, delete the `BepInEx` and `dotnet` folders, `winhttp.dll`, `doorstop_config.ini`, `.doorstop_version` and `changelog.txt`, and clear the launch option.

## How it works

The plugin patches the game's input handler with Harmony and sets the pointer position every frame. The cursor then deals its damage as it always does. Your save is not touched and no game files are changed.

## Building from source

Needs the .NET 8 SDK.

```
dotnet build AutoAim.csproj -c Release
```

The game is not needed: `stubs/` holds hand-written signatures of the few game members the plugin uses. To build against the real assemblies that BepInEx generates, pass the `BepInEx` folder: `-p:Ref=<game folder>/BepInEx`.

## Known limitations

- Playing spell cards from the hand is the least tested part.
- On a menu that shows packs, the cursor can jump to them. Press F8 there.
- A game update can rename the used parts. The mod then stops working and writes an error to `BepInEx\LogOutput.log`.

## AI disclosure

This mod was made by tpnx with the help of AI: [Claude Code](https://claude.com/claude-code) by Anthropic.

- **AI-generated:** the C# code, the analysis of the game's code, the workflows and this README, written by Claude based on tpnx's design and requests.
- **Done by a human:** the feature design, decisions and testing in the game, all by tpnx.
- **Images:** the banner at the top of this README was created with Claude Code: a drawn emblem and text over a blurred game screenshot.
- **Not included:** the mod files contain no AI-generated images, audio, voices or models.

Commits made with AI help name Claude as co-author.

## License

[MIT](LICENSE): you may use, change and share this mod, also in your own mods, as long as the copyright notice is kept. Booster Pack Heroes and all game data belong to their owners and are not covered by this license.
