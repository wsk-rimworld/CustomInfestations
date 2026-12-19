# Custom Infestations

Customize infestation locations, lighting, temperature, mountainousness, and minimum score. Floor restrictions require a restart; other settings apply when the settings window closes.

Supports RimWorld 1.4, 1.6 and 1.7. Requires [Harmony](https://steamcommunity.com/sharedfiles/filedetails/?id=2009463077) and [XML Extensions](https://steamcommunity.com/sharedfiles/filedetails/?id=2574315206).

On VFE Insectoids 2 infested maps, its infestation scoring takes precedence; hive placement restrictions still apply. Mods that change infestation scoring or hive placement may conflict.

## Building for older game versions

The 1.4 and 1.6 DLLs are committed. After a source change, rebuild each one with `dotnet build Source/CustomInfestations.csproj -c Release -p:GameVersionFolder=1.6` (or `1.4`).
