// Ported from the generator of alttpr.com (sporchia/alttp_vt_randomizer), MIT License, Copyright (c) 2016 sporchia.
using System.Text.Json.Nodes;

namespace Randomizer.Alttpr;

/// <summary>The seed's spoiler, as the site's files have it.</summary>
internal static class Spoiler
{
    /// <summary>The names of a spoiler carry the world they are of: here, always the first.</summary>
    public static string Name(Item item) => item.Name + ":1";
    public static string Name(Location place) => place.Name + ":1";

    private static JsonNode Value(object value) => value switch { null => null, bool b => b, int i => i, string s => s, _ => value.ToString() };

    /// <param name="meta">What else is known of the seed ("name", "notes", "entry_crystals_ganon"...), before the settings.</param>
    /// <param name="spoiler">What is told already, where entrances are shuffled.</param>
    public static JsonObject Of(World world, IEnumerable<(string, object)> meta, JsonObject spoiler)
    {
        JsonObject In(string part) => spoiler[part] as JsonObject ?? (JsonObject)(spoiler[part] = new JsonObject());

        if (world.Text("entrances") == "none")
        {
            int slot = 0;
            foreach (var item in world.Equipped)
                if (item.Kind is not (Kind.ArrowUpgrade or Kind.BombUpgrade or Kind.Event))
                    In("Equipped")[$"Equipment Slot {++slot}"] = Name(item.Target);
            foreach (var region in world.Regions)
            {
                var part = In(region.Name);
                foreach (var place in region.Locations.List)
                    if (place.Spot is not (Spot.PrizeEvent or Spot.Trade))
                        part[Name(place)] = !place.HasItem() ? "Nothing" : world.On("rom.genericKeys") && place.Item.Is(Kind.Key) ? "Key" : Name(place.Item.Target);
            }
            var shops = new JsonArray();
            foreach (var shop in world.Shops.Where(s => s.Active))
            {
                var said = new JsonObject { ["location"] = shop.Name, ["type"] = shop.Kind == ShopKind.TakeAny ? "Take Any" : "Shop" };
                foreach (var ware in shop.Wares)
                    said["item_" + ware.Slot] = new JsonObject { ["item"] = Name(ware.Item), ["price"] = ware.Price };
                shops.Add(said);
            }
            if (shops.Count > 0)
                spoiler["Shops"] = shops;
            spoiler["playthrough"] = Playthrough.Of(world);
        }

        var told = In("meta");
        foreach (var (name, value) in meta)
            told[name] = Value(value);
        foreach (var (name, setting, absent) in new (string, string, object)[]
        {
            ("item_placement", "itemPlacement", null), ("item_pool", "item.pool", null), ("item_functionality", "item.functionality", null),
            ("dungeon_items", "dungeonItems", null), ("logic", "logic", null), ("accessibility", "accessibility", null),
            ("rom_mode", "rom.logicMode", world.Setting("logic")), ("goal", "goal", null), ("build", null, Build), ("mode", "mode.state", null),
            ("weapons", "mode.weapons", null), ("world_id", null, 1), ("crystals_ganon", "crystals.ganon", null), ("crystals_tower", "crystals.tower", null),
            ("tournament", "tournament", false), ("size", null, 2), ("hints", "spoil.Hints", null), ("spoilers", "spoilers", "off"),
            ("allow_quickswap", "allow_quickswap", true), ("pseudoboots", "pseudoboots", false), ("enemizer.boss_shuffle", "enemizer.bossShuffle", null),
            ("enemizer.enemy_shuffle", "enemizer.enemyShuffle", null), ("enemizer.enemy_damage", "enemizer.enemyDamage", null),
            ("enemizer.enemy_health", "enemizer.enemyHealth", null), ("enemizer.pot_shuffle", "enemizer.potShuffle", null),
        })
            told[name] = Value((setting == null ? null : world.Setting(setting)) ?? absent);

        var bosses = In("Bosses");
        void Fought(string where, string region, string level = "") => bosses[where] = world.GetRegion(region).BossAt(level).Name;
        Fought("Eastern Palace", "Eastern Palace");
        Fought("Desert Palace", "Desert Palace");
        Fought("Tower Of Hera", "Tower of Hera");
        bosses["Hyrule Castle"] = "Agahnim";
        Fought("Palace Of Darkness", "Palace of Darkness");
        Fought("Swamp Palace", "Swamp Palace");
        Fought("Skull Woods", "Skull Woods");
        Fought("Thieves Town", "Thieves Town");
        Fought("Ice Palace", "Ice Palace");
        Fought("Misery Mire", "Misery Mire");
        Fought("Turtle Rock", "Turtle Rock");
        Fought("Ganons Tower Basement", "Ganons Tower", "bottom");
        Fought("Ganons Tower Middle", "Ganons Tower", "middle");
        Fought("Ganons Tower Top", "Ganons Tower", "top");
        bosses["Ganons Tower"] = "Agahnim 2";
        bosses["Ganon"] = "Ganon";
        return spoiler;
    }

    /// <summary>The site's ROM these seeds are patches of.</summary>
    public const string Build = "2023-09-17";
}
