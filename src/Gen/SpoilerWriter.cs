using System.Text.Json;

namespace Randomizer.Gen;

/// <summary>
/// Writes a generated seed as the mod reads seeds (<see cref="Randomizer.Seed.Load"/>): alttpr.com's spoiler format,
/// its locations and items named as alttpr names them, the settings in "meta", and the generator's own record
/// ("triforge": the seed code, the settings' values and code, the generator's version).
/// </summary>
internal static class SpoilerWriter
{
    // Archipelago's location names that alttpr names otherwise.
    private static readonly Dictionary<string, string> kRenamed = new()
    {
        ["Bonk Rock Cave"] = "Pegasus Rocks", ["Bumper Cave Ledge"] = "Bumper Cave", ["Graveyard Cave"] = "Graveyard Ledge",
        ["Hype Cave - Generous Guy"] = "Hype Cave - NPC", ["Mini Moldorm Cave - Generous Guy"] = "Mini Moldorm Cave - NPC",
        ["Peg Cave"] = "Hammer Pegs", ["Hyrule Castle - Zelda's Chest"] = "Hyrule Castle - Zelda's Cell",
        ["Ganons Tower - Validation Chest"] = "Ganon's Tower - Moldorm Chest",
    };

    public static string LocationName(string name) =>
        kRenamed.TryGetValue(name, out var n) ? n : name.StartsWith("Ganons Tower - ") ? "Ganon's Tower - " + name[15..] : name;

    private static readonly string[] kMode = { "standard", "open", "inverted", "retro" };
    private static readonly string[] kGoal = { "ganon", "fast_ganon", "dungeons", "pedestal", "triforce-hunt" };
    private static readonly string[] kWeapons = { "randomized", "assured", "vanilla", "swordless" };
    private static readonly string[] kPool = { "easy", "normal", "hard", "expert" };
    private static readonly string[] kPlacement = { "basic", "advanced" };
    private static readonly string[] kDungeonItems = { "standard", "mc", "mcs", "full" };
    private static readonly string[] kAccess = { "items", "locations", "none" };
    private static readonly string[] kLogic = { "NoGlitches", "OverworldGlitches", "MajorGlitches", "NoLogic" };

