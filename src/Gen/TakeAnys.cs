namespace Randomizer.Gen;

/// <summary>A take-any cave of Retro: the cave whose door leads to it now, how it is made, what it holds.</summary>
internal sealed record TakeAny(string Name, string Cave, int Door, int Target, int Room, string[] Items);

/// <summary>
/// Retro's take-any caves (Archipelago's set_up_take_anys, MIT): five of the small caves (fairies, hints, games)
/// become one: the old man's sword cave (a sword of the pool, free) and four caves of choice (a blue potion or a heart
/// container: one of them). Their doors lead to a copy of a shop's room (the game's entrance 0x58, 0x60 or 0x46).
/// </summary>
internal static class TakeAnys
{
    // take_any_locations, in the order Archipelago sorts them
    private static readonly string[] kCaves =
    {
        "20 Rupee Cave", "50 Rupee Cave", "Archery Game", "Bonk Fairy (Dark)",
        "Bonk Fairy (Light)", "Bush Covered House", "Dark Death Mountain Healer Fairy",
        "Dark Desert Healer Fairy", "Dark Desert Hint", "Dark Lake Hylia Healer Fairy",
        "Dark Lake Hylia Ledge Healer Fairy", "Dark Lake Hylia Ledge Hint", "Dark Lake Hylia Ledge Spike Cave",
        "Dark Sanctuary Hint", "Desert Healer Fairy", "East Dark World Hint", "Fortune Teller (Dark)",
        "Fortune Teller (Light)", "Good Bee Cave", "Hookshot Fairy", "Kakariko Gamble Game",
        "Lake Hylia Fortune Teller", "Lake Hylia Healer Fairy", "Light World Bomb Hut", "Long Fairy Cave",
        "Lost Woods Gamble", "Lumberjack House", "Palace of Darkness Hint", "Snitch Lady (East)",
        "Snitch Lady (West)", "Swamp Healer Fairy",
    };

    // (entrance target, room): the shop rooms the caves of choice are made from
    private static readonly (int Target, int Room)[] kRooms = { (0x58, 0x112), (0x60, 0x10f), (0x46, 0x11f) };

    public static void SetUp(World world, List<string> pool, Rng rng)
    {
        var chosen = rng.Sample(kCaves, 5);
        string Pop()
        {
            var c = chosen[^1];
            chosen.RemoveAt(chosen.Count - 1);
            return c;
        }
        // the cave's door now (the entrance shuffle may have moved it: its place in the door table + 1)
        Region Redirect(string cave, string name, out int door)
        {
            var old = world.Region(cave);
            var region = world.AddRegion(name, RegionKind.Cave);
            region.IsLightWorld = old.IsLightWorld;
            region.IsDarkWorld = old.IsDarkWorld;
            string entrance = old.Entrances[0].Name;
            door = EntranceData.DoorAddresses[entrance].Slot + 1;
            world.Connect(entrance, name);
            return region;
        }

        // the old man's sword cave: a sword of the pool there (20 rupees in its place), else 300 rupees
        string swordCave = Pop();
        var swordRegion = Redirect(swordCave, "Old Man Sword Cave", out int swordDoor);
        var swords = pool.Select((item, i) => (item, i)).Where(p => p.item == "Progressive Sword").Select(p => p.i).ToList();
        if (swords.Count > 0)
        {
            int at = rng.Pick(swords);
            pool.RemoveAt(at);
            pool.Add("Rupees (20)");
            world.AddLocation("Old Man Sword Cave", swordRegion);
            world.TakeAnys.Add(new TakeAny("Old Man Sword Cave", swordCave, swordDoor, 0x58, 0x112, new[] { "Progressive Sword" }));
            world.LockItem("Old Man Sword Cave", "Progressive Sword");
        }
        else
            world.TakeAnys.Add(new TakeAny("Old Man Sword Cave", swordCave, swordDoor, 0x58, 0x112, new[] { "Rupees (300)" }));

        // four caves of choice: a blue potion, or a heart container (the place the seed counts)
        for (int n = 1; n <= 4; n++)
        {
            var (target, room) = rng.Pick(kRooms);
            string cave = Pop();
            string name = $"Take-Any #{n}";
            var region = Redirect(cave, name, out int door);
            world.AddLocation(name, region);
            world.TakeAnys.Add(new TakeAny(name, cave, door, target, room, new[] { "Blue Potion", "Boss Heart Container" }));
            world.LockItem(name, "Boss Heart Container");
        }
    }
}
