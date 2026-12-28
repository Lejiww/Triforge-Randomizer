namespace Randomizer.Gen;

/// <summary>One setting of the generator: its key, label, group, values, and which of them seeds are made with.</summary>
internal sealed class SettingDef
{
    public readonly string Key, Label, Group;
    public readonly string[] Values;
    /// <summary>What each value does (one line per value, or one line for all).</summary>
    public readonly string[] Help;
    /// <summary>The values seeds are made with; the others only keep their place in the settings' codes.</summary>
    public readonly bool[] Made;

    public SettingDef(string group, string key, string label, string[] values, string[] help, params int[] made)
    {
        Group = group; Key = key; Label = label; Values = values; Help = help;
        Made = new bool[values.Length];
        foreach (int value in made)
            Made[value] = true;
    }
}

/// <summary>
/// The generator's settings (those of alttpr.com; a few values only keep their place in the codes: <see cref="SettingDef.Made"/>), the
/// presets, and the two codes of a seed: the seed code (7 items of 32, see <see cref="SeedCode"/>) and the settings'
/// code, shown only when the settings are not a preset.
/// </summary>
internal sealed class Settings
{
    public static readonly SettingDef[] Defs =
    {
        new("World", "mode", "World state", new[] { "Standard", "Open", "Inverted", "Retro" },
            new[] { "Starts with the rain: Link's uncle, the escape with Zelda, then the world opens.",
                    "Starts in Link's house, the world open at once (no escape with Zelda).",
                    "The Dark World is the starting world: Link lives there, the Light World needs the Moon Pearl.",
                    "Open, and: a small key opens any dungeon's door (bought in five shops, 100 rupees; 19 in the world), " +
                    "the bow shoots rupees once the quiver is bought (80), five small caves give a choice: an old man's " +
                    "sword, or a blue potion or a heart container." }, 0, 1, 2, 3),
        new("Goal", "goal", "Goal", new[] { "Defeat Ganon", "Fast Ganon", "All Dungeons", "Pedestal", "Triforce Hunt" },
            new[] { "Climb Ganon's Tower, beat Agahnim, then Ganon.",
                    "Ganon's Tower is optional: the pyramid's hole opens with the crystals.",
                    "Every dungeon and Agahnim before Ganon.", "Pull the Master Sword from its pedestal (the three pendants).",
                    "Collect pieces of the Triforce spread over the world." }, 0, 1, 2, 3, 4),
        new("Goal", "tower", "Crystals for Ganon's Tower", new[] { "0", "1", "2", "3", "4", "5", "6", "7", "Random" },
            new[] { "How many crystals open Ganon's Tower on Death Mountain (Random: 0-7, kept secret)." },
            0, 1, 2, 3, 4, 5, 6, 7, 8),
        new("Goal", "ganon", "Crystals for Ganon", new[] { "0", "1", "2", "3", "4", "5", "6", "7", "Random" },
            new[] { "How many crystals Ganon needs before he can be hurt (Random: 0-7, kept secret)." },
            0, 1, 2, 3, 4, 5, 6, 7, 8),
        new("Items", "weapons", "Swords", new[] { "Randomized", "Assured", "Vanilla", "Swordless" },
            new[] { "The swords are anywhere.", "Link starts with the Fighter's Sword, the others are anywhere.",
                    "Swords where the original game puts them.", "No sword at all: the hammer and the rods do the work." }, 0, 1, 2, 3),
        new("Items", "pool", "Item pool", new[] { "Easy", "Normal", "Hard", "Expert" },
            new[] { "More of everything: 8 swords, shields, bottles, 12 more pieces of heart, double magic.",
                    "The original game's upgrades.",
                    "Up to the Tempered Sword, the Red Shield, the Blue Mail; fewer hearts count (6 containers, 16 pieces).",
                    "Up to the Master Sword, the Blue Shield, no mail; few hearts count (2 containers, 8 pieces)." }, 0, 1, 2, 3),
        new("Items", "func", "Item functionality", new[] { "Easy", "Normal", "Hard", "Expert" },
            new[] { "As Normal, and the hammer hurts Ganon, the medallions work anywhere without a sword.",
                    "The items as in the original game.",
                    "Potions heal 7 hearts and half the magic, the cape costs twice the magic, no fairy in a bottle, the Byrna " +
                    "doesn't protect, silver arrows only on Ganon, only the hookshot stuns.",
                    "As Hard, potions heal 4 hearts and a quarter of the magic, nothing stuns." }, 0, 1, 2, 3),
        new("Items", "prizes", "Prize shuffle", new[] { "Off", "General" },
            new[] { "The prizes as in the original game.",
                    "The enemies' prize packs in another order; a pulled tree, the rupee crab, a stunned enemy and the saved " +
                    "fish give other prizes." }, 0, 1),
        new("Items", "placement", "Item placement", new[] { "Basic", "Advanced" },
            new[] { "Dark rooms always need the Lamp; nothing needs tricks only experienced players know.",
                    "Dark rooms with a torch may need the Fire Rod instead of the Lamp to see." }, 0, 1),
        new("Dungeons", "ditems", "Dungeon items", new[] { "Standard", "Maps & Compasses", "+ Small Keys", "Keysanity" },
            new[] { "Keys, maps and compasses stay in their dungeon.", "Maps and compasses anywhere in the world.",
                    "Maps, compasses and small keys anywhere.", "Every dungeon item anywhere, big keys too." }, 0, 1, 2, 3),
        new("Dungeons", "access", "Accessibility", new[] { "100% Inventory", "100% Locations", "Beatable" },
            new[] { "Every item can be reached (rupees, ammunition, maps... may be out of reach).",
                    "Every place can be reached, keys included.",
                    "Only beating the game is guaranteed." }, 0, 1, 2),
        new("Logic", "glitches", "Glitches required", new[] { "None", "Overworld Glitches", "Major Glitches", "No Logic" },
            new[] { "Which glitches the game may need you to use." }, 0),
        new("Logic", "hints", "Hints", new[] { "Off", "On" },
            new[] { "The telepathic tiles say what they say in the original game.",
                    "The telepathic tiles and a few people tell where some items are (and a few jokes)." }, 0, 1),
        new("Entrances", "entrances", "Entrance shuffle", new[] { "None", "Simple", "Restricted", "Full", "Crossed", "Insanity" },
            new[] { "Every door leads where it does in the original game.",
                    "The dungeons swapped among themselves, the caves of several doors kept whole, the small caves and houses shuffled.",
                    "As Simple, but the caves of several doors may have their doors anywhere in their own world.",
                    "Dungeons, caves and houses all shuffled together, each world keeping its own doors.",
                    "As Full, the light and dark worlds mixed: a door may lead into the other world.",
                    "Every door and every exit on its own: going in and coming out may take you to different places." }, 0, 1, 2, 3, 4, 5),
        new("Enemies", "boss", "Boss shuffle", new[] { "None", "Simple", "Full", "Random" },
            new[] { "Each dungeon keeps its own boss.",
                    "The game's bosses shuffled among the dungeons (Ganon's Tower's three too).",
                    "The ten bosses once each, and three of them again.",
                    "Any boss in any dungeon, the same one maybe several times." }, 0, 1, 2, 3),
        new("Enemies", "enemy", "Enemy shuffle", new[] { "None", "Shuffled", "Random" },
            new[] { "Every room and area keeps its enemies.",
                    "The enemies of the dungeons and the overworld drawn again, each in its own colors (keys, closed doors and water kept working).",
                    "Which enemies are in the rooms." }, 0, 1),
        new("Enemies", "damage", "Enemy damage", new[] { "Default", "Shuffled", "Random" },
            new[] { "Each enemy hurts as in the original game.",
                    "Each enemy hurts from nothing to 4 hearts, drawn at random; the blue and red mails still help.",
                    "Each enemy hurts from nothing to 8 hearts, drawn at random; the mails only shuffle it again." }, 0, 1, 2),
        new("Enemies", "health", "Enemy health", new[] { "Default", "Easy", "Hard", "Expert" },
            new[] { "Each enemy takes as many hits as in the original game.",
                    "Each enemy takes 1 to 3 hits.", "Each enemy takes 2 to 24 hits.", "Each enemy takes 4 to 49 hits." }, 0, 1, 2, 3),
        new("Enemies", "pots", "Pot shuffle", new[] { "Off", "On" },
            new[] { "The pots hide what they hide in the original game.",
                    "In each room, what its pots hide is mixed among them (keys and switches stay in the room)." }, 0, 1),
    };

