# Changelog

## 0.1.0 (unreleased)

- First draft. Two in-memory changes for Shaman 1.2.0 on game 1.5.x: the `AcolyteBody` rename and the `invisibilityCount` rebuild.
- Tested in game on 1.5.1 (2026-12-01, see TESTING.md): the patch loads and both changes apply, but Shaman's own startup stops earlier at an item display (#1), so Shaman isn't selectable yet. The two fixes (#2, #3) can't be confirmed until #1 is fixed.
- Added `tools/install_on_close.ps1`, which installs a build into a test profile once the game closes (#4).
