namespace Randomizer.Options;

internal enum OptionKind
{
    /// <summary>One of a few named values (on and off too).</summary>
    Choice,
    /// <summary>A whole number between two others.</summary>
    Range,
    /// <summary>Items, locations... (JSON, as its randomizer writes it).</summary>
    List,
    /// <summary>Any text.</summary>
    Text,
}

/// <summary>A value of a choice: its key in its randomizer's files, its name on the screen, what it does.</summary>
internal sealed record Choice(string Key, string Name, string Help = "");

/// <summary>
/// A setting of a randomizer, as the randomizer itself declares it: the same key, the same values, the same default. The
/// screens, the files and the settings' codes are all made of these definitions; the generator reads the values by key.
/// </summary>
internal sealed class Option
{
    public string Key { get; init; }
    public string Name { get; init; }
    public string Group { get; init; }
    /// <summary>The page its group is on, where there are several.</summary>
    public string Tab { get; init; }
    public string Help { get; init; } = "";
    public OptionKind Kind { get; init; }
    public Choice[] Choices { get; init; } = Array.Empty<Choice>();
    public int Min { get; init; }
    public int Max { get; init; }
    /// <summary>How much the arrows change a number.</summary>
    public int By { get; init; } = 1;
    /// <summary>A number may also not be set ("" in the files): what is shown then, and the number the arrows go to from there.</summary>
    public string Unset { get; init; }
    public int First { get; init; }
    /// <summary>What a number counts ("%", " min"), written after it.</summary>
    public string Unit { get; init; } = "";
    public string Default { get; init; } = "";
    /// <summary>The seed may draw the value itself ("random" in Archipelago's files).</summary>
    public bool Draws { get; init; }
    /// <summary>Other words its randomizer's files use for a value: word -> key.</summary>
    public Dictionary<string, string> Aliases { get; init; } = new();
    /// <summary>The setting this one only counts under, and the values of it that make it count (none: any but its default).</summary>
    public string Under { get; init; }
    public string[] When { get; init; } = Array.Empty<string>();
    /// <summary>The setting that, once changed, takes this one's place.</summary>
    public string Unless { get; init; }
    /// <summary>It says something of the seed (its name, its notes) and changes nothing of it: in no code.</summary>
    public bool Label { get; init; }
    /// <summary>A choice may also be written another way (the bosses one places): that value as it is kept, null when it is none.</summary>
    public Func<string, string> Takes { get; init; }
    /// <summary>What a list or a text shows of itself.</summary>
    public Func<string, string> Shown { get; init; }
    /// <summary>It came after the others of its list: at its default, the codes and the seeds are those of before.</summary>
    public bool Later { get; init; }
    /// <summary>Not on the screen of the settings: read, kept and written with them (looks and sounds, set elsewhere).</summary>
    public bool Kept { get; init; }

    public const string Random = "random";

    public Choice ChoiceOf(string value) => Array.Find(Choices, c => c.Key == value);

    /// <summary>The value as this definition writes it, null when it is none of its values.</summary>
    public string Read(string said)
    {
        if (said == null)
            return null;
        if (Kind is OptionKind.List or OptionKind.Text || Unset != null && said.Length == 0)
            return said;
        string word = said.Trim().ToLowerInvariant();
        if (Draws && Ordered(word) is var drawn && IsDrawn(drawn))
            return drawn;
        if (Kind == OptionKind.Range && !Aliases.ContainsKey(word))
            return int.TryParse(word, System.Globalization.CultureInfo.InvariantCulture, out int n) && n >= Min && n <= Max ? Written(n) : null;
        return (ChoiceOf(said.Trim()) ?? ChoiceOf(word))?.Key ?? (Aliases.TryGetValue(word, out var key) ? key : Takes?.Invoke(word));
    }

