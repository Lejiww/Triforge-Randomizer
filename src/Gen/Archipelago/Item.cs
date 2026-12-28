// From Archipelago (worlds/alttp), MIT License, Copyright (c) 2017 LLCoolDave, 2025 Berserker66, 2022 CaitSith2, 2021 LegendaryLinux.
namespace Randomizer.Archipelago;

/// <summary>What an item is worth to the one who finds it.</summary>
[Flags]
internal enum Class { Filler = 0, Progression = 1, Useful = 2, Trap = 4, SkipBalancing = 8, Deprioritized = 16 }

/// <summary>An item of the list: what it is worth, its kind, the byte (a prize: the six) that writes it, how the texts say it.</summary>
internal sealed record ItemPlan(Thing Kind, string Name, Class Class, string Type, int[] Codes, string Pedestal = null, string PedestalCredit = null,
    string SickKid = null, string Zora = null, string Witch = null, string FluteBoy = null, string Hint = null)
{
    /// <summary>What writes it, when one byte does.</summary>
    public int? Code => Codes is [var code] ? code : null;
}

internal sealed class Item(ItemPlan plan, int player)
{
    public Item(Thing kind, int player) : this(Items.Plan(kind), player) { }

    public Thing Kind => plan.Kind;
    public string Name => plan.Name;
    public string Type => plan.Type;
    public ItemPlan Plan => plan;
    public int Player => player;
    public Class Class { get; set; } = plan.Class;

    /// <summary>None: something that was done, not an item.</summary>
    public int? Code { get; set; } = plan.Code;
    public Location Location { get; set; }
    public Dungeon Dungeon { get; set; }

    public bool Advancement => (Class & Class.Progression) != 0;
    public bool Useful => (Class & Class.Useful) != 0;
    public bool SkipsBalancing => (Class & (Class.Progression | Class.SkipBalancing)) == (Class.Progression | Class.SkipBalancing);
    public bool Deprioritized => (Class & Class.Deprioritized) != 0;
    public bool Excludable => (Class & (Class.Progression | Class.Useful)) == 0;

    /// <summary>The same item, for the same player.</summary>
    public bool Is(Item other) => other != null && Kind == other.Kind && player == other.Player;

    public override string ToString() => $"{Name} (Player {player})";
}

/// <summary>The items by their names, and the groups the players' files may name.</summary>
internal static class Items
{
    private static readonly Dictionary<string, ItemPlan> s_byName = ItemPlans.All.ToDictionary(p => p.Name);
    private static readonly ItemPlan[] s_byKind = Enum.GetValues<Thing>().Select(k => Array.Find(ItemPlans.All, p => p.Kind == k)).ToArray();

    public static readonly int Count = s_byKind.Length;

    public static ItemPlan Plan(Thing kind) => s_byKind[(int)kind];
    public static ItemPlan Plan(string name) => s_byName.TryGetValue(name, out var plan) ? plan : throw new Gen.FillException("no item is called " + name);
    public static bool TryPlan(string name, out ItemPlan plan) => s_byName.TryGetValue(name, out plan);
    public static string Name(Thing kind) => s_byKind[(int)kind].Name;

    private static Thing[] Having(string word) => ItemPlans.All.Where(p => p.Name.Contains(word)).Select(p => p.Kind).ToArray();

    public static readonly Thing[] Bottles = Having("Bottle"), Crystals = Having("Crystal"), Pendants = Having("Pendant"), Potions = Having("Potion");

    /// <summary>The items with a number in Archipelago: not the events.</summary>
    private static readonly Thing[] s_everything = ItemPlans.All.Where(p => p.Code != null).Select(p => p.Kind).ToArray();

    public static readonly Thing[] Progression = s_everything.Where(k => Plan(k).Class is Class.Progression or (Class.Progression | Class.SkipBalancing)).ToArray();

    public static readonly Dictionary<string, Thing[]> Groups = new()
    {
        ["Bows"] = [Thing.Bow, Thing.SilverArrows, Thing.SilverBow, Thing.ProgressiveBowAlt, Thing.ProgressiveBow],
        ["Gloves"] = [Thing.PowerGlove, Thing.ProgressiveGlove, Thing.TitansMitts],
        ["Medallions"] = [Thing.Ether, Thing.Bombos, Thing.Quake],
        ["Swords"] = Having("Sword"), ["Shields"] = Having("Shield"), ["Mails"] = Having("Mail"), ["Boomerangs"] = Having("Boomerang"), ["Rods"] = Having("Rod"),
        ["Canes"] = Having("Cane"), ["Upgrades"] = s_everything.Where(k => Name(k).Contains("Upgrade")).ToArray(), ["Small Keys"] = Having("Small Key"),
        ["Big Keys"] = Having("Big Key"), ["Compasses"] = Having("Compass"), ["Maps"] = Having("Map"), ["Bottles"] = Bottles, ["Potions"] = Potions,
        ["Rupees"] = Having("Rupee"), ["Clocks"] = Having("Clock"), ["Crystals"] = Crystals, ["Pendants"] = Pendants, ["Progression Items"] = Progression,
        ["Non Progression Items"] = s_everything.Except(Progression).ToArray(), ["Everything"] = s_everything,
    };
}
