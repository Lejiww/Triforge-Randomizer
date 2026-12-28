// From Archipelago (worlds/alttp/Regions.py), MIT License, Copyright (c) 2017 LLCoolDave, 2025 Berserker66, 2022 CaitSith2, 2021 LegendaryLinux.
namespace Randomizer.Archipelago;

internal static partial class PlaceGroups
{
    // what is done, not found
    private static readonly string[] s_done =
        ["Agahnim 1", "Agahnim 2", "Capacity Upgrade Shop", "Dark Blacksmith Ruins", "Floodgate", "Flute Activation Spot", "Frog", "Ganon", "Missing Smith"];

    /// <summary>Every place with a number in Archipelago: the shops' and the take-any caves' included, the prizes and the events not.</summary>
    public static readonly HashSet<string> Everywhere = Places.All.Keys.Where(p => !p.EndsWith(" - Prize") && !s_done.Contains(p)).Concat(Places.Keys.Keys).Concat(Shops.Numbers.Keys).ToHashSet();
}
