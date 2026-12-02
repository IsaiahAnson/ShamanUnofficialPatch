# Changelog

## 0.1.1 (unreleased)

- Change 3, item displays (#1): adds the game's address-only item displays to Shaman's display list, and loads the Royal Capacitor arm by its address if it's still missing, so Shaman's startup gets past `AddCustomLightningArm` on 1.5.1.
- Added `tools/check_shaman.ps1`, offline checks against the installed game and Shaman (17 pass on 2026-12-01).
- Tested in game on 1.5.1 (2026-12-01 6:14 PM, see TESTING.md): all three changes apply, Shaman's startup finishes and Shaman is in character select (#1 fixed). A single-player run cleared two stages with Acolytes summoning and fighting normally (#2, #3 confirmed). Multiplayer not tested.
- Packaging and paper trail: LICENSE is all rights reserved (installing and playing it is allowed, and so is merging the fixes into Shaman) and ships in the zip, with contribution rules in a separate CONTRIBUTING.md; the DLL's properties carry the author and copyright; `tools/package.py` writes the zip's SHA-256 and won't build an upload zip without a `website_url`. The README now says #22 has no reply yet, and adds the no-promises, privacy and not-affiliated lines.

## 0.1.0 (unreleased)

- First draft. Two in-memory changes for Shaman 1.2.0 on game 1.5.x: the `AcolyteBody` rename and the `invisibilityCount` rebuild.
- Tested in game on 1.5.1 (2026-12-01, see TESTING.md): the patch loads and both changes apply, but Shaman's own startup stops earlier at an item display (#1), so Shaman isn't selectable yet. The two fixes (#2, #3) can't be confirmed until #1 is fixed.
- Added `tools/install_on_close.ps1`, which installs a build into a test profile once the game closes (#4).
