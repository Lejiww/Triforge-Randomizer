using System.Text.Json;
using System.Text.Json.Nodes;

namespace Randomizer.Options;

/// <summary>
/// The values of a randomizer's settings. A value may also be drawn by the seed: "random", or among several with their
/// weights as Archipelago's files write them (<see cref="Weights"/>).
/// </summary>
internal sealed class OptionSet
{
    public IReadOnlyList<Option> Options { get; }
    private readonly Dictionary<string, int> _at;
    private readonly string[] _values;
    private readonly IReadOnlyList<(string Value, int Weight)>[] _weights;

    public OptionSet(IReadOnlyList<Option> options)
    {
        Options = options;
        _at = options.Select((o, i) => (o.Key, i)).ToDictionary(p => p.Key, p => p.i);
        _values = options.Select(o => o.Default).ToArray();
        _weights = new IReadOnlyList<(string, int)>[options.Count];
    }

    /// <summary>The settings with these values, the others at their default.</summary>
    public OptionSet(IReadOnlyList<Option> options, params (string Key, string Value)[] values) : this(options)
    {
        foreach (var (key, value) in values)
            this[key] = value;
    }

    public Option Option(string key) => _at.TryGetValue(key, out int i) ? Options[i] : null;

    public string this[string key]
    {
        get => _values[_at[key]];
        set
        {
            int i = _at[key];
            _values[i] = Options[i].Read(value) ?? throw new ArgumentException($"{key}: \"{value}\" is none of its values");
            _weights[i] = null;
        }
    }

    public int Number(string key) => int.Parse(this[key], System.Globalization.CultureInfo.InvariantCulture);
    public bool On(string key) => this[key] == "true";

    /// <summary>The values the seed draws among and their weights, null when the value is set.</summary>
    public IReadOnlyList<(string Value, int Weight)> Weights(string key) => _weights[_at[key]];

    /// <summary>The seed draws the value among these (one alone with a weight: it is that one).</summary>
    public void SetWeights(string key, IEnumerable<(string Value, int Weight)> weights)
    {
        int i = _at[key];
        var read = weights.Select(w => (Options[i].Read(w.Value) ?? throw new ArgumentException($"{key}: \"{w.Value}\" is none of its values"), w.Weight))
            .Where(w => w.Weight > 0).ToList();
        if (read.Count == 0)
            throw new ArgumentException($"{key}: no value has a weight");
        this[key] = read.OrderByDescending(w => w.Weight).First().Item1;
        if (read.Select(w => w.Item1).Distinct().Count() > 1)
            _weights[i] = read;
    }

    /// <summary>The seed draws this value when it is made.</summary>
    public bool IsDrawn(string key) => Weights(key) != null || Option(key).Draws && (this[key] == Randomizer.Options.Option.Random || this[key].StartsWith("random-"));

    /// <summary>The setting counts with the others as they are (the red clocks' time only with clocks).</summary>
    public bool Counts(string key) =>
        Option(key) is var o && (o.Unless == null || this[o.Unless] == Option(o.Unless).Default) && (o.Under == null || Counts(o.Under) && (IsDrawn(o.Under)
            || (o.When.Length > 0 ? o.When.Contains(this[o.Under]) : this[o.Under] != Option(o.Under).Default)));

    public string Show(string key) => Weights(key) is { } w ? string.Join(" / ", w.Select(v => Option(key).Show(v.Value))) : Option(key).Show(this[key]);

    public bool Same(string key, OptionSet other) =>
        this[key] == other[key] && (Weights(key) ?? Array.Empty<(string, int)>()).SequenceEqual(other.Weights(key) ?? Array.Empty<(string, int)>());

    public bool SameAs(OptionSet other) => Changes(other) == 0;

    /// <summary>How many settings differ (those that make another seed: not the kept ones, nor its name).</summary>
    public int Changes(OptionSet other) => Options.Count(o => !o.Kept && !o.Label && !Same(o.Key, other));

    /// <summary>As the seeds' files and the mod's memory keep them: every value by its key, the drawn ones with their weights.</summary>
    public JsonObject ToJson()
    {
        var o = new JsonObject();
        foreach (var option in Options)
            if (Weights(option.Key) is { } weights)
                o[option.Key] = new JsonObject(weights.Select(w => KeyValuePair.Create(w.Value, (JsonNode)w.Weight)));
            else
                o[option.Key] = this[option.Key];
        return o;
    }

    /// <summary>The settings a file keeps; a setting it does not have, or a value that is none, stays at its default.</summary>
    public static OptionSet FromJson(OptionList list, JsonElement json)
    {
        var settings = list.Default.Copy();
        if (json.ValueKind != JsonValueKind.Object)
            return settings;
        foreach (var said in json.EnumerateObject())
        {
            if (settings.Option(said.Name) is not { } option)
                continue;
            if (said.Value.ValueKind == JsonValueKind.String && option.Read(said.Value.GetString()) is { } value && Holds(option, value))
                settings[option.Key] = option.Kind == OptionKind.Text && value.Length > LongestText ? value[..LongestText] : value;
            else if (said.Value.ValueKind == JsonValueKind.Object)
            {
                var weights = said.Value.EnumerateObject().Where(w => option.Read(w.Name) != null && w.Value.ValueKind == JsonValueKind.Number)
                    .Select(w => (w.Name, w.Value.TryGetInt32(out int n) ? n : 0)).Where(w => w.Item2 > 0).ToList();
                if (weights.Count > 0)
                    settings.SetWeights(option.Key, weights);
            }
        }
        return settings;
    }

    private const int LongestText = 4000;

    // A list is kept as JSON: names or what is asked for one by one, numbers by their names, or a word when it is left to chance.
    private static bool Holds(Option option, string said)
    {
        if (option.Kind != OptionKind.List || said == option.Default)
            return true;
        try
        {
            using var list = JsonDocument.Parse(said);
            bool numbers = option.Key == "override_start_screen", byName = option.Default == "{}" || option.Key == "customizer";
            var each = numbers ? JsonValueKind.Number : NameLists.Has(option.Key) ? JsonValueKind.String : JsonValueKind.Object;
            return list.RootElement.ValueKind switch
            {
                JsonValueKind.String => option.Default.Length > 0,
                JsonValueKind.Object => byName,
                JsonValueKind.Array => !byName && list.RootElement.EnumerateArray().All(one => one.ValueKind == each && (!numbers || one.TryGetInt32(out _))),
                _ => false,
            };
        }
        catch (JsonException) { return false; }
    }

    public OptionSet Copy()
    {
        var copy = new OptionSet(Options);
        _values.CopyTo(copy._values, 0);
        _weights.CopyTo(copy._weights, 0);
        return copy;
    }
}
