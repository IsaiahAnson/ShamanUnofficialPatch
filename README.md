# Shaman Unofficial Patch

> **Unofficial.** Not made by, or affiliated with, Mantibro or the StormRiders team. All credit for Shaman goes to them.

Lets the deprecated [Shaman](https://thunderstore.io/c/riskofrain2/p/StormRiders/Shaman/) mod (1.2.0) load again on Risk of Rain 2 1.5.x (Hallowed Concepts and later).

**Status (2026-12-01):** not confirmed on game 1.5.1 yet. In 0.1.0, changes 1 and 2 applied, but Shaman's own startup stopped earlier at an item display the game changed, so Shaman wasn't selectable ([#1](https://github.com/IsaiahAnson/ShamanUnofficialPatch/issues/1)). 0.1.1 adds change 3 for that; it passes offline checks and hasn't been run in game yet. Test results are in [TESTING.md](TESTING.md).

You still need Shaman itself. This package depends on it and contains none of its code or files.

## What it changes

Three things, all in memory while the game loads:

| | On game 1.5.x | What this patch does |
|---|---|---|
| 1 | The game added its own `AcolyteBody`. Shaman's summon body has the same name, so loading stalls at 99%. | Registers Shaman's summon body as `ShamanAcolyteBody` instead. |
| 2 | `CharacterModel.invisibilityCount` became a property. Shaman's model setup still writes the old field. Without SeekersPatcher that write can't resolve (`MissingFieldException`); SeekersPatcher adds a stand-in field, so the write goes there, and whether the game ever reads it isn't checked. | Rebuilds that one Shaman method in memory, from your installed copy, so it sets the value through the new property. |
| 3 | Some of the game's item display rules now point to their model by address only. Shaman copies its item displays from the game's rules and reads only the direct model, so those are missing, and its custom Royal Capacitor arm display stops its startup (`KeyNotFoundException`). | Adds the address-only displays to Shaman's list after Shaman fills it. If the arm is still missing, loads it by its address; if even that fails, skips only that one display, with a warning. |

That's all: no balance or skill changes, and no item displays beyond the ones Shaman already had.

## What it doesn't do

- It doesn't include, copy or redistribute any of Shaman's code, art or files.
- It doesn't change any file on disk.
- It doesn't touch other mods.

## Install

- Install it with a mod manager, which also installs Shaman and BepInExPack. It's a preloader patcher, so it lands under `BepInEx\patchers`.
- **Every player needs it** (and Shaman), because body names have to match on every PC.
- To remove it, uninstall it. Nothing is left behind.

## Known side effect

- Shaman's summon body is registered as `ShamanAcolyteBody`. A config or mod that names it `AcolyteBody` now gets the game's own Acolyte.

## Log

Look for `[Shaman Unofficial Patch]` in `BepInEx\LogOutput.log`. When it works, you'll see:

- `Body rename ready ...` and `Registered Shaman's 'AcolyteBody' as 'ShamanAcolyteBody' ...`
- `Model setup changed: Shaman now sets invisibilityCount through the game's property ...`
- `Item displays ready ...`, then `Item displays from MageBody: N of the game's rules have only an address; added M display(s) to Shaman's list` (and the same for `LunarExploderBody`)

A `Royal Capacitor arm ... skipped` warning means Shaman loads but has no custom arm display.

A line with "not changed" or "not applied" means your Shaman or game isn't the version this patch expects, and the patch left that part alone.

## Problems

Report them to me through this package's website link, **not to Shaman's author**. Shaman's own code isn't at fault for problems this patch causes.

## Permission and takedown

Shaman has no license, so I asked Mantibro before publishing ([#21](https://github.com/Mantibro/ShamanMod/issues/21), [#22](https://github.com/Mantibro/ShamanMod/issues/22)). If Mantibro or the StormRiders team asks me to take this down, I will. If Shaman gets an official update, I'll deprecate this.

## Credits

- Mantibro and the StormRiders team, for Shaman.
- This patch's code was written with AI assistance (Claude, by Anthropic).

## License

