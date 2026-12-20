<p align="center">
  <img src="https://raw.githubusercontent.com/IsaiahAnson/ShamanUnofficialPatch/main/icon.png" alt="Shaman Unofficial Patch Icon" width="128" height="128" />
</p>

<h1 align="center">Shaman Unofficial Patch</h1>

<p align="center">
  <strong>Unofficial BepInEx preloader patch that lets the deprecated Shaman mod load on Risk of Rain 2 1.5.x.</strong>
</p>

<p align="center">
  <img alt="Game" src="https://img.shields.io/badge/Game-Risk%20of%20Rain%202%201.5.x-0f766e?style=flat-square" />
  <img alt="Framework" src="https://img.shields.io/badge/Framework-BepInEx%205%20Preloader-1e3a5f?style=flat-square" />
  <img alt="Patches" src="https://img.shields.io/badge/Patches-In--Memory%20Only-10b981?style=flat-square" />
  <a href="https://thunderstore.io/c/riskofrain2/p/Mentalize/Shaman_Unofficial_Patch/"><img alt="Thunderstore" src="https://img.shields.io/thunderstore/v/Mentalize/Shaman_Unofficial_Patch?style=flat-square&label=Thunderstore&color=0f766e" /></a>
  <a href="https://github.com/IsaiahAnson/ShamanUnofficialPatch/blob/main/LICENSE"><img alt="License" src="https://img.shields.io/badge/License-PolyForm%20Strict%201.0.0-d97706?style=flat-square" /></a>
  <br />
  <img alt=".NET" src="https://img.shields.io/badge/.NET-%235C2D91.svg?style=flat-square&logo=.net&logoColor=white" />
  <img alt="Unity" src="https://img.shields.io/badge/unity-%23000000.svg?style=flat-square&logo=unity&logoColor=white" />
  <img alt="Steam" src="https://img.shields.io/badge/steam-%23000000.svg?style=flat-square&logo=steam&logoColor=white" />
  <a href="https://github.com/IsaiahAnson/ShamanUnofficialPatch"><img alt="GitHub" src="https://img.shields.io/badge/github-%23121011.svg?style=flat-square&logo=github&logoColor=white" /></a>
</p>

---

