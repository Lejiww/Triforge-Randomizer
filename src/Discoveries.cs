using Randomizer.Archipelago;
using Randomizer.Tracking;
using Triforge.Api;

namespace Randomizer;

/// <summary>What was seen of the seed in a game file, kept with it: every place by the seeds' name of it.</summary>
public sealed class SeenRecord
{
    /// <summary>The doors gone through, the holes (their place in the game's tables), the ways out (their row).</summary>
    public HashSet<int> Doors { get; set; } = new();
    public HashSet<int> Holes { get; set; } = new();
    public HashSet<int> Exits { get; set; } = new();
    /// <summary>The items seen where they lie, or read of: what each looked like.</summary>
    public Dictionary<string, string> Items { get; set; } = new();
    /// <summary>The dungeons' prizes the world's map showed, or someone told.</summary>
    public HashSet<string> Prizes { get; set; } = new();
    public HashSet<string> Shops { get; set; } = new();
    /// <summary>The bosses' rooms entered, or their pictures seen on a dungeon's map.</summary>
    public HashSet<string> Bosses { get; set; } = new();
    /// <summary>The medallion read on the sign of Misery Mire, of Turtle Rock.</summary>
    public bool Mire { get; set; }
    public bool TurtleRock { get; set; }
    /// <summary>What the player wrote on squares of the tracker's map: <see cref="PlayerMarks"/>'s words, or the item one needs there.</summary>
    public Dictionary<string, string> Marks { get; set; } = new();
}

/// <summary>What a player may write on a square of the tracker's map, beside the name of an item.</summary>
internal static class PlayerMarks
{
    /// <summary>To come back to, and left aside (drawn as done).</summary>
    public const string Back = "back", Aside = "aside";

    /// <summary>The items one may lack somewhere.</summary>
    public static readonly string[] Needs = ["Hookshot", "Hammer", "Lamp", "Bomb", "Bow", "FireRod", "IceRod", "CaneOfSomaria", "PegasusBoots", "Flippers", "PowerGlove", "TitansMitt", "MoonPearl",
        "MagicMirror", "OcarinaInactive", "BookOfMudora", "Bottle", "Mushroom", "Cape", "CaneOfByrna", "Bombos", "Ether", "Quake", "L1Sword"];
}

/// <summary>
/// Notes what the player sees of the seed as it shows on the screen, and tells it to the tracker: all it may know of the
/// seed beside its rules.
/// </summary>
internal sealed class Discoveries
{
    private const AreaId MireSwamp = (AreaId)0x70, TurtleTop = (AreaId)0x47;
    private const int MiresOpens = 3, TurtlesOpens = 4;   // (the animation of an entrance a medallion opens)
    private const int FirstHearts = 3;

    // What is engraved, read with the book: the message, the place it speaks of.
    private static readonly Dictionary<MessageId, string> s_engraved = new()
    {
        [MessageId.HylianTabletMasterSword] = "Master Sword Pedestal", [MessageId.TabletEther] = "Ether Tablet", [MessageId.TabletBombos] = "Bombos Tablet",
    };

    // Where the signs of the medallions are, in the world's pixels.
    private static readonly (AreaId Area, int X, int Y) s_mireSign = (MireSwamp, 296, 3320), s_turtleSign = (TurtleTop, 3848, 328);

    private readonly ModContext _ctx;
    private readonly Func<SeedRecord> _seed;
    private readonly Func<IReadOnlyCollection<string>> _taken;
    private readonly Func<IEnumerable<string>> _found;

    /// <param name="taken">The places emptied.</param>
    /// <param name="found">The items Link found, those he started with too when no first save gave them.</param>
    public Discoveries(ModContext ctx, Func<SeedRecord> seed, Func<IReadOnlyCollection<string>> taken, Func<IEnumerable<string>> found)
    {
        (_ctx, _seed, _taken, _found) = (ctx, seed, taken, found);
        Game.Events.World.DoorTaken.Subscribe(e => Note(Seen.Doors, e.Door));
        Game.Events.World.CameOutdoors.Subscribe(e => CameOut((int)e.Area.Id));
        Game.Events.Game.ModuleChanged.Subscribe(e =>
        {
            if (e.Current == GameModule.HoleToDungeon)
                Fell(Game.Memory.which_entrance);
        });
        Game.Events.Text.Showing.Subscribe(Read);
        Game.Events.Frame.Ended.Subscribe(_ => Look());
    }