    public static readonly Dictionary<string, int> Index = Defs.Select((d, i) => (d.Key, i)).ToDictionary(p => p.Key, p => p.i);

    /// <summary>The value of each setting, in <see cref="Defs"/>' order.</summary>
    public readonly int[] Values = new int[Defs.Length];

    public int this[string key]
    {
        get => Values[Index[key]];
        set => Values[Index[key]] = value;
    }

    public Settings Copy()
    {
        var s = new Settings();
        Array.Copy(Values, s.Values, Values.Length);
        return s;
    }

    public bool SameAs(Settings other) => Values.SequenceEqual(other.Values);

    public static Settings Base()
    {
        var s = new Settings();
        s["tower"] = 7; s["ganon"] = 7; s["pool"] = 1; s["func"] = 1; s["placement"] = 1; s["prizes"] = 1;
        return s;
    }

    private static Settings With(Action<Settings> change)
    {
        var s = Base();
        change(s);
        return s;
    }

    public static readonly (string Name, Settings Settings)[] Presets =
    {
        ("Standard", Base()),
        ("Open", With(s => s["mode"] = 1)),
        ("Quick", With(s => { s["mode"] = 1; s["goal"] = 1; s["weapons"] = 1; })),
        ("Keysanity", With(s => { s["mode"] = 1; s["ditems"] = 3; })),
        ("Retro", With(s => s["mode"] = 3)),
        ("Triforce Hunt", With(s => { s["mode"] = 1; s["goal"] = 4; })),
        ("Inverted", With(s => s["mode"] = 2)),
    };

