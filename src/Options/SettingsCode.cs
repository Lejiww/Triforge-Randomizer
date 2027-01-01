using System.Globalization;
using System.Numerics;

namespace Randomizer.Options;

/// <summary>
/// The settings as items of the seed code (values 0-31, <see cref="Gen.SeedCode.Items"/>): the first says which list of
/// settings they are of (never 0: the codes of the mod's own generator all start with it), the last one checks the
/// others, what is between is a number. Two ways to make that number: every value one after the other for a short list
/// (always the same length), else only what differs from the defaults.
/// </summary>
internal static class SettingsCode
{
    /// <summary>The code, null when the settings do not fit in one (lists, texts, weights: they go in a file).</summary>
    public static int[] Of(OptionList list, OptionSet settings)
    {
        if (list == OptionLists.Triforge)
            return TriforgeOptions.Back(settings).Code;
        BigInteger n = BigInteger.Zero;
        foreach (int i in Order(list))
        {
            var option = list.Options[i];
            if (option.Kept || option.Label)
                continue;
            bool same = settings.Same(option.Key, list.Default);
            if (same && !list.EveryValue)
                continue;
            if (settings.Weights(option.Key) != null || Place(option, settings[option.Key]) is not int place)
            {
                if (same)
                    continue;
                return null;
            }
            n = n * Places(option) + place;
            if (!list.EveryValue)
                n = n * (list.Options.Length + 1) + i + 1;
        }
        var items = new List<int>();
        for (; n > 0; n >>= 5)
            items.Insert(0, (int)(n & 31));
        while (items.Count < (list.EveryValue ? LengthOf(list) : 0))
            items.Insert(0, 0);
        items.Insert(0, list.CodeId);
        items.Add(Check(items));
        return items.ToArray();
    }

    /// <summary>The settings of a code, null when it is none (a wrong item: the last one tells).</summary>
    public static (OptionList List, OptionSet Settings)? Read(IReadOnlyList<int> code)
    {
        if (code.Count == Gen.Settings.SettingsCodeLength && code[0] == 0)
            return TriforgeOptions.Of(Gen.Settings.FromCode(code.ToArray())) is { } older ? (OptionLists.Triforge, older) : null;
        if (code.Count < 2 || code.Any(c => c is < 0 or > 31) || code[^1] != Check(code.Take(code.Count - 1)))
            return null;
        if (Array.Find(OptionLists.All, l => l.CodeId == code[0]) is not { CodeId: > 0 } list || list.EveryValue && code.Count != LengthOf(list) + 2)
            return null;
        BigInteger n = BigInteger.Zero;
        foreach (int c in code.Skip(1).Take(code.Count - 2))
            n = n * 32 + c;
        var settings = list.Default.Copy();
        var order = Order(list);
        for (int i = list.Options.Length - 1; list.EveryValue ? i >= 0 : n > 0; i--)
        {
            int at = order[i];
            if (!list.EveryValue)
            {
                at = (int)(n % (list.Options.Length + 1)) - 1;
                n /= list.Options.Length + 1;
                if (at < 0 || at > i)
                    return null;   // (each setting once, in their order)
                i = at;
            }
            var option = list.Options[at];
            if (option.Kept || option.Label || Places(option) == 0)
                continue;
            settings[option.Key] = At(option, (int)(n % Places(option)));
            n /= Places(option);
        }
        return n.IsZero ? (list, settings) : null;
    }

    /// <summary>How many items the codes of these settings have, null when it depends on what they change.</summary>
    public static int? Length(OptionList list) => list == OptionLists.Triforge ? Gen.Settings.SettingsCodeLength : list.EveryValue ? LengthOf(list) + 2 : null;

    // those that came later first: at their defaults they count for nothing, and the codes of before are the same
    private static int[] Order(OptionList list) => [.. Enumerable.Range(0, list.Options.Length).OrderBy(i => !list.EveryValue || !list.Options[i].Later)];

    private static int LengthOf(OptionList list)
    {
        BigInteger most = BigInteger.One;
        foreach (var o in list.Options.Where(o => !o.Kept && !o.Label && Places(o) > 0))
            most *= Places(o);
        int items = 0;
        for (most -= 1; most > 0; most >>= 5)
            items++;
        return items;
    }

    // how many values a setting has in a code, and which one is where ("random" the last)
    private static int Places(Option o) => (o.Kind == OptionKind.Range ? o.Max - o.Min + 1 : o.Choices.Length) + (o.Draws ? 1 : 0);

    private static int? Place(Option o, string value) =>
        o.Kind is OptionKind.List or OptionKind.Text ? null
        : value == Option.Random && o.Draws ? Places(o) - 1
        : o.Kind == OptionKind.Range ? int.TryParse(value, CultureInfo.InvariantCulture, out int n) ? n - o.Min : null
        : Array.FindIndex(o.Choices, c => c.Key == value) is int i and >= 0 ? i : null;

    private static string At(Option o, int place) =>
        o.Draws && place == Places(o) - 1 ? Option.Random : o.Kind == OptionKind.Range ? (o.Min + place).ToString(CultureInfo.InvariantCulture) : o.Choices[place].Key;

    // one item wrong is always seen: each counts with an odd number
    private static int Check(IEnumerable<int> items) => items.Select((c, i) => (2 * i + 1) * c).Sum() % 32;
}