    // "random-range-40-10": its numbers in their order, and without what Archipelago does not read (a sign).
    private static string Ordered(string word)
    {
        if (!word.StartsWith("random-range-") || word.Split('-') is not { Length: > 3 } parts || !int.TryParse(parts[^2], out int from) || !int.TryParse(parts[^1], out int to))
            return word;
        return $"random-range-{(parts[2] is "low" or "middle" or "high" ? parts[2] + "-" : "")}{Math.Min(from, to)}-{Math.Max(from, to)}";
    }

    /// <summary>"random", and for a number "random-low", "random-middle", "random-high", "random-range-10-40",
    /// "random-range-low-10-40"...: drawn when the seed is made.</summary>
    private bool IsDrawn(string word)
    {
        if (word == Random)
            return true;
        if (Kind != OptionKind.Range || !word.StartsWith("random-"))
            return false;
        var parts = word["random-".Length..];
        if (parts is "low" or "middle" or "high")
            return true;
        if (!parts.StartsWith("range-"))
            return false;
        parts = parts["range-".Length..];
        foreach (var part in new[] { "low-", "middle-", "high-" })
            if (parts.StartsWith(part))
                parts = parts[part.Length..];
        var m = System.Text.RegularExpressions.Regex.Match(parts, @"^(\d+)-(\d+)$");
        return m.Success && int.TryParse(m.Groups[1].Value, out int from) && int.TryParse(m.Groups[2].Value, out int to)
            && from <= to && from >= Min && to <= Max;
    }

    /// <summary>The value on the screen.</summary>
    public string Show(string value)
    {
        if (Shown != null && (Kind != OptionKind.Choice || Takes != null && value != Random && ChoiceOf(value) == null))
            return Shown(value);
        if (value.Length == 0 && Unset != null)
            return Unset;
        if (Kind == OptionKind.List)
            return value.StartsWith('"') ? "Random" : Count(value) is int n and > 0 ? n.ToString() : "None";
        if (Kind == OptionKind.Text)
            return value.Length == 0 ? "None" : value == Random ? "Random" : value;
        if (value == Random)
            return "Random";
        if (value.StartsWith("random-"))
            return "Random (" + value["random-".Length..].Replace("range-", "").Replace('-', ' ') + ")";
        return Kind == OptionKind.Range ? value + Unit : ChoiceOf(value)?.Name ?? value;
    }

    /// <summary>What the value does (a choice's own help).</summary>
    public string HelpOf(string value) => ChoiceOf(value)?.Help ?? "";

    /// <summary>How many things a list holds.</summary>
    public static int Count(string json)
    {
        try
        {
            using var doc = System.Text.Json.JsonDocument.Parse(json);
            return doc.RootElement.ValueKind switch
            {
                System.Text.Json.JsonValueKind.Array => doc.RootElement.GetArrayLength(),
                System.Text.Json.JsonValueKind.Object => doc.RootElement.EnumerateObject().Count(),
                _ => 0,
            };
        }
        catch (System.Text.Json.JsonException) { return 0; }
    }

    /// <summary>The value after (or before) this one, as the arrows change it: the ends meet for a choice, not for a number;
    /// "random" is the last of all.</summary>
    public string Next(string value, int by)
    {
        if (Kind == OptionKind.Choice)
        {
            int count = Choices.Length + (Draws ? 1 : 0);
            int at = Draws && value == Random ? Choices.Length : Array.FindIndex(Choices, c => c.Key == value);
            int next = ((at + Math.Sign(by)) % count + count) % count;
            return next == Choices.Length ? Random : Choices[next].Key;
        }
        if (Kind == OptionKind.Range)
            return Unset != null && value.Length == 0 ? by > 0 ? Written(First) : "" : Unset != null && value == Written(Min) && by < 0 ? ""
                : Written(Number(value) is int n ? (int)Math.Clamp((long)n + by, Min, Max) : Number(Default) ?? Min);
        return value;
    }

    private static string Written(int n) => n.ToString(System.Globalization.CultureInfo.InvariantCulture);
    private static int? Number(string said) => int.TryParse(said, System.Globalization.CultureInfo.InvariantCulture, out int n) ? n : null;
}
