using Triforge.Api;

namespace Randomizer;

/// <summary>
/// The save a new game of a seed starts with, as its ROM holds it: the doors open from the start, what Link has on him,
/// his hearts, how far the story is.
/// </summary>
internal static class FirstSave
{
    // Places in the save.
    private const int Rooms = 0, Link = 0x340, LinkEnd = 0x38c, Sword = 0x359, Shield = 0x35a, Armor = 0x35b, Gloves = 0x354, Upgrades = 0x370,
        Keys = 0x37c, KeysEnd = 0x38a, UniversalKeys = 0x38b, Shared = 0x38c, Bows = 0x38e, Story = 0x3c5, StoryFlags = 0x3c6, StartsAt = 0x3c8, RoomsEnd = 0x300;

    private static readonly Dictionary<int, Equipment> s_worn = new()
    {
        [Sword] = Equipment.Sword, [Shield] = Equipment.Shield, [Armor] = Equipment.Armor, [Gloves] = Equipment.Gloves,
    };

    /// <summary>The game file's memory as the seed's save, over the game's own new one.</summary>
    public static void Put(GameRules rules, Slots slots, OwnItems own)
    {
        const int save = 0xf000;   // (in the game's memory)
        var ram = Game.Memory.g_ram;
        foreach (var (at, value) in rules.FirstSave)
            if (at is >= Rooms and < RoomsEnd)
                ram[save + at] |= (byte)value;
            else if (s_worn.TryGetValue(at, out var worn))
                Game.Items[worn].Level = value == 0xff ? 0 : value;   // (0xff: a seed without a sword)
            else if (at is Upgrades or Upgrades + 1 || at is >= Keys and < KeysEnd && rules.UniversalKeys)
                continue;   // (what he can carry is among the rules)
            else if (at == UniversalKeys)
                Game.World.Dungeons.UniversalKeyCount = value;
            else if (at is >= Link and < LinkEnd or Story or StoryFlags or StartsAt)
                ram[save + at] = (byte)value;
        slots.StartWith(rules.FirstSave.GetValueOrDefault(Shared), rules.FirstSave.GetValueOrDefault(Bows));
        own.StartWith(rules.FirstSave.GetValueOrDefault(Shield));
    }
}