    /// <summary>The preset these settings are, -1 for custom ones.</summary>
    public int Preset => Array.FindIndex(Presets, p => p.Settings.SameAs(this));
    public string Name => Preset >= 0 ? Presets[Preset].Name : "Custom";

    /// <summary>The settings with a value no seed is made with (<see cref="SettingDef.Made"/>); none: all of them can be played.</summary>
    public IEnumerable<SettingDef> NotMade => Defs.Where((d, i) => !d.Made[Values[i]]);

    // ---- what the settings mean to the generator ------------------------------------------------------------------
    public bool Standard => this["mode"] == 0;
    public bool Inverted => this["mode"] == 2;
    public bool Swordless => this["weapons"] == 3;

    /// <summary>Retro (alttpr's world state): the open world with the rupee bow, the universal keys and the take-any
    /// caves (Archipelago's retro_bow, small_key_shuffle universal, retro_caves).</summary>
    public bool Retro => this["mode"] == 3;
    /// <summary>Archipelago's shuffle_prizes "general" (PrizeShuffle).</summary>
    public bool ShufflePrizes => this["prizes"] == 1;
    public bool RetroBow => Retro;
    public bool UniversalKeys => Retro;
    public bool TakeAnys => Retro;
    /// <summary>Basic placement: dark rooms need the Lamp; advanced: the Fire Rod also lights their torches.</summary>
    public bool TorchLogic => this["placement"] == 1;
    public Pool Pool => Pool.All[this["pool"]];

    /// <summary>The bows' limit: with no glitches or no sword the silver bow is always there (Ganon needs it;
    /// Rom.py's 0x180098), whatever the pool.</summary>
    public int BowLimit => this["glitches"] == 0 || Swordless ? Math.Max(Pool.BowLimit, 2) : Pool.BowLimit;