    public SeenRecord Seen { get; private set; } = new();

    /// <summary>Goes up with each thing seen: what was worked out from the ones before is to be done again.</summary>
    public int Version { get; private set; }

    /// <summary>A game file is loaded: what was seen in it.</summary>
    public void Load()
    {
        Seen = _ctx.FileData.Get<SeenRecord>("Seen") ?? new();
        Version++;
    }

    private void Note<T>(ISet<T> among, T what)
    {
        if (_seed() != null && among.Add(what))
            Keep();
    }

    private void Keep()
    {
        _ctx.FileData.Set("Seen", Seen);
        Version++;
    }

    /// <summary>The player's own mark on a square of the map, null for none.</summary>
    public string MarkOn(string square) => Seen.Marks?.GetValueOrDefault(square);

    public void Mark(string square, string mark)
    {
        Seen.Marks ??= new();
        if (string.IsNullOrEmpty(mark) ? !Seen.Marks.Remove(square) : Seen.Marks.GetValueOrDefault(square) == mark)
            return;
        if (!string.IsNullOrEmpty(mark))
            Seen.Marks[square] = mark;
        Keep();
    }

    // ---- what is seen -------------------------------------------------------------------------------------------------
    /// <summary>An item seen where it lies.</summary>
    /// <param name="looksLike">What it looks like (a trap: something else).</param>
    public void Item(string place, string looksLike)
    {
        if (_seed() == null || Seen.Items.ContainsKey(place))
            return;
        Seen.Items[place] = looksLike;
        Keep();
    }

    /// <summary>The prize of a dungeon, on the world's map or told.</summary>
    public void Prize(string place) => Note(Seen.Prizes, place);

    /// <summary>Who waits in a boss's room.</summary>
    public void Boss(string place) => Note(Seen.Bosses, place);

    public void Shop(ShopRecord shop) => Note(Seen.Shops, Ways.NameOf(shop, _seed()));

    // The way out that puts Link there.
    private void CameOut(int area)
    {
        if (_seed()?.Entrances is { } doors && doors.Exits.Find(e => e[2] == area && e[6] == Game.Link.Y && e[7] == Game.Link.X) is { } way)
            Note(Seen.Exits, way[0]);
    }

    // The holes that lead there: one hole, made of several places.
    private void Fell(int entrance)
    {
        if (_seed()?.Entrances is { } doors && doors.Holes.Find(h => h[0] == entrance) is { } hole)
            foreach (int address in hole.Skip(1))
                Note(Seen.Holes, Ways.HolePlace(address));
    }

    private void Read(MessageShowingArgs e)
    {
        if (e.Skip || !e.Message.IsGame || _seed() is not { } seed || !s_engraved.TryGetValue(e.Message.Id, out string place)
            || !(seed.Texts.ContainsKey((int)e.Message.Id) || seed.Hints.ContainsKey((int)e.Message.Id)))
            return;
        // (of a key, a map... it does not say which dungeon it is for)
        if (seed.Items.TryGetValue(place, out string item) && DungeonItems.Of(item) == null)
            Item(place, item);
    }

    private void Look()
    {
        if (_seed() is not { } seed || Game.World.Module < GameModule.Dungeon)
            return;
        int opens = Game.Memory.trigger_special_entrance;
        if (!Seen.Mire && (opens == MiresOpens || Signed(seed, s_mireSign)))
        {
            Seen.Mire = true;
            Keep();
        }
        if (!Seen.TurtleRock && (opens == TurtlesOpens || Signed(seed, s_turtleSign)))
        {
            Seen.TurtleRock = true;
            Keep();
        }
        if (seed.Bosses.Count > 0 && Game.World.IsIndoors && Game.World.Module == GameModule.Dungeon && BossRooms.PlaceOf((int)Game.World.Room.Value) is { } boss)
            Boss(boss);
    }

