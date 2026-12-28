// Ported from the generator of alttpr.com (sporchia/alttp_vt_randomizer), MIT License, Copyright (c) 2016 sporchia.
namespace Randomizer.Alttpr;

/// <summary>A part of the world: a dungeon, or a piece of the outside, with what it takes to enter it.</summary>
internal class Region(World world)
{
    private Item[] _own = [];

    public World World { get; } = world;
    public string Name { get; protected set; } = "Unknown";
    public Places Locations { get; protected set; } = new();
    public Shops Shops { get; protected set; } = new();
    public Location PrizeLocation { get; protected set; }

    /// <summary>What the map shows of it when the crystals are told of (<see cref="RomWriter"/>).</summary>
    public int MapReveal { get; protected set; }

    /// <summary>Where its music is written: it says whether its prize is a pendant or a crystal.</summary>
    public int[] MusicAddresses { get; protected set; } = [];

    public Boss Boss { get; protected set; }
    protected Boss BossTop, BossMiddle, BossBottom;

    protected Need Entering, Completing;

    /// <summary>What the site asks for by a name that no item has: it is never held.</summary>
    protected const bool Misspelled = false;

    protected void Own(params Id[] items) => _own = Array.ConvertAll(items, World.Item);

    /// <summary>Its rules (a world without logic has none).</summary>
    public virtual void Initialize() { }

    public bool CanEnter(Places locations, Items items) => Entering == null || Entering(locations, items);
    public bool CanComplete(Places locations, Items items) => Completing == null || Completing(locations, items);

    /// <summary>One of its own keys, its map, its compass.</summary>
    public bool IsRegionItem(Item item) => Array.IndexOf(_own, item) >= 0;

    public bool CanFill(Item item) => !((!World.On("region.wildKeys") && item.Is(Kind.Key)
            || !World.On("region.wildBigKeys") && item.Is(Kind.BigKey)
            || item.Id == Id.KeyH2 && World.Text("mode.state") == "standard" && World.Text("logic") != "NoLogic"   // (the sewers' key cannot leave)
            || !World.On("region.wildMaps") && item.Is(Kind.Map)
            || !World.On("region.wildCompasses") && item.Is(Kind.Compass))
        && !IsRegionItem(item));

    // ---- bosses: Ganon's Tower has four, by the floor they are on
    public Boss BossAt(string level) => level switch { "top" => BossTop, "middle" => BossMiddle, "bottom" => BossBottom, _ => Boss } ?? Boss;

    public void SetBoss(Boss boss, string level = "")
    {
        switch (level)
        {
            case "top" when BossTop != null: BossTop = boss; break;
            case "middle" when BossMiddle != null: BossMiddle = boss; break;
            case "bottom" when BossBottom != null: BossBottom = boss; break;
            default: Boss = boss; break;
        }
    }

    /// <summary>Whether this boss's fight fits in its room (the ice of Kholdstare's melts only in the Ice Palace without a sword).</summary>
    public virtual bool CanPlaceBoss(string boss, string level = "top") =>
        !(Name != "Ice Palace" && World.Text("mode.weapons") == "swordless" && boss == "Kholdstare") && boss is not ("Agahnim" or "Agahnim2" or "Ganon");
}
