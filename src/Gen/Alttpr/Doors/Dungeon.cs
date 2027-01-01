// From the entrance randomizer of A Link to the Past, MIT License, Copyright (c) 2017 LLCoolDave.
namespace Randomizer.Alttpr.Doors;

internal sealed record DungeonPlan(string Name, string Boss, string[] Regions, string BigKey, string[] SmallKeys, string[] Items);

internal sealed class Dungeon
{
    private readonly HashSet<string> _names;

    public Dungeon(DungeonPlan plan, World world)
    {
        Name = plan.Name;
        Items = Item.Of(plan.Items.Concat(world.Retro ? [] : plan.SmallKeys.Concat(world.KeysOfPots ? Pots.KeysOf(plan.Name) : [])).Concat(plan.BigKey == null ? [] : [plan.BigKey]));
        _names = Items.Select(i => i.Name).ToHashSet();
        Boss = plan.Boss;
        foreach (string region in plan.Regions)
            world.Region(region).Dungeon = this;
        if (Name is "Ganons Tower" or "Inverted Ganons Tower")
            (Bosses["bottom"], Bosses["middle"], Bosses["top"]) = ("Armos Knights", "Lanmolas", "Moldorm");
    }

    public string Name { get; }

    /// <summary>What belongs there: map and compass, small keys, big key.</summary>
    public List<Item> Items { get; }
    public string Boss { get; set; }

    /// <summary>The three met again on the way up of Ganon's tower.</summary>
    public Dictionary<string, string> Bosses { get; } = new();

    public bool Owns(Item item) => _names.Contains(item.Name);
}
