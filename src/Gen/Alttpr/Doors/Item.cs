// From the entrance randomizer of A Link to the Past, MIT License, Copyright (c) 2017 LLCoolDave.
namespace Randomizer.Alttpr.Doors;

/// <summary>An item of the list: whether it opens the way, its kind, the byte (a prize: the six) that writes it, how it is said.</summary>
internal sealed record ItemPlan(bool Advancement, bool Priority, string Type, int[] Codes, string Pedestal = null, string PedestalCredit = null, string SickKid = null,
    string Zora = null, string Witch = null, string FluteBoy = null, string Hint = null);

internal sealed class Item
{
    private readonly ItemPlan _plan;

    public Item(string name)
    {
        if (!ItemPlans.All.TryGetValue(name, out _plan))
            throw new Gen.FillException("no item is called " + name);
        (Name, Advancement, Priority, Code) = (name, _plan.Advancement, _plan.Priority, _plan.Codes is [var code] ? code : 0);
    }

    /// <summary>The same item in another world.</summary>
    public Item(Item other) => (Name, _plan, Advancement, Priority, Code) = (other.Name, other._plan, other.Advancement, other.Priority, other.Code);

    public static List<Item> Of(IEnumerable<string> names) => names.Select(n => new Item(n)).ToList();

    public string Name { get; }
    public bool Advancement { get; set; }
    public bool Priority { get; set; }
    public int Code { get; set; }
    public int[] Prize => _plan.Codes;
    public ItemPlan Said => _plan;
    public string Type => _plan.Type;
    public bool IsKey => Type is "SmallKey" or "BigKey";
    public bool IsMap => Type == "Map";
    public bool IsCompass => Type == "Compass";

    public override string ToString() => Name;
}
