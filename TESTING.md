# Test log

One section per run, newest first. In-game runs are numbered rounds, matching the `round-N` issue labels. Each run lists the build, the game version, the profile, what the log showed and what was seen in game. Issues link back here.

## 2026-12-04, 10:26 AM: player report, 2 players (not one of our runs)

- **Who:** doxenthebird, [hosting and playing Shaman](https://github.com/Mantibro/ShamanMod/issues/22#issuecomment-7416641344), with one friend.
- **Reported:** [a whole run with no bugs](https://github.com/Mantibro/ShamanMod/issues/22#issuecomment-7415853498), apart from the mastery skin ([#7](https://github.com/IsaiahAnson/ShamanUnofficialPatch/issues/7)).
- **Build:** not given. Probably 0.1.1, because 0.1.2 fixes that skin.
- **Not covered:** the joining player as Shaman, and the logs from either PC.
- **Result:** partly covers [#6](https://github.com/IsaiahAnson/ShamanUnofficialPatch/issues/6), which stays open.

## 2026-12-04, about 9:10 AM: in game, 1.5.1, profile "Shaman Unofficial Patch Test" (0.1.2)

- **Build:** 0.1.2, installed at 9:04 AM by `tools/install_on_close.ps1` after the game closed: `RESULT ok`, hashes match.
- **Patch log:** all four changes applied (lines 50-53), then `Second skin: using 47 of the body's 57 bones (its mesh has 47)` (line 463). No errors from Shaman or this patch.
- **In game:** the second skin looks right in character select and in a run (checked by eye; before and after pictures are in [#7](https://github.com/IsaiahAnson/ShamanUnofficialPatch/issues/7)).
- **Not checked on its own:** switching back and forth between the two skins.
- **Result:** pass for [#7](https://github.com/IsaiahAnson/ShamanUnofficialPatch/issues/7).

## 2026-12-04: offline checks for 0.1.2 (no game)

- **[#7](https://github.com/IsaiahAnson/ShamanUnofficialPatch/issues/7):** `tools/check_skin.py` reads the installed Shaman's models: leaving out the ten bones the patch names gives exactly the 47 the second skin needs, in its order, on both the in-game and the lobby model.
- **Logic:** `dotnet run --project tools/skin_test`: 16 pass, 0 fail. It failed 6 of 16 before the fix was written.
- **Targets:** `tools/check_shaman.ps1 -ProfileName "Shaman Unofficial Patch Test"`, against game 1.5.1 and Shaman 1.2.0: 21 pass, 0 fail.
- **Not proven:** how the skin looks in game. The next run answers that.

## 2026-12-04 8:46 AM: in game, 1.5.1, profile "Shaman Unofficial Patch Test" (published 0.1.1)

- **Build:** 0.1.1 from Thunderstore, installed by the mod manager. The profile has only Shaman, this patch and their dependencies, so this is the clean-profile test. No CompatShield.
- **Patch log:** all three changes applied, and `AcolyteBody` was registered as `ShamanAcolyteBody`. No errors from Shaman or this patch in the log as of 8:49 AM.
- **In game:** Shaman is in character select and playable. The second (mastery) skin comes apart in the lobby and in a run ([#7](https://github.com/IsaiahAnson/ShamanUnofficialPatch/issues/7)); no problem was reported with the default skin.
- **Result:** pass for 0.1.1's changes on a clean profile. One new bug found.

## 2026-12-04: releasing 0.1.1 without Round 3 (multiplayer judged, not tested)

- **Not done:** the 2-player run ([#6](https://github.com/IsaiahAnson/ShamanUnofficialPatch/issues/6)). No multiplayer session has run this patch.
- **What we have:** logs from 2026-10-19 on game 1.5.0, with changes 1 and 2 running inside CompatShield. Lobbies of 2 and 3 players loaded with Shaman installed, and in two 3-player sessions Shaman's Acolyte bodies were spawned in the world.
- **What that doesn't show:** that someone was playing Shaman in those sessions, or anything about change 3 (item displays), which came later.
- **Judgment:** multiplayer should work, because every PC makes the same changes while loading. The README says it's untested, and #6 stays open.

## Round 2, 2026-12-01 6:14 PM: in game, 1.5.1, profile "ItemConcepts Test"

- **Build:** 0.1.1, installed at 6:11 PM by `tools/install_on_close.ps1` after the game closed: `RESULT ok`, hashes match.
- **Patch log:** loaded (`Loaded 1 patcher method from [ShamanUnofficialPatch 0.1.1.0]`) and all three changes applied (lines 50-52). `Item displays from MageBody: 278 of the game's rules have only an address; added 256 display(s)` and `LunarExploderBody: 28 ... added 2` (lines 246-247), so the address-only rules were the cause of #1. `Registered Shaman's 'AcolyteBody' as 'ShamanAcolyteBody'` (line 252).
- **Shaman log:** no `KeyNotFoundException`; `Awake` ran to the end. The content list has `ShamanBody`, `ShamanAcolyteBody` and their masters (lines 375-378). Only warnings from Shaman: skins without `SkinDefParameters` and a display prefab without `ModelSkinController` (old-mod warnings, not errors).
- **Other errors:** DebugToolkit's 1.5.1 `TypeLoadException` (`orig_RunCmd`, a known upstream break, not this patch).
- **In game:** Shaman is in character select (checked by eye on this run; screenshot taken 6:19 PM shows Shaman selected with its Overview text). The screenshot isn't kept in this repo because it shows Shaman's art. Then a run as Shaman: Siphoned Forest (`snowyforest`) and `nest` cleared, `ironalluvium` reached, then a deliberate death to end the run. The Acolytes summoned, looked normal and fought as intended (checked by eye).
- **Run log:** no errors from Shaman, its Acolytes or this patch, and no `SetupCharacterModel` or missing-field errors. The 72 `NullReferenceException`s in the run are all in the game's `EntityStates.DefectiveUnit.DenialProjectile.FireProjectile` (its muzzle model part isn't found); no Shaman frames, and the same error is in 11 earlier Default runs.
- **Result:** pass for #1, #2 and #3.

## 2026-12-01 evening: offline checks for 0.1.1 (no game)

- **Tool:** `tools/check_shaman.ps1 -ProfileName "ItemConcepts Test"`, against game 1.5.1 and Shaman 1.2.0: 17 pass, 0 fail.
- **#1:** Shaman has `ItemDisplays.PopulateDisplaysFromBody(string)` and `AddCustomLightningArm()`, `itemDisplayPrefabs` is a static `Dictionary<string, GameObject>`, and `PopulateDisplays` fills the list before it adds the arm. The game's `ItemDisplayRule` has `followerPrefabAddress`, and the catalog has the whole key `RoR2/Base/Lightning/DisplayLightningArmRight.prefab` (the fallback the patch loads).
- **Patch:** every member it uses exists in this install, and no static field or static constructor uses a game or Unity type, so nothing loads the game's assemblies at preload.
- **Shaman:** no missing game members other than `invisibilityCount` (#3). `AncientScepter` isn't installed in this profile; Shaman checks for it before use.
- **Not proven:** that the address-only rules are why the arm is missing, and that Shaman's startup finishes. The next run's log answers both.

## Round 1, 2026-12-01 5:33 PM: in game, 1.5.1, profile "ItemConcepts Test"

- **Build:** 0.1.0, installed at 5:31 PM by `tools/install_on_close.ps1` right after the game closed: `RESULT ok`, all 4 hashes match (#4).
- **Mods:** BepInExPack 5.4.2122, R2API 5.0.5 and its modules, SeekersPatcher 1.4.4, Shaman 1.2.0, this patch, plus the profile's other mods. No CompatShield, so the patch ran on its own.
- **Patch log:** loaded (`Loaded 1 patcher method from [ShamanUnofficialPatch 0.1.0.0]`), and both changes applied: `Body rename ready ...` and `Model setup changed ...` (LogOutput.log lines 8 and 49-51).
- **Shaman log:** `ShamanPlugin.Awake` threw `KeyNotFoundException: The given key 'displaylightningarmright' was not present in the dictionary` in `ItemDisplays.AddCustomLightningArm` (line 245). Nothing after it in `Awake` ran, so the survivor, the Acolytes and the content pack were never set up (#1).
- **In game:** Shaman is not in character select (checked by eye on this run).
- **Result:** fail. The patch did its part. Shaman stops for a new 1.5.1 reason (#1), so the two fixes can't be confirmed yet (#2, #3).

## 2026-12-01: offline checks (no game)

- **#3:** Cecil shows Shaman's `Prefabs.SetupCharacterModel` has one `stfld RoR2.CharacterModel::invisibilityCount`, and in 1.5.1 `invisibilityCount` is a property with no field.
- **#1:** the 1.5.1 Addressables catalog still lists `Assets/RoR2/Base/Equipment/Lightning/DisplayLightningArmRight.prefab`, so the prefab exists; Shaman just doesn't find it.

## 2026-10-18 to 2026-11-20: in game, 1.5.0, profile "Default" (earlier work, CompatShield)

- The same two fixes ran inside CompatShield (ShamanModelFix), not as this patch.
- Logs show `Shaman: registered its 'AcolyteBody' as 'ShamanAcolyteBody'`, and Shaman's content list had `ShamanBody` and `ShamanAcolyteBody`. Shaman and its Acolytes loaded through 2026-11-20.
- This shows the fixes work on 1.5.0. It isn't a test of this patch.

## Next run

Round 3: a 2-player run with both logs checked ([#6](https://github.com/IsaiahAnson/ShamanUnofficialPatch/issues/6)), with the published 0.1.2 package on both PCs and no CompatShield, so it also counts as the clean-profile test.

Not tested yet: a joining player as Shaman, Ritual of Distorted Fusion, and running alongside CompatShield's ShamanModelFix. After any game or Shaman update, run `tools/check_shaman.ps1` first.
