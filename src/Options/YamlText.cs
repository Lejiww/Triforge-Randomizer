using System.Globalization;
using System.Text;

namespace Randomizer.Options;

/// <summary>Writes YAML: a value a line, what it holds under it, a little to the right.</summary>
internal static class YamlText
{
    public static void Write(StringBuilder text, YamlMap map, int right)
    {
        foreach (var (key, value) in map)
        {
            string word = Word(key);
            text.Append(' ', right).Append(word.Length > 120 ? "? " + word + "\n" + new string(' ', right) : word).Append(':');
            Under(text, value, right, right + 2);
        }
    }

    private static void Under(StringBuilder text, object value, int list, int map)
    {
        switch (value)
        {
            case YamlMap { Count: > 0 } several:
                text.Append('\n');
                Write(text, several, map);
                break;
            case List<object> { Count: > 0 } items:
                text.Append('\n');
                foreach (var item in items)
                {
                    text.Append(' ', list + 2).Append('-');
                    if (item is YamlMap { Count: > 0 } one)
                    {
                        // (its first key is on the dash's line)
                        int from = text.Length;
                        Write(text, one, list + 4);
                        text.Remove(from, list + 4).Insert(from, " ");
                    }
                    else
                        Under(text, item, list + 2, list + 4);
                }
                break;
            default:
                text.Append(' ').Append(Word(value)).Append('\n');
                break;
        }
    }

    /// <summary>One value; in quotes when it would be read as something else.</summary>
    public static string Word(object value)
    {
        switch (value)
        {
            case null: return "null";
            case bool b: return b ? "true" : "false";
            case double d: return double.IsFinite(d) ? OptionText.Said(d) is var said && said.Contains('E') ? d.ToString("0.0##################e+00", CultureInfo.InvariantCulture) : said : double.IsNaN(d) ? ".nan" : d > 0 ? ".inf" : "-.inf";
            case YamlMap: return "{}";
            case List<object>: return "[]";
            case string: break;
            default: return OptionText.Said(value);
        }
        string word = (string)value;
        if (word.Any(c => c < ' ' || c is '\u0085' or '\u2028' or '\u2029' or '\ufeff' || c >= 0x7f && c < 0xa0 || char.IsSurrogate(c)))
            return Escaped(word);
        bool plain = word.Length > 0 && word == word.Trim() && Yaml.Scalar(word) is string && !"-?:,[]{}#&*!|>'\"%@`=<".Contains(word[0]) && !word.Contains(": ") && !word.Contains(" #") && !word.EndsWith(':')
            && !(char.IsAsciiDigit(word[0]) && word.Length > 7) && !word.StartsWith("...");
        return plain ? word : "'" + word.Replace("'", "''") + "'";
    }

    private static string Escaped(string word)
    {
        var text = new StringBuilder("\"");
        foreach (var rune in word.EnumerateRunes())
            text.Append(rune.Value switch
            {
                '"' => "\\\"", '\\' => "\\\\", '\n' => "\\n", '\t' => "\\t", '\r' => "\\r",
                < ' ' or (>= 0x7f and < 0xa0) => $"\\x{rune.Value:x2}",
                0x2028 or 0x2029 or 0xfeff => $"\\u{rune.Value:x4}",
                _ => rune.ToString(),
            });
        return text.Append('"').ToString();
    }
}
