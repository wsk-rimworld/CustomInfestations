using System;
using HarmonyLib;
using Verse;

namespace CustomInfestations;

[StaticConstructorOnStartup]
static class Main {
    static Main() {
        VfeInsectoids2.Detect();
        // Patch class by class, so one class that fails to apply doesn't stop the rest.
        var harmony = new Harmony("com.github.harmony.rimworld.whitespacekilla.custominfestations");
        foreach (var type in AccessTools.GetTypesFromAssembly(typeof(Main).Assembly)) {
            try { harmony.CreateClassProcessor(type).Patch(); }
            catch (Exception e) { Log.Error($"[Custom Infestations] patch class {type.Name} failed to apply: {e}"); }
        }
    }
}
