namespace Randomizer.Gen;

/// <summary>
/// Pot shuffle (Archipelago's PotShuffle.py, MIT, after the Enemizer): in each room of <see cref="PotData"/>, what its
/// pots hide mixed among them: the holes stay, a key goes to a pot that may hold one, a switch to a pot that may hold
/// one, the rest anywhere (Retro: arrows become a blue rupee). Keys never leave their room: the logic is the same.
/// </summary>
internal static class PotShuffle
{
    public const int Key = 0x08, Arrow = 0x09, BlueRupee = 0x07, Switch = 0x88, Hole = 0x80;

    /// <summary>Room -> its pots in the secrets table's order: (x, y: the position word's bytes, what it hides).</summary>
    public static Dictionary<int, (int X, int Y, int Item)[]> Make(bool retro, Rng rng)
    {
        var rooms = new Dictionary<int, (int X, int Y, int Item)[]>();
        foreach (var (room, pots, items) in PotData.Rooms)
        {
            var roomItems = items.Where(i => i != Hole).Select(i => retro && i == Arrow ? BlueRupee : i).ToList();
            var empty = new List<(int X, int Y, int Reserved)>();
            var filled = new List<(int X, int Y, int Item)>();
            foreach (var pot in pots)
                if (pot.Reserved == 3)
                    filled.Add((pot.X, pot.Y, Hole));
                else
                    empty.Add(pot);
            Reserved(Key, 1);
            Reserved(Switch, 2);
            while (roomItems.Count > 0 && empty.Count > 0)
            {
                int p = rng.Below(empty.Count), i = rng.Below(roomItems.Count);
                filled.Add((empty[p].X, empty[p].Y, roomItems[i]));
                empty.RemoveAt(p);
                roomItems.RemoveAt(i);
            }
            rooms[room] = filled.ToArray();

            // an item that must go to a pot reserved for it (a key, a switch), while one is left
            void Reserved(int item, int reserved)
            {
                while (roomItems.Contains(item))
                {
                    var candidates = empty.Select((pot, i) => (pot, i)).Where(c => c.pot.Reserved == reserved).Select(c => c.i).ToList();
                    if (candidates.Count == 0)
                        break;
                    int p = rng.Pick(candidates);
                    filled.Add((empty[p].X, empty[p].Y, item));
                    empty.RemoveAt(p);
                    roomItems.Remove(item);
                }
            }
        }
        return rooms;
    }
}