    // (only the seeds of the randomizers' ROMs have their medallions drawn on the signs)
    private static bool Signed(SeedRecord seed, (AreaId Area, int X, int Y) sign) => seed.Rules.AsTheirRoms && Game.World.IsPlaying && !Game.World.IsIndoors
        && Game.World.OverworldArea == sign.Area && Game.World.IsOnScreen(sign.X, sign.Y, 16, 8);

    // ---- all of it ----------------------------------------------------------------------------------------------------
    /// <summary>The items Link has had, by the seeds' names; <see cref="Sight.Have"/> counts them.</summary>
    private List<string> Items(SeedRecord seed)
    {
        // (the first save's own; the three first hearts are no item)
        var items = StartItems.Of(seed.Rules);
        for (int i = 0; i < FirstHearts; i++)
            items.Remove(FirstHeart);
        var found = _found().ToList();
        if (seed.Rules.FirstSave == null)
            for (int i = seed.Equipped.Count(e => e == FirstHeart); i > 0; i--)
                found.Remove(FirstHeart);
        return [.. items, .. found];
    }

    private const string FirstHeart = "BossHeartContainer";

    /// <summary>What the player has and knows now.</summary>
    public Sight Now()
    {
        var seed = _seed();
        var items = Items(seed);
        var taken = _taken().ToHashSet();
        var sold = _ctx.FileData.Get("Sold", new Dictionary<int, int>());
        var held = new Dictionary<string, string>();
        bool Mine(string place) => seed.Multiworld is not { } all || !all.Owners.TryGetValue(place, out int owner) || owner == all.Slot;
        foreach (var (place, item) in Seen.Items)
            held[place] = s_engraved.ContainsValue(place) && !Mine(place) ? "" : item;
        foreach (string place in Seen.Prizes.Concat(taken))
            if (seed.Items.TryGetValue(place, out string item))
                held[place] = Mine(place) ? item : "";
        foreach (var shop in seed.Shops.Where(s => s.Counted && s.First >= 0))
        {
            bool visited = Seen.Shops.Contains(Ways.NameOf(shop, seed));
            foreach (var (place, number) in Checks.Of(shop))
            {
                var ware = shop.Slots[number - shop.First];
                if (sold.GetValueOrDefault(number) > 0)
                    taken.Add(place);
                else if (!visited)
                    continue;
                held[place] = ware.Player > 0 ? "" : Roms.RomItems.OfArchipelago(ware.Item) ?? ware.Item;
            }
        }
        Thing Medallion(bool seen, string sign) => seen && seed.Items.TryGetValue(sign, out string item) && Enum.TryParse<Thing>(item, out var medallion) ? medallion : Thing.Nothing;
        var progress = Game.Story.Progress;
        return new()
        {
            Have = Sight.Count(items, seed.Rules), Items = items, Taken = taken, Held = held,
            Seen = held.Where(h => !taken.Contains(h.Key)).ToDictionary(h => h.Key, h => h.Value),
            Mire = Medallion(Seen.Mire, "Misery Mire Medallion"), TurtleRock = Medallion(Seen.TurtleRock, "Turtle Rock Medallion"),
            Bosses = seed.Bosses.Where(b => Seen.Bosses.Contains(b.Key)).ToDictionary(b => b.Key, b => b.Value),
            Doors = [.. Seen.Doors], Holes = [.. Seen.Holes], Exits = [.. Seen.Exits], Shops = [.. Seen.Shops],
            Zelda = progress >= StoryProgress.ZeldaRescued, Agahnim1 = progress >= StoryProgress.AgahnimBeaten,
            Agahnim2 = (Game.World.Areas[AreaId.Pyramid].Flags & PyramidHole) != 0 && !(seed.Rules.PyramidOpen && !Agahnim2Beaten),
        };
    }

    private const int PyramidHole = 0x20, BossBeaten = 0x800;
    private static bool Agahnim2Beaten => (Game.World.Rooms[RoomId.GanonsTower7FAgahnim].Flags & BossBeaten) != 0;
}
