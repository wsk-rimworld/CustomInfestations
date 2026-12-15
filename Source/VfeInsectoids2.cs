using System;
using HarmonyLib;
using Verse;

namespace CustomInfestations;

// VFE Insectoids 2 scores infestation cells itself on its infested maps; Custom Infestations steps aside there.
public static class VfeInsectoids2 {
    const string PackageId = "OskarPotocki.VFE.Insectoid2";

    static Func<Map, bool> _isInfested;

    public static bool IsInfested(Map map) => _isInfested is not null && _isInfested(map);

    public static void Detect() {
        if (!ModsConfig.IsActive(PackageId)) { return; }
        var method = AccessTools.Method("VFEInsectoids.Utils:IsInfested", [typeof(Map)]);
        if (method is null) {
            Log.Warning(
                "[Custom Infestations] VFE Insectoids 2 is active but VFEInsectoids.Utils.IsInfested(Map) is missing; its infested maps will use Custom Infestations' scoring."
            );
            return;
        }
        _isInfested = AccessTools.MethodDelegate<Func<Map, bool>>(method);
    }
}
