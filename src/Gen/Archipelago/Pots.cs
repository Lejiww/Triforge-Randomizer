// From Archipelago (worlds/alttp), MIT License, Copyright (c) 2017 LLCoolDave, 2025 Berserker66, 2022 CaitSith2, 2021 LegendaryLinux.
namespace Randomizer.Archipelago;

/// <summary>What is under the pots of a room: its pots, and what is shared out among them.</summary>
internal sealed record PotRoom(int Room, (int X, int Y, int Kept)[] Pots, int[] Holds);

/// <summary>Mixes what is under the pots of each room.</summary>
internal static partial class Pots
{
    private const int Key = 0x08, Arrow = 0x09, BlueRupee = 0x07, Switch = 0x88, Hole = 0x80;

    public static Dictionary<int, List<(int X, int Y, int Holds)>> Draw(World world)
    {
        var drawn = new Dictionary<int, List<(int X, int Y, int Holds)>>();
        foreach (var room in All)
        {
            var holds = room.Holds.Where(h => h != Hole).Select(h => h == Arrow && world.Options.RetroBow ? BlueRupee : h).ToList();
            var filled = room.Pots.Where(p => p.Kept == 3).Select(p => (p.X, p.Y, Hole)).ToList();
            var empty = room.Pots.Where(p => p.Kept != 3).ToList();

            // keys and switches only where they were
            foreach (var (what, kept) in ((int, int)[])[(Key, 1), (Switch, 2)])
                while (holds.Contains(what))
                {
                    var can = Enumerable.Range(0, empty.Count).Where(i => empty[i].Kept == kept).ToList();
                    if (can.Count == 0)
                        break;
                    int at = world.Random.One(can);
                    filled.Add((empty[at].X, empty[at].Y, what));
                    empty.RemoveAt(at);
                    holds.Remove(what);
                }
            while (holds.Count > 0 && empty.Count > 0)
            {
                int pot = world.Random.Below(empty.Count), at = world.Random.Below(holds.Count);
                filled.Add((empty[pot].X, empty[pot].Y, holds[at]));
                empty.RemoveAt(pot);
                holds.RemoveAt(at);
            }
            drawn[room.Room] = filled;
        }
        return drawn;
    }
}
