# Shaman Unofficial Patch

> **Unofficial.** Not made by, affiliated with or endorsed by Mantibro or the StormRiders team. All credit for Shaman goes to them.
>
> **Takedown promise:** if the owners of Shaman don't want this patch up anymore, I'll take it down.
>
> **None of Shaman is in here.** No code, art or files from it. You still need the original [Shaman](https://thunderstore.io/c/riskofrain2/p/StormRiders/Shaman/) mod, and your mod manager installs it for you.

Lets the deprecated Shaman mod (1.2.0) load again on Risk of Rain 2 1.5.x (Hallowed Concepts and later).

## What it changes

Four things, all in memory:

| | On game 1.5.x | What this patch does |
|---|---|---|
| 1 | The game added its own `AcolyteBody`. Shaman's summon body has the same name, so loading stalls at 99%. | Registers Shaman's summon body as `ShamanAcolyteBody` instead. |
| 2 | `CharacterModel.invisibilityCount` became a property. Shaman's model setup still writes the old field. | Rebuilds that one Shaman method in memory, from your installed copy, so it sets the value through the new property. |
| 3 | Some of the game's item displays now point to their model by address only. Shaman doesn't find those, and its startup stops at the Royal Capacitor arm. | Adds the missing displays to Shaman's list. If the arm still can't be found, skips only that one display, with a warning. |
| 4 | Shaman's second skin shows up with its arms and robe pulled apart. I don't know whether a game update caused it. | Matches the bones to that skin's model, which fixed it in testing. Switching back to the first skin restores the original bones. |

That's all: no balance or skill changes, and no item displays beyond the ones Shaman already had.

## What it doesn't do

- It doesn't include, copy or redistribute any of Shaman's code, art or files.
- It doesn't change any file on disk.
- It doesn't touch any mod other than Shaman.
- It makes no network requests and collects no data.

## Install

- Install it with a mod manager, which also installs Shaman and BepInExPack.
- In multiplayer, every player needs both this patch and Shaman, because body names have to match on every PC.
- To remove it, uninstall it. Nothing is left behind.

## Good to know

- Tested in single player on game 1.5.1. This version hasn't been tested in multiplayer yet.
- A config or mod that names Shaman's summon `AcolyteBody` now gets the game's own Acolyte. Use `ShamanAcolyteBody` instead.

## Problems

Report them on [this patch's GitHub issues page](https://github.com/IsaiahAnson/ShamanUnofficialPatch/issues), **not to Shaman's author**. Say your game version and attach `BepInEx\LogOutput.log`.

In the log, look for `[Shaman Unofficial Patch]`. When it works, you'll see `Body rename ready`, `Model setup changed`, `Item displays ready` and `Second skin ready`. A line with "not changed" or "not applied" means your Shaman or game isn't the version this patch expects, and it left that part alone.

It's free and comes as is, without warranty. I can't promise fixes or support for other game or Shaman versions.

## Permission and takedown

Shaman has no license, so all rights to it stay with Mantibro and the StormRiders team. On 2026-11-30 I asked Mantibro in [ShamanMod #22](https://github.com/Mantibro/ShamanMod/issues/22) whether a fix package like this one is OK; there's no reply as of 2026-12-04.

- If Mantibro or the StormRiders team ask me to take this down, I'll deprecate it and ask Thunderstore to remove it.
- If Shaman gets an official update, I'll deprecate this.

## License

[PolyForm Strict 1.0.0](https://polyformproject.org/licenses/strict/1.0.0). You're free to install it and play with it. You can't reupload it, share modified versions or build on its code.

I also allow:

- Streams and videos with it, monetized or not.
- Modpacks that list it as a dependency, without copying its files.
- Other mods that patch it while the game runs.
- Thunderstore and mod managers hosting the unmodified package.
- Mantibro and the StormRiders team using any of it in Shaman.

The license covers only this patch. Shaman isn't included and isn't covered by it. Want to contribute? Read [CONTRIBUTING.md](https://github.com/IsaiahAnson/ShamanUnofficialPatch/blob/main/CONTRIBUTING.md) first.

## Credits

- Mantibro and the StormRiders team, for Shaman.
- This patch's code was written with AI assistance (Claude, by Anthropic).

Not affiliated with, endorsed by or sponsored by Gearbox, Take-Two or Hopoo Games. Risk of Rain 2 and Shaman belong to their owners.
