# Changelog

## [1.0.0]

- Restore the vanilla mountainousness cutoff and scoring weights while keeping existing score settings on their original scale.

- Loads on RimWorld 1.7 again. The colony-building distance grid moved from `InfestationCellFinder` to `CellFinderUtility`, so the missing reverse-patch target stopped every patch from applying. Patches now apply one class at a time, so one failure no longer sinks the rest.

- Steps aside on VFE Insectoids 2's infested maps: there its own infestation cell scoring (and the vanilla debug overlay) apply instead of Custom Infestations' rules. Hive placement rules (no hives on buildings or `NoInfestation` terrain) still apply everywhere.
- Build for RimWorld 1.7: net10 with Krafs 1.7 refs and Harmony 3; `GlowGrid.GameGlowAt` became `GroundGlowAt`. Content moves to `Common/`; the 1.4 DLL is frozen under `1.4/`.
