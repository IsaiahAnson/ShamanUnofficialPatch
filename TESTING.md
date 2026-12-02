# Test log

One section per run, newest first. In-game runs are numbered rounds, matching the `round-N` issue labels. Each run lists the build, the game version, the profile, what the log showed and what was seen in game. Issues link back here.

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

Round 3: the first 2-player run ([#6](https://github.com/IsaiahAnson/ShamanUnofficialPatch/issues/6)). Both PCs import `dist/Shaman_Unofficial_Patch-0.1.1-test.zip` (rebuilt 2026-12-01 at 6b9ee27, after the license change, zip SHA-256 `c9cf7fc40f1e9da5c02e54b5b94e03e4c2127f1f5190db87d95590bf951d0a5d`) into the same small profile: BepInExPack, Shaman 1.2.0 with its R2API, and the patch, with no CompatShield, so this run also counts as the clean-profile test. The zip now carries icon.png and the all-rights-reserved LICENSE. Its DLL differs from Round 2's only in the author and copyright properties ("All rights reserved"); the code is the same and `tools/check_shaman.ps1` passes 17 of 17. Both players need this exact zip: check its SHA-256 before importing.

Not tested yet: Ritual of Distorted Fusion, and running alongside CompatShield's ShamanModelFix. After any game or Shaman update, run `tools/check_shaman.ps1` first.
