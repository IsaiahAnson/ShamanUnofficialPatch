# Test log

One section per run, newest first. Each run lists the build, the game version, the profile, what the log showed and what was seen in game. Issues link back here.

## 2026-12-01 5:33 PM: in game, 1.5.1, profile "ItemConcepts Test"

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

After #1 is fixed: same profile, no CompatShield. Pass if the log shows `Registered Shaman's 'AcolyteBody' as 'ShamanAcolyteBody'`, Shaman is selectable, the Acolytes summon, there are no errors from `SetupCharacterModel`, and one stage is cleared.
