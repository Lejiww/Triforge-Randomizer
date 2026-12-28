namespace Randomizer.Options;

/// <summary>
/// Every setting of a randomizer in its order, its groups (the screen's tabs) and its presets. The order and the values
/// are part of the settings' codes: a list that changes gets another <see cref="CodeId"/>, and the one before stays to read
/// the codes already given.
/// </summary>
internal sealed class OptionList
{
    public string Id { get; init; }
    public string Name { get; init; }
    /// <summary>Whose rules these are, with their version ("Archipelago 0.6.8").</summary>
    public string Rules { get; init; }
    /// <summary>The first item of the settings' codes (1-31).</summary>
    public int CodeId { get; init; }
    /// <summary>The codes hold every value, not only what differs from the defaults.</summary>
    public bool EveryValue { get; init; }
    public Option[] Options { get; init; }
    public (string Key, string Name, OptionSet Settings)[] Presets { get; init; }
    /// <summary>The settings that tell a seed best, in the order a seed's page shows them.</summary>
    public string[] Main { get; init; }
    /// <summary>Shorter names for a page with little room (a phone, a larger text): the settings of <see cref="Main"/> whose
    /// own name is long.</summary>
    public Dictionary<string, string> Short { get; init; } = new();

    private OptionSet _default;
    public OptionSet Default => _default ??= new OptionSet(Options);

    /// <summary>The groups, in their settings' order.</summary>
    public IEnumerable<string> Groups => Options.Where(o => !o.Kept).Select(o => o.Group).Distinct();

    public IEnumerable<Option> Of(string group) => Options.Where(o => !o.Kept && o.Group == group);

    /// <summary>The preset these settings are closest to, and how many of them differ from it.</summary>
    public (string Key, string Name, OptionSet Settings, int Changes) Nearest(OptionSet settings) =>
        Presets.Select(p => (p.Key, p.Name, p.Settings, Changes: settings.Changes(p.Settings))).OrderBy(p => p.Changes).First();
}

internal static class OptionLists
{
    public static readonly OptionList Alttpr = AlttprOptions.List, Archipelago = ArchipelagoOptions.List, Triforge = TriforgeOptions.List;

    public static readonly OptionList[] All = { Alttpr, Archipelago, Triforge };
}