**Shaman Unofficial Patch** lets the deprecated [Shaman](https://thunderstore.io/c/riskofrain2/p/StormRiders/Shaman/) mod (1.2.0) load again on Risk of Rain 2 1.5.x (Hallowed Concepts and later).

> **Unofficial.** Not made by, affiliated with, or endorsed by Mantibro or the StormRiders team. All credit for Shaman goes to them.
>
> **Takedown promise:** If the owners of Shaman don't want this patch up anymore, I'll take it down.
>
> **None of Shaman is in here.** No code, art, or files from it. You still need the original [Shaman](https://thunderstore.io/c/riskofrain2/p/StormRiders/Shaman/) mod, and your mod manager installs it for you.

## Overview

- **Four Fixes, All in Memory:** No balance or skill changes, and no item displays beyond the ones Shaman already had.
- **No Shaman Assets:** Doesn't include, copy, or redistribute any of Shaman's code, art, or files.
- **Zero Side Effects:** Doesn't change any file on disk, doesn't touch any mod other than Shaman, makes no network requests, and collects no data.
- **Clean Removal:** Uninstall it and nothing is left behind.

---

## What It Changes

Four things, all in memory:

| # | On game 1.5.x | What this patch does |
| --- | --- | --- |
| 1 | The game added its own `AcolyteBody`. Shaman's summon body has the same name, so loading stalls at 99%. | Registers Shaman's summon body as `ShamanAcolyteBody` instead. |
| 2 | `CharacterModel.invisibilityCount` became a property. Shaman's model setup still writes the old field. | Rebuilds that one Shaman method in memory, from your installed copy, so it sets the value through the new property. |
| 3 | Some of the game's item displays now point to their model by address only. Shaman doesn't find those, and its startup stops at the Royal Capacitor arm. | Adds the missing displays to Shaman's list. If the arm still can't be found, skips only that one display, with a warning. |
| 4 | Shaman's second skin shows up with its arms and robe pulled apart. I don't know whether a game update caused it. | Matches the bones to that skin's model, which fixed it in testing. Switching back to the first skin restores the original bones. |

That's all: no balance or skill changes, and no item displays beyond the ones Shaman already had.

---

## Install

- **Mod Manager (Recommended):** Install [Shaman Unofficial Patch](https://thunderstore.io/c/riskofrain2/p/Mentalize/Shaman_Unofficial_Patch/) with a mod manager, which also installs [Shaman](https://thunderstore.io/c/riskofrain2/p/StormRiders/Shaman/) (`1.2.0`) and BepInExPack (`5.4.2122`).
- **Multiplayer:** Every player needs both this patch and Shaman, because body names have to match on every PC.
- **Uninstall:** Remove it in your mod manager. Nothing is left behind.

### Good to Know

- **Tested Status:** Tested in single player on game `1.5.1`. This version hasn't been tested in multiplayer yet.
- **Body Name Change:** A config or mod that names Shaman's summon `AcolyteBody` now gets the game's own Acolyte. Use `ShamanAcolyteBody` instead.

---

## Troubleshooting

Report problems on [this patch's GitHub issues page](https://github.com/IsaiahAnson/ShamanUnofficialPatch/issues), **not to Shaman's author**. Say your game version and attach `BepInEx\LogOutput.log`.

In the log, look for `[Shaman Unofficial Patch]`. When it works, you'll see `Body rename ready`, `Model setup changed`, `Item displays ready`, and `Second skin ready`. A line with `"not changed"` or `"not applied"` means your Shaman or game isn't the version this patch expects, and it left that part alone.

<details>
<summary><strong>Log check reference</strong></summary>

| Log message | Meaning |
| --- | --- |
| `Body rename ready` | Shaman's `AcolyteBody` will be registered as `ShamanAcolyteBody`. |
| `Model setup changed` | Shaman's model setup now uses the `invisibilityCount` property. |
| `Item displays ready` | Address-only item displays will be added to Shaman's list. |
| `Second skin ready` | Shaman's second skin will use the bones its mesh was made for. |
| `not changed` / `not applied` | Your Shaman or game isn't the version this patch expects, so that part was left alone. |

</details>

It's free and comes as is, without warranty. I can't promise fixes or support for other game or Shaman versions.

---

## Permission and Takedown

Shaman has no license, so all rights to it stay with Mantibro and the StormRiders team. On 2026-11-30 I asked Mantibro in [ShamanMod #22](https://github.com/Mantibro/ShamanMod/issues/22) whether a fix package like this one is OK; there's no reply as of 2026-12-04.

- **Takedown Request:** If Mantibro or the StormRiders team ask me to take this down, I'll deprecate it and ask Thunderstore to remove it.
- **Official Update:** If Shaman gets an official update, I'll deprecate this.

---

## Documentation

- **[Changelog](https://github.com/IsaiahAnson/ShamanUnofficialPatch/blob/main/CHANGELOG.md):** Release history and what changed in each version.
- **[Test Log](https://github.com/IsaiahAnson/ShamanUnofficialPatch/blob/main/TESTING.md):** In-game and offline checks recorded per run.
- **[Contributing](https://github.com/IsaiahAnson/ShamanUnofficialPatch/blob/main/CONTRIBUTING.md):** Rules for bug reports and pull requests.

---

## License

Licensed under the **[PolyForm Strict License 1.0.0](https://polyformproject.org/licenses/strict/1.0.0)** ([`LICENSE`](https://github.com/IsaiahAnson/ShamanUnofficialPatch/blob/main/LICENSE)).

- **Permitted:** You're free to install it and play with it.
- **Not Permitted:** You can't reupload it, share modified versions, or build on its code.

I also allow:

- Streams and videos with it, monetized or not.
- Modpacks that list it as a dependency, without copying its files.
- Other mods that patch it while the game runs.
- Thunderstore and mod managers hosting the unmodified package.
- Mantibro and the StormRiders team using any of it in Shaman.

The license covers only this patch. Shaman isn't included and isn't covered by it. Want to contribute? Read [CONTRIBUTING.md](https://github.com/IsaiahAnson/ShamanUnofficialPatch/blob/main/CONTRIBUTING.md) first.

`Copyright (c) 2026 Isaiah Anson (Mentalize)`

---

## Credits

- **Original Mod:** Mantibro and the StormRiders team, for Shaman.
- **AI Assistance:** This patch's code was written with AI assistance (Claude, by Anthropic).

<img alt="Claude" src="https://img.shields.io/badge/claude-%23D97757.svg?style=flat-square&logo=claude&logoColor=white" />

Not affiliated with, endorsed by, or sponsored by Gearbox, Take-Two, or Hopoo Games. Risk of Rain 2 and Shaman belong to their owners.
