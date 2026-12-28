using System.Globalization;

namespace Randomizer.Options;

/// <summary>The values of a player's file said in words, as Archipelago's language says them.</summary>
internal static class OptionText
{
    public static string Said(object value) => value switch
    {
        null => "None",
        List<object> => "a list",
        YamlMap => "several values",
        bool b => b ? "True" : "False",
        double d => double.IsInfinity(d) ? d > 0 ? "inf" : "-inf" : double.IsNaN(d) ? "nan" : d == Math.Floor(d) && Math.Abs(d) < 1e16 ? d.ToString("F1", CultureInfo.InvariantCulture) : d.ToString("R", CultureInfo.InvariantCulture),
        IFormattable n => n.ToString(null, CultureInfo.InvariantCulture),
        _ => value.ToString(),
    };
}
