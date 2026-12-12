# Shaman Unofficial Patch

A BepInEx 5 preloader patcher for Risk of Rain 2 by Mentalize, published on Thunderstore. It lets the deprecated
Shaman mod (StormRiders, 1.2.0) load on game 1.5.x with four in-memory changes: body rename, model setup, item
displays and the second skin's bones. `README.md` is the promise to players, `CONTRIBUTING.md` the contribution
rules, `TESTING.md` the test log.

## Parts

- `src/Preloader.cs` (entry), `src/ShamanFix.cs` (rename, model setup), `src/FieldToPropertyReEmit.cs`,
  `src/DisplayFix.cs` (item displays), `src/SkinFix.cs` and `src/SkinBones.cs` (second skin).
- `tools/`: `check_shaman.ps1`, `skin_test/`, `check_skin.py`, `package.py`, `install_on_close.ps1`.

## Commands

- Build: `dotnet build -c Release` (references come from a mod manager profile and the game's `Managed` folder).
- Skin logic tests: `dotnet run --project tools/skin_test`.
- Target checks, read-only: `powershell -NoProfile -ExecutionPolicy Bypass -File tools\check_shaman.ps1
  -ProfileName "<profile>"`. Run after building and after any game or Shaman update.
- Package: `python -I tools/package.py` (upload zip) or `python -I tools/package.py --test` (local test zip).
- `tools\install_on_close.ps1` writes into a mod manager profile. Run it only when Mentalize asks.

## Rules for every change

1. **None of Shaman is in here.** Its types and methods are named as strings. No Shaman code or art, no game
   files, and no screenshots of Shaman's art in the repo.
2. **Nothing is written to disk.** No network requests.
3. **Only Shaman changes.** No balance or skill changes, no item displays beyond the ones Shaman already had, no
   other mod touched.
4. **The summon body is `ShamanAcolyteBody`.** Configs and mods name it, and body names must match on every PC
   in multiplayer, so the rename happens the same way everywhere.
5. **Unknown shapes are left alone.** Each change checks its target and logs "not changed" or "not applied". A
   missing Royal Capacitor arm skips only that display.
6. **No game or Unity types in static fields or static constructors.** They would load the game's assemblies at
   preload (`check_shaman.ps1` checks it).
7. **Step aside for the author's earlier patcher** on the rename and model setup only, as `src/Preloader.cs`
   does. The item display and skin changes always apply.
8. **Versions agree.** `manifest.json` and the csproj `<Version>` match. `package.py` stops without a dated
   `CHANGELOG.md` entry for the version, a description over 250 characters or a DLL older than the source. The
   SHA-256 goes in the signed tag and the GitHub release, not in the zip.
9. **License text agrees.** `LICENSE`, the csproj copyright and the README's License section match.
10. **No personal values** (names, Steam ids, local paths) in code, logs, tests, docs or commit text.

## Working rules

- Never commit to the default branch. A merge waits for Mentalize's yes. Contributions follow `CONTRIBUTING.md`.
- A change to `SkinBones.cs` comes with a case in `tools/skin_test`; a new target with a `check_shaman.ps1` check.
- Each test or game run gets a section in `TESTING.md`, newest first.
- README log lines and "Tested" claims must match the code and `TESTING.md`.

## Reviewing a pull request

- Check the rules above first, then look for bugs. Name the rule, the file and the line.
- Flag a behaviour change without a check in `tools/skin_test` or `check_shaman.ps1`, or a check loosened to pass.
- Skip style, naming and problems that were there before the pull request.
