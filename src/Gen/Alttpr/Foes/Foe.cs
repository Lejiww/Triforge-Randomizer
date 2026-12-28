// From Enemizer, MIT License, Copyright (c) 2023 Zarby89.
namespace Randomizer.Alttpr.Foes;

[Flags]
internal enum Traits
{
    /// <summary>A boss.</summary>
    Boss = 1,
    /// <summary>Not seen: it makes others come.</summary>
    Overlord = 2,
    /// <summary>It is left where it is.</summary>
    Stays = 4,
    /// <summary>It can always be beaten.</summary>
    Killable = 8,
    Person = 16, Thing = 32,
    NeverInside = 64, NeverOutside = 128,
    /// <summary>It cannot hold a key.</summary>
    NoKey = 256,
    /// <summary>It is taken.</summary>
    Taken = 512,
    Swims = 1024, Enemy = 2048,
}

/// <summary>A kind of what is in a room or an area: its number, what is known of it, the pictures it is drawn with (a sheet of each quarter, any of these).</summary>
internal sealed class Foe(int id, Traits traits)
{
    public int Id => id;
    public int[] Groups { get; init; } = [];
    public int[] Sheet0 { get; init; } = [];
    public int[] Sheet1 { get; init; } = [];
    public int[] Sheet2 { get; init; } = [];
    public int[] Sheet3 { get; init; } = [];
    public int[] NotIn { get; init; } = [];
    public int[] OnlyIn { get; init; } = [];

    public int[] Sheets(int quarter) => quarter switch { 0 => Sheet0, 1 => Sheet1, 2 => Sheet2, _ => Sheet3 };
    public bool Is(Traits all) => (traits & all) == all;
    public bool Any(Traits any) => (traits & any) != 0;

    /// <summary>One that can be put in the place of another.</summary>
    public bool Usable => Is(Traits.Enemy) && !Any(Traits.Person | Traits.Boss | Traits.Overlord | Traits.Thing | Traits.Taken);

    public bool CanBeIn(int room) => !NotIn.Contains(room) && (OnlyIn.Length == 0 || OnlyIn.Contains(room) && (id != Kinds.Wallmaster || room < 256));

    public bool DrawnWith(Group group)
    {
        if (Groups.Length > 0 && !Groups.Contains((byte)group.Inside))
            return false;
        for (int q = 0; q < 4; q++)
            if (Sheets(q).Length > 0 && !Sheets(q).Contains(group.Sheets[q]))
                return false;
        return true;
    }
}

internal static class Kinds
{
    public const int Empty = 0x03, Wallmaster = 0x90, Thief = 0xc4, FloppingFish = 0xd2, Stal = 0xd3, Key = 0xe4, BigKey = 0xe5, FallingRocks = 0xf4, WallmasterOutside = 0xfb;

    /// <summary>What makes the bosses: their numbers stay the game's.</summary>
    public static readonly int[] OfBosses =
        [0x54, 0x09, 0x53, 0x88, 0x89, 0x8c, 0x92, 0x70, 0xbd, 0xbe, 0xbf, 0xcb, 0xce, 0xa2, 0xa3, 0x8d, 0x7a, 0x7b, 0xcc, 0xcd, 0xa4, 0xd6, 0xd7];
}

/// <summary>Four sheets of pictures shown together. The first 64 groups are outside, the others inside (their own number: from 0x40).</summary>
internal sealed class Group(int id, int[] sheets)
{
    public int Id => id;
    public int Inside => id - 0x40;
    public int[] Sheets => sheets;
    public bool[] Kept { get; } = new bool[4];
    /// <summary>The rooms that have this one, whatever was drawn.</summary>
    public List<int> Rooms { get; } = new();
}
