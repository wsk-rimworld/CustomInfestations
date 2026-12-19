using System;
using HarmonyLib;
using RimWorld;
using Verse;

namespace CustomInfestations;

// Compiled for 1.4 only: gives two members that 1.5 moved or renamed their later names.
static class CellFinderUtility {
    static readonly AccessTools.FieldRef<ByteGrid> Grid = AccessTools.StaticFieldRefAccess<ByteGrid>(
        AccessTools.Field(typeof(InfestationCellFinder), "distToColonyBuilding")
    );

    public static readonly Action<Map> CalculateDistanceToColonyBuildingGrid =
        AccessTools.MethodDelegate<Action<Map>>(
            AccessTools.Method(typeof(InfestationCellFinder), "CalculateDistanceToColonyBuildingGrid")
        );

    public static ByteGrid DistToColonyBuilding => Grid();
}

static class GlowGridExtensions {
    public static float GroundGlowAt(this GlowGrid glowGrid, IntVec3 cell) => glowGrid.GameGlowAt(cell);
}
