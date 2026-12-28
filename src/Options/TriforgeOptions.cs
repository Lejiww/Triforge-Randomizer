using Randomizer.Gen;

namespace Randomizer.Options;

/// <summary>
/// The settings of the mod's own generator (<see cref="Settings"/>), told as the two randomizers' are: the codes players gave
/// still make the same seeds, and its seeds show their settings as the others do. Each value's key is its place in that
/// generator's list; its codes are its own (9 items, the first one 0).
/// </summary>
internal static class TriforgeOptions
{
    private static readonly Option[] kOptions = Settings.Defs.Select(d => new Option
    {
        Group = d.Group, Key = d.Key, Name = d.Label, Kind = OptionKind.Choice, Default = Settings.Base()[d.Key].ToString(),
        Help = d.Help.Length == 1 ? d.Help[0] : "",
        Choices = d.Values.Select((v, i) => (v, i)).Where(v => d.Made[v.i])
            .Select(v => new Choice(v.i.ToString(), v.v, d.Help.Length == 1 ? "" : d.Help[v.i])).ToArray(),
    }).ToArray();

    public static readonly OptionList List = new()
    {
        Id = "triforge", Name = "Triforge", Rules = "Triforge", CodeId = 0, Options = kOptions,
        Main = new[] { "mode", "goal", "tower", "ganon", "ditems", "placement", "weapons", "pool", "func", "entrances", "boss", "enemy" },
        Short = new()
        {
            ["mode"] = "World", ["tower"] = "Tower", ["ganon"] = "Ganon", ["ditems"] = "Dungeons", ["placement"] = "Placement",
            ["pool"] = "Items", ["func"] = "Effects", ["entrances"] = "Entrances", ["boss"] = "Bosses", ["enemy"] = "Enemies",
        },
        Presets = Settings.Presets.Where(p => !p.Settings.NotMade.Any()).Select(p => (p.Name.ToLowerInvariant(), p.Name, Of(p.Settings))).ToArray(),
    };

    /// <summary>The settings told as the others, null when a value of them was never made.</summary>
    public static OptionSet Of(Settings settings)
    {
        if (settings == null || settings.NotMade.Any())
            return null;
        return new OptionSet(kOptions, Settings.Defs.Select((d, i) => (d.Key, settings.Values[i].ToString())).ToArray());
    }

    public static Settings Back(OptionSet settings)
    {
        var back = new Settings();
        foreach (var d in Settings.Defs)
            back[d.Key] = settings.Number(d.Key);
        return back;
    }
}