    /// <summary>The seed's file; <paramref name="name"/> and <paramref name="made"/> as the seed list shows them
    /// (left out: the file is the same for the same code and settings).</summary>
    public static string Write(GeneratedSeed seed, string name = null, DateTime? made = null)
    {
        var world = seed.World;
        var s = seed.Settings;
        using var stream = new MemoryStream();
        using (var j = new Utf8JsonWriter(stream, new JsonWriterOptions { Indented = true }))
        {
            j.WriteStartObject();
            j.WriteString("hash", seed.Hash);
            if (name != null)
                j.WriteString("name", name);
            j.WriteStartObject("triforge");
            j.WriteNumber("version", Generator.Version);
            j.WriteString("code", string.Join(",", seed.Code));
            j.WriteString("settings_code", string.Join(",", s.Code));
            j.WriteString("preset", s.Name);
            j.WriteStartObject("settings");
            for (int i = 0; i < Settings.Defs.Length; i++)
                j.WriteString(Settings.Defs[i].Key, Settings.Defs[i].Values[s.Values[i]]);
            j.WriteEndObject();
            j.WriteNumber("attempts", seed.Attempts);
            // the shops changed (Retro's quiver and keys), their three places as Archipelago names the items
            j.WriteStartArray("shops");
            foreach (var shop in seed.World.Shops.Where(sh => sh.Locked && sh.Region != "Potion Shop"))
            {
                j.WriteStartObject();
                j.WriteString("region", shop.Region);
                j.WriteNumber("room", shop.Room);
                j.WriteNumber("area", shop.Area);
                // the door that leads to it (Shops.py get_bytes: known when it is its only one), wherever the shuffle put it
                var ways = seed.World.Region(shop.Region).Entrances;
                j.WriteNumber("door", ways.Count == 1 && EntranceData.DoorAddresses.TryGetValue(ways[0].Name, out var way) ? way.Slot : -1);
                j.WriteStartArray("slots");
                foreach (var place in shop.Slots)
                {
                    j.WriteStartObject();
                    j.WriteString("item", place.Item);
                    j.WriteNumber("price", place.Price);
                    j.WriteNumber("max", place.Max);
                    if (place.Replacement != null)
                    {
                        j.WriteString("replacement", place.Replacement);
                        j.WriteNumber("replacement_price", place.ReplacementPrice);
                    }
                    j.WriteEndObject();
                }
                j.WriteEndArray();
                j.WriteEndObject();
            }
            j.WriteEndArray();
            // Retro's take-any caves: the cave, its door (the game's entrance), what it is made from and holds
            j.WriteStartArray("take_anys");
            foreach (var ta in seed.World.TakeAnys)
            {
                j.WriteStartObject();
                j.WriteString("name", ta.Name);
                j.WriteString("cave", ta.Cave);
                j.WriteNumber("door", ta.Door);
                j.WriteNumber("target", ta.Target);
                j.WriteNumber("room", ta.Room);
                j.WriteStartArray("items");
                foreach (var item in ta.Items)
                    j.WriteStringValue(item);
                j.WriteEndArray();
                j.WriteEndObject();
            }
            j.WriteEndArray();
            // the prizes' tables (shuffle prizes): the enemies' packs, a pulled tree's three, the crab's, the stun's, the fish's
            if (seed.World.Prizes is { } pz)
            {
                j.WriteStartObject("prizes");
                j.WriteStartArray("packs");
                foreach (byte b in pz.Packs) j.WriteNumberValue(b);
                j.WriteEndArray();
                j.WriteStartArray("tree_pulls");
                foreach (byte b in pz.TreePulls) j.WriteNumberValue(b);
                j.WriteEndArray();
                j.WriteNumber("crab", pz.CrabFirst);
                j.WriteNumber("crab_last", pz.CrabLast);
                j.WriteNumber("stun", pz.Stun);
                j.WriteNumber("fish", pz.Fish);
                j.WriteEndObject();
            }
            // the enemies' health and damage groups (-1: the game's) and the groups' damage by mail
            if (seed.World.Enemies is { } en)
            {
                j.WriteStartObject("enemies");
                j.WriteStartArray("health");
                foreach (int v in en.Health) j.WriteNumberValue(v);
                j.WriteEndArray();
                j.WriteStartArray("damage_group");
                foreach (int v in en.DamageGroup) j.WriteNumberValue(v);
                j.WriteEndArray();
                if (en.GroupDamage != null)
                {
                    j.WriteStartArray("group_damage");
                    foreach (int v in en.GroupDamage) j.WriteNumberValue(v);
                    j.WriteEndArray();
                }
                j.WriteEndObject();
            }
            // pot shuffle: each room's pots, [x, y, what it hides]
            if (seed.World.Pots is { } pots)
            {
                j.WriteStartObject("pots");
                foreach (var (room, list) in pots.OrderBy(p => p.Key))
                {
                    j.WriteStartArray(room.ToString());
                    foreach (var (x, y, item) in list)
                    {
                        j.WriteStartArray();
                        j.WriteNumberValue(x); j.WriteNumberValue(y); j.WriteNumberValue(item);
                        j.WriteEndArray();
                    }
                    j.WriteEndArray();
                }
                j.WriteEndObject();
            }
            // enemy shuffle: the sprite graphics groups changed [4 subgroups], each room changed (its group, its sprites
            // changed [place in its list, type (overlords 0x100 on)])
            if (seed.World.EnemyRooms is { } er)
            {
                j.WriteStartObject("enemy_shuffle");
                j.WriteStartObject("groups");
                foreach (var (g, subs) in er.Groups.OrderBy(p => p.Key))
                {
                    j.WriteStartArray(g.ToString());
                    foreach (int v in subs) j.WriteNumberValue(v);
                    j.WriteEndArray();
                }
                j.WriteEndObject();
                j.WriteStartObject("rooms");
                foreach (var (room, (group, sprites)) in er.Rooms.OrderBy(p => p.Key))
                {
                    j.WriteStartObject(room.ToString());
                    j.WriteNumber("group", group);
                    j.WriteStartArray("sprites");
                    foreach (var (place, type) in sprites.OrderBy(p => p.Key))
                    {
                        j.WriteStartArray();
                        j.WriteNumberValue(place); j.WriteNumberValue(type);
                        j.WriteEndArray();
                    }
                    j.WriteEndArray();
                    j.WriteEndObject();
                }
                j.WriteEndObject();
                j.WriteStartObject("areas");
                foreach (var (area, (group, sprites)) in er.Areas.OrderBy(p => p.Key))
                {
                    j.WriteStartObject(area.ToString());
                    j.WriteNumber("group", group);
                    j.WriteStartArray("sprites");
                    foreach (var (place, type) in sprites.OrderBy(p => p.Key))
                    {
                        j.WriteStartArray();
                        j.WriteNumberValue(place); j.WriteNumberValue(type);
                        j.WriteEndArray();
                    }
                    j.WriteEndArray();
                    j.WriteEndObject();
                }
                j.WriteEndObject();
                j.WriteEndObject();
            }
            // boss shuffle: each dungeon's boss (Ganon's Tower: its three)
            if (seed.Settings["boss"] != 0)
            {
                j.WriteStartObject("bosses");
                foreach (var (dn, d) in seed.World.Dungeons)
                {
                    if (d.Boss != null && dn != "Ganons Tower" && dn != "Agahnims Tower")
                        j.WriteString(dn, d.Boss.Name);
                    if (d.Bottom != null) j.WriteString(dn + " bottom", d.Bottom.Name);
                    if (d.Middle != null) j.WriteString(dn + " middle", d.Middle.Name);
                    if (d.Top != null) j.WriteString(dn + " top", d.Top.Name);
                }
                j.WriteEndObject();
            }
            // entrance shuffle: what the game's tables get (Rom.py's "patch entrance/exits/holes"): a door's slot in the
            // overworld's door table and the entrance id it takes to; a hole's addresses in the fall hole table and its
            // entrance id; an exit's row in the exit table and the door's 13 values it leads out to (room, area, vram,
            // scroll y x, link y x, camera y x, unknown 1 2, door 1 2: the room is not written); and what the links ask
            // of the game
            if (s["entrances"] != 0)
            {
                j.WriteStartObject("entrance_shuffle");
                j.WriteStartArray("doors");
                foreach (var e in world.Exits.Where(e => e.GameTarget != null && e.Row == null && e.Holes == null))
                {
                    j.WriteStartArray();
                    j.WriteNumberValue(e.Slot); j.WriteNumberValue(e.GameTarget.Value);
                    j.WriteEndArray();
                }
                j.WriteEndArray();
                j.WriteStartArray("holes");
                foreach (var e in world.Exits.Where(e => e.GameTarget != null && e.Holes != null))
                {
                    j.WriteStartArray();
                    j.WriteNumberValue(e.GameTarget.Value);
                    foreach (int a in e.Holes) j.WriteNumberValue(a);
                    j.WriteEndArray();
                }
                j.WriteEndArray();
                j.WriteStartArray("exits");
                foreach (var e in world.Exits.Where(e => e.GameTarget != null && e.Row != null))
                {
                    j.WriteStartArray();
                    j.WriteNumberValue(e.GameTarget.Value);
                    foreach (int v in ExitRow(e, s)) j.WriteNumberValue(v);
                    j.WriteEndArray();
                }
                j.WriteEndArray();
                j.WriteBoolean("swamp_patch", world.SwampPatchRequired);
                j.WriteBoolean("powder_patch", world.PowderPatchRequired);
                j.WriteBoolean("ganon_at_pyramid", world.GanonAtPyramid);
                j.WriteBoolean("ganons_tower_vanilla", world.GanonsTowerVanilla);
                // allow smith into multi-entrance caves in appropriate shuffles
                j.WriteBoolean("smith_travels_freely", s["entrances"] >= 2 || (s["entrances"] == 1 && s.Inverted));
                // block HC upstairs doors in rain state in standard mode
                j.WriteBoolean("block_castle_doors_in_rain", s.Standard);
                j.WriteEndObject();
            }
            // patch_shuffled_dark_sanc (inverted): the door leading to the dark sanctuary, its place in the door table and
            // the 13 values of its exit row (where Link comes out after starting there)
            if (s.Inverted)
            {
                var door = world.Region("Inverted Dark Sanctuary").Entrances.First(e => e.Parent.Name != "Menu");
                var d = EntranceData.DoorAddresses[door.Name];
                j.WriteStartArray("dark_sanctuary");
                j.WriteNumberValue(d.Slot);
                foreach (int v in d.Row) j.WriteNumberValue(v);
                j.WriteEndArray();
            }
            // the hints' texts, by the game's message number
            j.WriteStartObject("hints");
            foreach (var (message, text) in seed.Hints.OrderBy(h => h.Key))
                j.WriteString(message.ToString(), text);
            j.WriteEndObject();
            if (made != null)
                j.WriteString("made", made.Value.ToString("yyyy-MM-ddTHH:mm:ss", System.Globalization.CultureInfo.InvariantCulture));
            j.WriteEndObject();

            j.WriteStartObject("spoiler");
            j.WriteStartObject("Equipped");
            int slot = 1;
            foreach (var item in world.StartItems)
                j.WriteString($"Equipment Slot {slot++}", item.SpoilerName + ":1");
            j.WriteEndObject();
            // the locations, by area as alttpr groups them (the mod only reads location -> item)
            foreach (var group in world.SeedLocations.GroupBy(Area))
            {
                j.WriteStartObject(group.Key);
                foreach (var l in group)
                    j.WriteString(LocationName(l.Name) + ":1", l.Item.SpoilerName + ":1");
                j.WriteEndObject();
            }
            if (s["entrances"] != 0)
            {
                // alttpr's list of the links
                j.WriteStartArray("Entrances");
                foreach (var (entrance, exit, direction) in world.EntranceLinks)
                {
                    j.WriteStartObject();
                    j.WriteString("entrance", entrance);
                    j.WriteString("exit", exit);
                    j.WriteString("direction", direction);
                    j.WriteEndObject();
                }
                j.WriteEndArray();
            }
            j.WriteStartObject("Special");
            j.WriteString("Misery Mire Medallion:1", ItemInfo.Get(world.MireMedallion).SpoilerName + ":1");
            j.WriteString("Turtle Rock Medallion:1", ItemInfo.Get(world.TurtleMedallion).SpoilerName + ":1");
            j.WriteString("Waterfall Bottle:1", ItemInfo.Get(world.WaterfallBottle).SpoilerName + ":1");
            j.WriteString("Pyramid Bottle:1", ItemInfo.Get(world.PyramidBottle).SpoilerName + ":1");
            j.WriteEndObject();
            j.WriteStartObject("playthrough");
            int n = 1;
            foreach (var sphere in seed.Report.Spheres)
            {
                var shown = sphere.Where(l => l.Item.Progression && !l.Fixed).ToList();
                if (shown.Count == 0)
                    continue;
                j.WriteStartObject((n++).ToString());
                foreach (var l in shown)
                    j.WriteString(LocationName(l.Name) + ":1", l.Item.SpoilerName + ":1");
                j.WriteEndObject();
            }
            j.WriteEndObject();
            j.WriteStartObject("meta");
            j.WriteString("mode", kMode[s["mode"]]);
            j.WriteString("goal", kGoal[s["goal"]]);
            // the numbers the seed plays (a "Random" setting drawn): the game reads these
            j.WriteString("entry_crystals_tower", world.TowerCrystals.ToString());
            j.WriteString("entry_crystals_ganon", world.GanonCrystals.ToString());
            j.WriteString("weapons", kWeapons[s["weapons"]]);
            j.WriteString("item_pool", kPool[s["pool"]]);
            j.WriteString("item_functionality", kPool[s["func"]]);
            j.WriteString("item_placement", kPlacement[s["placement"]]);
            j.WriteString("dungeon_items", kDungeonItems[s["ditems"]]);
            j.WriteString("accessibility", kAccess[s["access"]]);
            j.WriteString("logic", kLogic[s["glitches"]]);
            j.WriteString("hints", s["hints"] == 1 ? "on" : "off");
            if (s["goal"] == 4)
            {
                j.WriteString("triforce_pieces_total", Generator.TriforcePiecesTotal.ToString());
                j.WriteString("triforce_goal_pieces", Generator.TriforcePiecesRequired.ToString());
            }
            j.WriteString("worlds", "1");
            j.WriteString("build", $"Triforge generator {Generator.Version}");
            j.WriteEndObject();
            j.WriteEndObject();
            j.WriteEndObject();
        }
        return System.Text.Encoding.UTF8.GetString(stream.ToArray());
    }

