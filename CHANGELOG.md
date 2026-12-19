# Changelog

## [1.1.0]

- Supports RimWorld 1.6.
- RimWorld 1.4 and 1.5 are no longer supported.
- Fix the upper temperature limit: between the safe and possible maximums, hotter cells are now less likely instead of more likely.
- New "Minimum mountainousness" setting. The default, 0.17, is the game's own value.
- The setting called "Minimum distance to a colony building" was always a maximum, and now says so. Your saved value is kept.
- Opening the settings menu no longer raises the default minimum score from 5.36 to 5.4.
- "Smallest enclosed area" stops at 255, the largest area the game records. Higher values used to stop all infestations.
- A setting that can't be read now uses its real default instead of 0.
- Cheaper checks when scoring cells.
- Marked as incompatible with Custom Infestations (Continued), which changes the same scoring.

Thanks to Ser Gary Goonin, whose [Custom Infestations (Continued)](https://steamcommunity.com/sharedfiles/filedetails/?id=3791793725) found the temperature bug and the distance wording, and had the mountainousness setting first.

## [1.0.0]

- Restore the vanilla mountainousness cutoff and scoring weights while keeping existing score settings on their original scale.

- Loads on RimWorld 1.7 again. The colony-building distance grid moved from `InfestationCellFinder` to `CellFinderUtility`, so the missing reverse-patch target stopped every patch from applying. Patches now apply one class at a time, so one failure no longer sinks the rest.

- Steps aside on VFE Insectoids 2's infested maps: there its own infestation cell scoring (and the vanilla debug overlay) apply instead of Custom Infestations' rules. Hive placement rules (no hives on buildings or `NoInfestation` terrain) still apply everywhere.
- Build for RimWorld 1.7: net10 with Krafs 1.7 refs and Harmony 3; `GlowGrid.GameGlowAt` became `GroundGlowAt`. Content moves to `Common/`; the 1.4 DLL is frozen under `1.4/`.
