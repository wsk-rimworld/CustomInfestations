using System;
using Verse;
using XmlExtensions;
using XmlExtensions.Action;

namespace CustomInfestations;

public static class Extensions {
    public static T? ParseAs<T>(this string str) where T : struct =>
        GenericHelper<T>.TryParse(str, out var value) ? value : default(T?);

    static class GenericHelper<T> {
        public delegate bool TryParseFunc(string str, out T result);

        static TryParseFunc _tryParse;

        public static TryParseFunc TryParse {
            get {
                return _tryParse ??= Delegate.CreateDelegate(
                    typeof(TryParseFunc),
                    typeof(T),
                    "TryParse"
                ) as TryParseFunc;
            }
        }
    }
}

[StaticConstructorOnStartup]
static class Settings {
    const string ModIdentifier = "whitespacekilla.infestations";

    static Settings() { Initialize(); }

    public static bool ForbidOnBuildings { get; private set; }
    public static int MaximumDistanceToColonyBuilding { get; private set; }
    public static int SmallestClosedArea { get; private set; }
    public static float MaximumLightAttenuation { get; private set; }
    public static float BrightestLightClamp { get; private set; }
    public static float PossibleTemperatureRangeMin { get; private set; }
    public static float PossibleTemperatureRangeMax { get; private set; }
    public static float SafeTemperatureRangeMin { get; private set; }
    public static float SafeTemperatureRangeMax { get; private set; }
    public static float MinimumScore { get; private set; }
    public static float MinimumMountainousness { get; private set; }

    static T Read<T>(string settingName, T fallback) where T : struct =>
        SettingsManager.GetSetting(ModIdentifier, settingName).ParseAs<T>() ?? fallback;

    // Fallbacks match the defaults in SettingsMenuDef.xml.
    public static void Initialize() {
        ForbidOnBuildings = Read("ForbidOnBuildings", false);
        MaximumDistanceToColonyBuilding = Read("MinimumDistanceToColonyBuilding", 30); // key predates the rename
        SmallestClosedArea = Math.Min(Read("SmallestClosedArea", 2), byte.MaxValue); // the game's grid stops at 255
        MaximumLightAttenuation = Read("MaximumLightAttenuation", 0.82f);
        BrightestLightClamp = Read("BrightestLightClamp", 1f);
        PossibleTemperatureRangeMin = Read("PossibleTemperatureRangeMin", -17f);
        PossibleTemperatureRangeMax = Read("PossibleTemperatureRangeMax", 1000f);
        SafeTemperatureRangeMin = Read("SafeTemperatureRangeMin", -7f);
        SafeTemperatureRangeMax = Read("SafeTemperatureRangeMax", 1000f);
        MinimumScore = Read("MinimumScore", 5.3606532918f);
        MinimumMountainousness = Read("MinimumMountainousness", 0.17f);
    }
}

public class ResetSettings : ActionContainer {
    protected override bool ApplyAction() {
        Settings.Initialize();
        return base.ApplyAction();
    }
}
