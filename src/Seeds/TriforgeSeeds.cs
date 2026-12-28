using System.Globalization;
using System.Text.Json;
using Randomizer.Options;

namespace Randomizer;

/// <summary>
/// The seeds of the mod's generator (<see cref="Gen.SpoilerWriter"/>): alttpr.com's spoiler and, in "triforge", the code,
/// the settings and all that the game needs of the world it made.
/// </summary>
internal sealed class TriforgeSeeds : SeedReader
{
    // (the seeds made by the rules of another randomizer are read as its own)
    protected override bool Knows(JsonElement root) => Child(root, "triforge") is { } made && Text(made, "randomizer").Length == 0;

    protected override void Read(JsonElement root, JsonElement spoiler, Roms.RomImage rom, Seed seed, List<string> problems)
    {
        var tf = Child(root, "triforge").Value;
        seed.Origin = SeedOrigin.Triforge;
        var code = Numbers(tf, "code");
        var settings = Numbers(tf, "settings_code") is { } sc ? Gen.Settings.FromCode(sc) : null;
        if (code is { Length: Gen.SeedCode.Length } && code.All(c => c is >= 0 and <= 31) && settings != null)
            (seed.Code, seed.Settings, seed.OptionList, seed.Options) = (code, settings, OptionLists.Triforge, TriforgeOptions.Of(settings));
        if (DateTime.TryParse(Text(tf, "made"), CultureInfo.InvariantCulture, out var made))
            seed.Made = made;

        var rules = seed.Rules = GameRules.Of(seed["mode"], seed["goal"], seed["weapons"], seed["item_functionality"], seed["dungeon_items"]);
        rules.TowerCrystals = Crystals(seed["entry_crystals_tower"], null);
        rules.GanonCrystals = Crystals(seed["entry_crystals_ganon"], null);
        rules.GanonCrystalsHidden = seed.Settings?["ganon"] == 8;
        if (rules.HasPieces)
            rules.PiecesRequired = int.TryParse(seed["triforce_goal_pieces"], out int n) && n > 0 ? n : 20;
        rules.SetLimits(Gen.Pool.Named(seed["item_pool"]));

        if (Child(tf, "multiworld") is { } mw)
        {
            seed.Multiworld = new MultiworldRecord { Hash = Text(mw, "hash"), Players = Number(mw, "players"), Slot = Number(mw, "slot") };
            if (Child(mw, "owners") is { } owners)
                foreach (var o in owners.EnumerateObject())
                    if (Number(owners, o.Name, -1) is >= 0 and var slot)
                        seed.Multiworld.Owners[o.Name] = slot;
        }
        foreach (var shop in List(tf, "shops"))
            seed.Shops.Add(new ShopRecord
            {
                Region = Text(shop, "region"), Room = Number(shop, "room"), Area = Number(shop, "area", -1), Door = Number(shop, "door", -1),
                Slots = List(shop, "slots").Select(place => new ShopSlotRecord
                {
                    Item = Text(place, "item"), Price = Number(place, "price"), Max = Number(place, "max"),
                    Replacement = Text(place, "replacement", null), ReplacementPrice = Number(place, "replacement_price"),
                }).ToList(),
            });
        foreach (var cave in List(tf, "take_anys"))
            seed.TakeAnys.Add(new TakeAnyRecord
            {
                Name = Text(cave, "name"), Cave = Text(cave, "cave"), Door = Number(cave, "door"), Target = Number(cave, "target"),
                Room = Number(cave, "room"), Items = List(cave, "items").Select(i => i.ValueKind == JsonValueKind.String ? i.GetString() : "").ToList(),
            });
        if (Child(tf, "prizes") is { } pz && Numbers(pz, "packs") is { Length: 56 } packs && Numbers(pz, "tree_pulls") is { Length: 3 } trees)
        {
            byte One(string key) => (byte)Number(pz, key);
            seed.Prizes = new Gen.PrizeTables(packs.Select(b => (byte)b).ToArray(), trees.Select(b => (byte)b).ToArray(),
                                              One("crab"), One("crab_last"), One("stun"), One("fish"));
        }
        if (Child(tf, "enemies") is { } en && Numbers(en, "health") is { Length: Gen.EnemyStats.Types } health
            && Numbers(en, "damage_group") is { Length: Gen.EnemyStats.Types } group && Numbers(en, "group_damage") is null or { Length: 30 })
            seed.Enemies = new Gen.EnemyTables(health, group, Numbers(en, "group_damage"));
        if (Child(tf, "bosses") is { } bosses)
            foreach (var b in bosses.EnumerateObject())
                if (b.Value.ValueKind == JsonValueKind.String)
                    seed.Bosses[b.Name] = b.Value.GetString();
        if (Child(tf, "enemy_shuffle") is { } es)
        {
            if (Child(es, "groups") is { } groups)
                foreach (var g in groups.EnumerateObject())
                    if (int.TryParse(g.Name, out int id) && id is >= 0 and < 144 && Numbers(groups, g.Name) is { Length: 4 } subs)
                        seed.EnemyGroups[id] = subs;
            ReadEnemies(es, "rooms", seed.EnemyRooms, 0x128);
            ReadEnemies(es, "areas", seed.EnemyAreas, 0x100);
        }
        if (Numbers(tf, "dark_sanctuary") is { Length: 14 } sanctuary)
            seed.DarkSanctuary = sanctuary;
        if (Child(tf, "entrance_shuffle") is { } entrances)
            seed.Entrances = EntranceRecord.Read(entrances);
        if (Child(tf, "pots") is { } pots)
            foreach (var room in pots.EnumerateObject())
                if (int.TryParse(room.Name, out int id) && room.Value.ValueKind == JsonValueKind.Array)
                    seed.Pots[id] = Rows(room.Value, 3);
        if (Child(tf, "hints") is { } hints)
            foreach (var hint in hints.EnumerateObject())
                if (int.TryParse(hint.Name, out int message) && hint.Value.ValueKind == JsonValueKind.String)
                    seed.Hints[message] = hint.Value.GetString();

        if (rules.Start == StoryStart.Inverted && seed.DarkSanctuary == null)
            problems.Add("inverted mode without its dark sanctuary");
        if (seed["worlds"] is not ("" or "1") && seed.Multiworld == null)
            problems.Add("multiworld");   // (played through the server: its file carries whose item each location holds)
    }

    private static void ReadEnemies(JsonElement shuffle, string part, Dictionary<int, EnemyRoomRecord> into, int count)
    {
        if (Child(shuffle, part) is not { } places)
            return;
        foreach (var r in places.EnumerateObject())
            if (int.TryParse(r.Name, out int id) && id >= 0 && id < count && r.Value.ValueKind == JsonValueKind.Object && Number(r.Value, "group", -1) is >= 0 and var group)
                into[id] = new EnemyRoomRecord
                {
                    Group = group,
                    Sprites = r.Value.TryGetProperty("sprites", out var sprites) && sprites.ValueKind == JsonValueKind.Array ? Rows(sprites, 2) : new(),
                };
    }

    // [[1, 2], [3, 4]...]: the rows of that length, their numbers from 0
    private static List<int[]> Rows(JsonElement rows, int length) =>
        rows.EnumerateArray().Where(p => p.ValueKind == JsonValueKind.Array && p.GetArrayLength() == length)
            .Select(p => p.EnumerateArray().Select(v => v.ValueKind == JsonValueKind.Number && v.TryGetInt32(out int n) ? n : -1).ToArray()).Where(row => row.All(n => n >= 0)).ToList();
}
