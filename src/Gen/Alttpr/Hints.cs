// Ported from the generator of alttpr.com (sporchia/alttp_vt_randomizer), MIT License, Copyright (c) 2016 sporchia.
namespace Randomizer.Alttpr;

/// <summary>What the telepathic tiles say: where some items are, or nothing useful.</summary>
internal static class Hints
{
    public static void Apply(World world, List<Item> advancement)
    {
        if (world.Text("spoil.Hints") != "on")
        {
            world.TextsSaid["sign_north_of_links_house"] = "Randomizer v31\n\n>    -veetorp";
            return;
        }
        var dice = world.Dice;
        var tiles = dice.Shuffle(new[]
        {
            "telepathic_tile_eastern_palace", "telepathic_tile_tower_of_hera_floor_4", "telepathic_tile_spectacle_rock",
            "telepathic_tile_swamp_entrance", "telepathic_tile_thieves_town_upstairs", "telepathic_tile_misery_mire",
            "telepathic_tile_palace_of_darkness", "telepathic_tile_desert_bonk_torch_room", "telepathic_tile_castle_tower",
            "telepathic_tile_ice_large_room", "telepathic_tile_turtle_rock", "telepathic_tile_ice_entrace",
            "telepathic_tile_ice_stalfos_knights_room", "telepathic_tile_tower_of_hera_entrance", "telepathic_tile_south_east_darkworld_cave",
        });
        // (null: two places at once, of which the site says nothing)
        var locations = dice.Shuffle(new[]
        {
            "Sahasrahla", "Mimic Cave", "Catfish", "Graveyard Ledge", "Purple Chest", "Tower of Hera - Big Key Chest", "Swamp Palace - Big Chest",
            null, null, null,
        });
        void Say(string hint) { world.TextsSaid[tiles[^1]] = hint; tiles.RemoveAt(tiles.Count - 1); }

        // the keys of Ganon's Tower, then the boots
        if (world.On("region.wildBigKeys") && world.LocationsWith(world.Item(Id.BigKeyA2)).FirstOrDefault() is { } key)
            Say(key.Hint());
        if (world.LocationsWith(world.Item(Id.PegasusBoots)).FirstOrDefault() is { } boots)
            Say(boots.Hint());

        // five of the places far from everything
        var picks = Enumerable.Range(0, locations.Count).ToList();
        for (int i = 0; i < 5; i++)
        {
            picks = dice.Shuffle(picks);
            var place = locations[picks[^1]];
            picks.RemoveAt(picks.Count - 1);
            if (place != null && world.Locations[place].Hint() is { Length: > 0 } hint)
                Say(hint);
        }

        // some of the items that open the way, then of any
        static bool Told(Location l) => l.Spot is not (Spot.Medallion or Spot.Fountain or Spot.Trade) && !l.IsPrize;
        bool bigKeys = world.On("region.wildBigKeys");
        bool OfDungeon(Item item) => item.Is(Kind.Key) || item.Is(Kind.Map) || item.Is(Kind.Compass) || !bigKeys && item.Is(Kind.BigKey);
        var useful = advancement.FindAll(i => !OfDungeon(i) && !i.Is(Kind.Shield) && !i.Is(Kind.Bottle) && !i.Is(Kind.Sword)
            && i.Id is not (Id.TenBombs or Id.HalfMagic or Id.BugCatchingNet or Id.Powder or Id.Mushroom));
        var chosen = dice.Shuffle(useful).Take(Math.Min(4, tiles.Count))
            .Select(item => world.LocationsWith(item).FindAll(Told) is { Count: > 0 } places ? dice.One(places) : null).ToList();
        chosen.RemoveAll(l => l == null);
        var any = world.Locations.List.FindAll(l => l.HasItem() && Told(l) && !OfDungeon(l.Item));
        int others = tiles.Count - chosen.Count;
        var told = dice.Some(any, dice.Between((int)Math.Floor(others / 2.0) - 1, others - 1));
        foreach (var place in chosen)
            if (!told.Contains(place))
                told.Add(place);
        foreach (var tile in tiles)
        {
            string said = null;
            if (told.Count > 0)
            {
                said = told[^1].Hint();
                told.RemoveAt(told.Count - 1);
            }
            world.TextsSaid[tile] = said ?? dice.First(Lines.Jokes);
        }
    }
}