    // the exits whose Link's y needs no fix (they cannot be reached from another exit)
    private static readonly HashSet<string> kNoOffsetFix = new()
    {
        "Eastern Palace Exit", "Tower of Hera Exit", "Thieves Town Exit", "Skull Woods Final Section Exit", "Ice Palace Exit", "Misery Mire Exit",
        "Palace of Darkness Exit", "Swamp Palace Exit", "Ganons Tower Exit", "Desert Palace Exit (North)", "Agahnims Tower Exit", "Spiral Cave Exit (Top)",
        "Superbunny Cave Exit (Bottom)", "Turtle Rock Ledge Exit (East)",
    };

    // Rom.py: an exit's row, Link's y fixed for some doors (the room tells which exit the row is of; the values are Zarby89's);
    // fix_skullwoods_exit, fix_palaceofdarkness_exit, fix_trock_exit from full shuffle on; shuffle_ganon always on
    private static int[] ExitRow(Exit e, Settings s)
    {
        var row = (int[])e.Row.Clone();
        int room = row[0];
        bool fix = s["entrances"] >= 3;
        if (s["entrances"] != 5 && kNoOffsetFix.Contains(e.Name))
        {
            // For exits that cannot be reached from another, no need to apply offset fixes.
        }
        else if (room == 0x0059 && fix)
            row[5] = 0x00F8;
        else if (room == 0x004a && fix)
            row[5] = 0x0640;
        else if (room == 0x00d6 && fix)
            row[5] = 0x0134;
        else if (room == 0x000c)   // fix ganons tower exit point
            row[5] = 0x00A4;
        return row;
    }

    private static string Area(Location l) => l.Region.Dungeon != null ? l.Region.Dungeon.Name
        : l.Region.IsDarkWorld && !l.Region.IsLightWorld ? "Dark World" : "Light World";
}