    /// <summary>Whether a dungeon's item stays in its dungeon (else it is placed anywhere): maps and compasses leave
    /// from "Maps &amp; Compasses" on, small keys from "+ Small Keys", big keys with Keysanity.</summary>
    public bool StaysInDungeon(ItemInfo item) => item.Kind switch
    {
        ItemKind.Map or ItemKind.Compass => this["ditems"] == 0,
        ItemKind.SmallKey => this["ditems"] < 2,
        ItemKind.BigKey => this["ditems"] < 3,
        _ => true,
    };

    // ---- the settings' code ---------------------------------------------------------------------------------------
    // the order the settings are packed in: the ones added later first (value 0: as before them), so that the codes
    // of the seeds made before stay the same
    private static readonly string[] kAddedLater = { "prizes" };
    private static readonly int[] kPackOrder = Enumerable.Range(0, Defs.Length)
        .OrderBy(i => Array.IndexOf(kAddedLater, Defs[i].Key) is int a && a >= 0 ? a : kAddedLater.Length).ToArray();

    /// <summary>The settings packed in one number (mixed radix of the values).</summary>
    public ulong Packed
    {
        get
        {
            ulong n = 0;
            foreach (int i in kPackOrder)
                n = n * (ulong)Defs[i].Values.Length + (ulong)Values[i];
            return n;
        }
    }

    public static Settings FromPacked(ulong n)
    {
        var s = new Settings();
        foreach (int i in kPackOrder.Reverse())
        {
            ulong radix = (ulong)Defs[i].Values.Length;
            s.Values[i] = (int)(n % radix);
            n /= radix;
        }
        return n == 0 ? s : null;
    }

    /// <summary>The settings' code: their packed number as items of the code's 32 (9 of them hold every setting).</summary>
    public int[] Code
    {
        get
        {
            var code = new int[SettingsCodeLength];
            ulong n = Packed;
            for (int i = SettingsCodeLength - 1; i >= 0; i--)
            {
                code[i] = (int)(n % 32);
                n /= 32;
            }
            return code;
        }
    }

    public const int SettingsCodeLength = 9;

    public static Settings FromCode(int[] code)
    {
        if (code.Length != SettingsCodeLength)
            return null;
        ulong n = 0;
        foreach (int c in code)
            n = n * 32 + (ulong)c;
        return FromPacked(n);
    }

    public override string ToString() => string.Join(", ", Defs.Select((d, i) => $"{d.Key}={d.Values[Values[i]]}"));
}

/// <summary>
/// A seed's code: 7 items of the game among 32 (values 0-31, see <see cref="Items"/>), 32^7 = 34 billion seeds. The
/// same code with the same settings makes exactly the same seed, on every PC.
/// </summary>
internal static class SeedCode
{
    public const int Length = 7;

    /// <summary>The 32 items, in their values' order. FIXED FOR GOOD: changing it changes every code.</summary>
    public static readonly string[] Items =
    {
        "Bow", "Boomerang", "Hookshot", "Bombs", "Mushroom", "Magic Powder", "Fire Rod", "Ice Rod",
        "Bombos", "Ether", "Quake", "Lamp", "Hammer", "Shovel", "Flute", "Bug Net",
        "Book of Mudora", "Empty Bottle", "Red Potion", "Fairy", "Bee", "Cane of Somaria", "Magic Cape", "Magic Mirror",
        "Power Glove", "Pegasus Boots", "Zora's Flippers", "Cane of Byrna", "Master Sword", "Fighter's Shield",
        "Mirror Shield", "Green Mail",
    };

    public static ulong ToNumber(int[] code)
    {
        ulong n = 0;
        foreach (int c in code)
            n = n * 32 + (ulong)c;
        return n;
    }

    public static int[] Random(Random random) => Enumerable.Range(0, Length).Select(_ => random.Next(32)).ToArray();

    public static string Text(int[] code) => string.Join(" ", code.Select(c => Items[c]));
}
