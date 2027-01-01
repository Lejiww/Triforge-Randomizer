// From the entrance randomizer of A Link to the Past, MIT License, Copyright (c) 2017 LLCoolDave.
using System.Text.Json.Nodes;

namespace Randomizer.Alttpr.Doors;

/// <summary>A seed whose entrances are shuffled: all that is written in the ROM, in order, and its spoiler. The same draws make the same seed.</summary>
internal sealed class DoorSeed
{
    private readonly World _world;
    private readonly Links _links;

    public IReadOnlyList<(int At, byte[] Bytes)> Log { get; }
    public JsonObject Spoiler { get; }
    public World World => _world;

    /// <exception cref="Gen.FillException">These draws make no seed: others may.</exception>
    public DoorSeed(Wishes wishes, Draws draws)
    {
        // (the original draws its seed's number here and its ROM's below: neither is used, but the draws must follow)
        draws.Between(0, 999999999);
        if (wishes.Goal == "completionist" && wishes.Accessibility != "locations")
            throw new NotSupportedException("with this goal and shuffled entrances, every location must be reachable (Accessibility)");
        draws.Between(0, 999999999);

        _world = new World(wishes);
        _links = new Links(_world, draws);
        if (wishes.Shuffle == World.Vanilla)
            _links.LinkVanilla();
        else if (wishes.Mode == "inverted")
            _links.LinkInvertedEntrances();
        else
            _links.LinkEntrances();
        _world.MarkWorlds();
        new Pool(_world, draws, _links).Make();
        new Rules(_world).Set();
        var filler = new Filler(_world, draws);
        filler.FillPrizes();
        filler.FillDungeons();
        filler.Distribute();
        Log = new RomPatch(_world, draws).Log.ToList();
        Spoiler = Told();
    }

    private JsonObject Told()
    {
        var told = new JsonObject
        {
            ["Entrances"] = new JsonArray(_links.Log.Select(l => new JsonObject { ["entrance"] = l.Entrance, ["exit"] = l.Exit, ["direction"] = l.Direction }).ToArray()),
            ["Light World"] = new JsonObject(), ["Dark World"] = new JsonObject(), ["Caves"] = new JsonObject(),
        };
        if (_world.Shuffle == World.Vanilla)
            told.Remove("Entrances");
        foreach (var dungeon in _world.Dungeons)
            told[dungeon.Name] = new JsonObject();
        foreach (var place in _world.GetLocations())
        {
            string part = place.ParentRegion.Type switch
            {
                RegionType.LightWorld => "Light World", RegionType.DarkWorld => "Dark World", RegionType.Cave => "Caves", _ => place.ParentRegion.Dungeon?.Name ?? "Other Locations",
            };
            told[part] ??= new JsonObject();
            if (!place.IsPot || place.Item?.Name != "Nothing")
                told[part][place.Name] = place.Item?.Name ?? "Nothing";
        }
        told["Special"] = new JsonObject { ["Misery Mire"] = _world.Medallions.Mire, ["Turtle Rock"] = _world.Medallions.TurtleRock };
        var shops = new JsonArray();
        foreach (var shop in _world.Shops.Where(s => s.Active))
        {
            var wares = new JsonObject { ["location"] = shop.Region.Name, ["type"] = shop.Type == ShopType.TakeAny ? "Take Any" : "Shop" };
            for (int i = 0; i < shop.Wares.Length; i++)
                if (shop.Wares[i] is { } ware)
                    wares["item_" + i] = ware.Price > 0 ? $"{ware.Item} — {ware.Price}" : ware.Item;
            shops.Add(wares);
        }
        if (shops.Count > 0)
            told["Shops"] = shops;
        (told["playthrough"], told["paths"]) = new Playthrough(_world).Told();
        if (_world.Wishes.Bosses != "none")
            told["Bosses"] = ToldBosses();
        told["meta"] = new JsonObject
        {
            ["version"] = "0.6.3-pre", ["logic"] = "noglitches", ["mode"] = _world.Mode, ["weapons"] = _world.Swords, ["goal"] = _world.Goal, ["shuffle"] = _world.Shuffle,
            ["item_pool"] = _world.Wishes.Pool, ["item_functionality"] = _world.Functionality, ["accessibility"] = _world.Accessibility, ["hints"] = _world.Wishes.Hints,
            ["keysanity"] = _world.Keysanity,
        };
        return told;
    }

    private JsonObject ToldBosses()
    {
        var bosses = new JsonObject();
        foreach (string dungeon in (string[])["Eastern Palace", "Desert Palace", "Tower of Hera", "Hyrule Castle", "Palace of Darkness", "Swamp Palace", "Skull Woods",
            "Thieves Town", "Ice Palace", "Misery Mire", "Turtle Rock"])
            bosses[dungeon.Replace(" of ", " Of ")] = dungeon == "Hyrule Castle" ? "Agahnim" : _world.Dungeon(dungeon).Boss;
        var tower = (_world.Dungeon("Ganons Tower") ?? _world.Dungeon("Inverted Ganons Tower")).Bosses;
        (bosses["Ganons Tower Basement"], bosses["Ganons Tower Middle"], bosses["Ganons Tower Top"]) = (tower["bottom"], tower["middle"], tower["top"]);
        (bosses["Ganons Tower"], bosses["Ganon"]) = ("Agahnim 2", "Ganon");
        return bosses;
    }
}
