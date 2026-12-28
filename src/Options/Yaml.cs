using System.Globalization;
using System.Numerics;
using System.Text;
using System.Text.RegularExpressions;

namespace Randomizer.Options;

/// <summary>A file that is no YAML, and where.</summary>
internal sealed class YamlException(string message, int line) : IOException($"line {line}: {message}");

/// <summary>What is written "key: value", in the order of the file. A key is any scalar, compared as Archipelago's language does
/// (true is 1, 7 is 7.0).</summary>
internal sealed class YamlMap : IEnumerable<(object Key, object Value)>
{
    private readonly List<(object Key, object Value)> _all = [];

    public int Count => _all.Count;
    public IEnumerable<object> Keys => _all.Select(p => p.Key);
    public IEnumerable<object> Values => _all.Select(p => p.Value);
    public bool Has(object key) => At(key) >= 0;

    /// <summary>Null when there is none (or when it is null: <see cref="Has"/> tells).</summary>
    public object this[object key]
    {
        get => At(key) is var at and >= 0 ? _all[at].Value : null;
        set
        {
            if (At(key) is var at and >= 0)
                _all[at] = (_all[at].Key, value);
            else
                _all.Add((key, value));
        }
    }

    public void Remove(object key)
    {
        if (At(key) is var at and >= 0)
            _all.RemoveAt(at);
    }

    private int At(object key) => _all.FindIndex(p => Yaml.Same(p.Key, key));

    public IEnumerator<(object Key, object Value)> GetEnumerator() => _all.GetEnumerator();
    System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => GetEnumerator();
}

/// <summary>
/// The YAML of the players' files, read as Archipelago reads it (YAML 1.1: yes, no, on and off are true and false). A value is
/// null, a bool, a long (a BigInteger past it), a double, a string, a List&lt;object&gt; or a <see cref="YamlMap"/>.
/// </summary>
internal sealed partial class Yaml
{
    private const int MostDeep = 100, MostAgain = 100_000;
    private readonly string _text;
    private readonly Dictionary<string, object> _anchors = [];
    private readonly Dictionary<object, (long Values, int Deep)> _sizes = new(ReferenceEqualityComparer.Instance);
    private int _at, _deep;
    private long _again;

    private Yaml(string text) => _text = text.TrimStart('\ufeff').Replace("\r\n", "\n").Replace('\r', '\n').Replace('\u0085', '\n').Replace("\0", "");

    /// <summary>The documents of a file ("---" between them).</summary>
    /// <exception cref="YamlException">It is not YAML.</exception>
    public static List<object> Read(string text) => new Yaml(text).Documents();

    // ---- what the values are ------------------------------------------------------------------------------------------
    /// <summary>Two values that are the same key.</summary>
    public static bool Same(object a, object b) => (Plain(a), Plain(b)) switch
    {
        (null, null) => true,
        (double x, double y) => x == y,
        (double x, BigInteger y) => x == (double)y,
        (BigInteger x, double y) => (double)x == y,
        (BigInteger x, BigInteger y) => x == y,
        (string x, string y) => x == y,
        (List<object> x, List<object> y) => x.Count == y.Count && x.Zip(y).All(p => Same(p.First, p.Second)),
        (YamlMap x, YamlMap y) => x.Count == y.Count && x.All(p => y.Has(p.Key) && Same(p.Value, y[p.Key])),
        _ => false,
    };

    private static object Plain(object o) => o switch { bool b => b ? BigInteger.One : BigInteger.Zero, long n => new BigInteger(n), _ => o };

    /// <summary>A copy that can be changed; what was the same thing in two places still is.</summary>
    public static object Copy(object o) => Copy(o, new Dictionary<object, object>(ReferenceEqualityComparer.Instance));

    private static object Copy(object o, Dictionary<object, object> done)
    {
        if (o is not (List<object> or YamlMap))
            return o;
        if (done.TryGetValue(o, out var already))
            return already;
        if (o is List<object> list)
        {
            var copy = new List<object>();
            done[o] = copy;
            copy.AddRange(list.Select(v => Copy(v, done)));
            return copy;
        }
        var map = new YamlMap();
        done[o] = map;
        foreach (var (key, value) in (YamlMap)o)
            map[key] = Copy(value, done);
        return map;
    }

    [GeneratedRegex(@"^(?:[-+]?0b[0-1_]+|[-+]?0[0-7_]+|[-+]?(?:0|[1-9][0-9_]*)|[-+]?0x[0-9a-fA-F_]+|[-+]?[1-9][0-9_]*(?::[0-5]?[0-9])+)$")]
    private static partial Regex Whole();
    [GeneratedRegex(@"^(?:[-+]?(?:[0-9][0-9_]*)\.[0-9_]*(?:[eE][-+][0-9]+)?|\.[0-9][0-9_]*(?:[eE][-+][0-9]+)?|[-+]?[0-9][0-9_]*(?::[0-5]?[0-9])+\.[0-9_]*|[-+]?\.(?:inf|Inf|INF)|\.(?:nan|NaN|NAN))$")]
    private static partial Regex Fraction();

    /// <summary>What a word without quotes is.</summary>
    public static object Scalar(string word)
    {
        switch (word)
        {
            case "" or "~" or "null" or "Null" or "NULL": return null;
            case "yes" or "Yes" or "YES" or "true" or "True" or "TRUE" or "on" or "On" or "ON": return true;
            case "no" or "No" or "NO" or "false" or "False" or "FALSE" or "off" or "Off" or "OFF": return false;
        }
        if (!(char.IsAsciiDigit(word[0]) || word[0] is '-' or '+' or '.'))
            return word;
        if (Whole().IsMatch(word))
        {
            string digits = word.Replace("_", "");
            bool less = digits[0] == '-';
            digits = digits.TrimStart('-', '+');
            BigInteger n = digits.StartsWith("0b") ? Of(digits[2..], 2) : digits.StartsWith("0x") ? Of(digits[2..], 16) : digits.Contains(':') ? digits.Split(':').Aggregate(BigInteger.Zero, (sum, part) => sum * 60 + Of(part, 10))
                : digits.Length > 1 && digits[0] == '0' ? Of(digits, 8) : Of(digits, 10);
            n = less ? -n : n;
            return n >= long.MinValue && n <= long.MaxValue ? (object)(long)n : n;
        }
        if (Fraction().IsMatch(word))
        {
            string digits = word.Replace("_", "").ToLowerInvariant();
            int sign = digits[0] == '-' ? -1 : 1;
            digits = digits.TrimStart('-', '+');
            return digits == ".inf" ? sign * double.PositiveInfinity : digits == ".nan" ? double.NaN
                : sign * digits.Split(':').Aggregate(0.0, (sum, part) => sum * 60 + double.Parse(part, NumberStyles.Float, CultureInfo.InvariantCulture));
        }
        return word;

        static BigInteger Of(string digits, int by) => digits.Aggregate(BigInteger.Zero, (sum, c) => sum * by + Convert.ToInt32(c.ToString(), 16));
    }

    // ---- moving in the text -------------------------------------------------------------------------------------------
    private char Now => _at < _text.Length ? _text[_at] : '\0';
    private char Next(int by = 1) => _at + by < _text.Length ? _text[_at + by] : '\0';
    private int Column => _at - (_at == 0 ? 0 : _text.LastIndexOf('\n', _at - 1) + 1);
    private static bool Blank(char c) => c is ' ' or '\t' or '\n' or '\0';
    private YamlException Wrong(string what, int? at = null) => new(what, _text.AsSpan(0, Math.Min(at ?? _at, _text.Length)).Count('\n') + 1);

    // (a line that starts or ends a document)
    private bool AtMark(int at) => (at == 0 || _text[at - 1] == '\n') && string.CompareOrdinal(_text, at, "---", 0, 3) is var start && string.CompareOrdinal(_text, at, "...", 0, 3) is var end
        && (start == 0 || end == 0) && (at + 3 >= _text.Length || Blank(_text[at + 3]));

    // to the next thing written, past blanks, ends of lines and comments; true when a line ended
    private bool Skip()
    {
        bool line = _at == 0;
        while (_at < _text.Length)
            if (Now is ' ' or '\t')
                _at++;
            else if (Now == '\n')
                (_at, line) = (_at + 1, true);
            else if (Now == '#')
                _at = _text.IndexOf('\n', _at) is var end and >= 0 ? end : _text.Length;
            else
                break;
        return line;
    }

    private List<object> Documents()
    {
        var documents = new List<object>();
        while (true)
        {
            bool given = false;
            Skip();
            while (_at < _text.Length && Now == '%' && Column == 0)   // (what a document says of itself)
            {
                _at = _text.IndexOf('\n', _at) is var end and >= 0 ? end : _text.Length;
                Skip();
            }
            while (_at < _text.Length && AtMark(_at))
            {
                if (given)
                    documents.Add(null);
                given = Now == '-';
                _at += 3;
                Skip();
            }
            if (_at >= _text.Length)
            {
                if (given)
                    documents.Add(null);
                return documents;
            }
            _anchors.Clear();
            documents.Add(Block(-1, true));
            Skip();
            if (_at < _text.Length && !AtMark(_at))
                throw Wrong("this is not in line with what is above");
        }
    }

    // ---- blocks: what the spaces before each line say -----------------------------------------------------------------
    /// <summary>What is written from here, more to the right than <paramref name="under"/>.</summary>
    /// <param name="line">It is on a line of its own, or after a dash: a list or a map may start here.</param>
    /// <param name="key">It is a key's value: a list may start right under the key.</param>
    private object Block(int under, bool line, bool key = false)
    {
        if (++_deep > MostDeep)
            throw Wrong("too many things in one another");
        try
        {
            line |= Skip();
            if (Ends())
                return null;
            int start = _at;
            var (anchor, tag) = Properties();
            if (anchor != null || tag != null)
            {
                bool newLine = Skip();
                if (newLine && Ends())
                    return Named(anchor, Tagged(tag, null, "", false));
                if (!newLine && line && Now is not ('|' or '>') && KeyEnds())   // (they are the first key's)
                {
                    _at = start;
                    return Map(Column);
                }
                line |= newLine;
            }
            if (Now == '-' && Blank(Next()))
                return line ? Named(anchor, Tagged(tag, List(Column))) : throw Wrong("a list must start on its own line");
            if (Now == '?' && Blank(Next()))
                return line ? Named(anchor, Tagged(tag, Map(Column))) : throw Wrong("a key must start on its own line");
            if (Now is '|' or '>')
                return Named(anchor, Tagged(tag, null, Lines(under), true));
            if (KeyEnds())
                return line ? Named(anchor, Tagged(tag, Map(Column))) : throw Wrong("two keys on one line");
            return Named(anchor, Node(under, tag));

            bool Ends() => _at >= _text.Length || AtMark(_at) || Column <= under && !(key && Column == under && line && Now == '-' && Blank(Next()));
        }
        finally
        {
            _deep--;
        }
    }

    private object Named(string anchor, object value)
    {
        if (anchor != null)
            _anchors[anchor] = value;
        return value;
    }

    // What a "*name" stands for is written whole again where the settings are kept: a few lines could make more than a memory holds.
    private object Again(object known)
    {
        var (values, deep) = Size(known);
        return _deep + deep > MostDeep || (_again += values) > MostAgain ? throw Wrong("too many things said again with \"*\"") : known;
    }

    private (long Values, int Deep) Size(object value)
    {
        var inside = value switch { YamlMap map => map.Values, List<object> list => list, _ => null };
        if (inside == null)
            return (1, 0);
        if (_sizes.TryGetValue(value, out var known))
            return known;
        var each = inside.Select(Size).ToList();
        return _sizes[value] = (1 + each.Sum(s => s.Values), 1 + each.Select(s => s.Deep).DefaultIfEmpty().Max());
    }

    private (string Anchor, string Tag) Properties()
    {
        string anchor = null, tag = null;
        while (true)
            if (Now == '&' && anchor == null)
                anchor = Word()[1..];
            else if (Now == '!' && tag == null)
                tag = Word();
            else
                return (anchor, tag);

        string Word()
        {
            int from = _at;
            while (!Blank(Now) && !(Now is ',' or '[' or ']' or '{' or '}'))
                _at++;
            string word = _text[from.._at];
            while (Now is ' ' or '\t')
                _at++;
            return word;
        }
    }

    // What the file says a value is ("!!str"): a word, or a list or a map.
    private object Tagged(string tag, object read, string word = null, bool quoted = false)
    {
        switch (tag)
        {
            case null:
                return word == null ? read : quoted ? word : Scalar(word);
            case "!" or "!!str":
                return word ?? throw Wrong($"{tag} is for a word");
            case "!!set" when read is YamlMap set:
                return set.Keys.ToList();
            case "!!seq" when read is List<object>: case "!!map" when read is YamlMap:
                return read;
            case "!!null":
                return null;
            case "!!bool" when word != null && Scalar(word.ToLowerInvariant()) is bool b:
                return b;
            case "!!int" when word != null && Scalar(word) is long or BigInteger:
                return Scalar(word);
            case "!!float" when word != null && (double.TryParse(word, NumberStyles.Float, CultureInfo.InvariantCulture, out double d) || Scalar(word) is double f && (d = f) == f):
                return d;
        }
        throw Wrong($"{tag} is not known");
    }

    private List<object> List(int column)
    {
        var list = new List<object>();
        while (true)
        {
            Skip();
            if (_at >= _text.Length || AtMark(_at) || Column < column || Column == column && !(Now == '-' && Blank(Next())))
                return list;
            if (Column > column)
                throw Wrong("this is not in line with what is above");
            _at++;
            list.Add(Block(column, true));
        }
    }

    private YamlMap Map(int column)
    {
        var map = new YamlMap();
        while (true)
        {
            Skip();
            if (_at >= _text.Length || AtMark(_at) || Column < column)
                return map;
            if (Column > column)
                throw Wrong("this is not in line with what is above");
            int start = _at;
            object key;
            bool own = Now == '?' && Blank(Next());   // ("? key" on its own line, then ": value")
            if (own)
            {
                _at++;
                key = Block(column, true);
                Skip();
                if (_at >= _text.Length || Column != column || Now != ':' || !Blank(Next()))
                {
                    Add(map, key, null, start);
                    continue;
                }
            }
            else
            {
                if (Now == '-' && Blank(Next()))
                    return map;   // (a list's next item, the map being in the one before)
                var (anchor, tag) = Properties();
                if (!KeyEnds())
                    throw Wrong("a key and \":\" are expected here");
                key = Named(anchor, Node(-1, tag, true));
                while (Now is ' ' or '\t')
                    _at++;
            }
            _at++;   // (the ":")
            Add(map, key, Block(column, own, true), start);
        }
    }

    private void Add(YamlMap map, object key, object value, int at)
    {
        if (key is List<object> or YamlMap)
            throw Wrong("a list can not be a key", at);
        if (map.Has(key) || key is string word && (word.StartsWith('+') && map.Has(word[1..]) || map.Has("+" + word)))
            throw Wrong($"\"{OptionText.Said(key)}\" is there twice", at);
        map[key] = value;
    }

    // Whether what is written from here, on this line alone, ends with the ":" that makes it a key.
    private bool KeyEnds()
    {
        int from = _at;
        try
        {
            int line = _text.IndexOf('\n', _at) is var end and >= 0 ? end : _text.Length;
            if (Now is '"' or '\'')
                Quoted();
            else if (Now is '[' or '{')
                Flow();
            else if (Now == '*')
                Properties(true);
            else if (Starts(false))
                Words(false, true);
            else
                return false;
            if (_at > line)
                return false;
            while (Now is ' ' or '\t')
                _at++;
            return Now == ':' && Blank(Next());
        }
        catch (YamlException)
        {
            return false;   // (said when it is read)
        }
        finally
        {
            _at = from;
        }
    }

    private void Properties(bool alias)
    {
        while (alias && !Blank(Now) && !(Now is ',' or '[' or ']' or '{' or '}'))
            _at++;
    }

    // ---- what is on one line, or between brackets ---------------------------------------------------------------------
    private object Node(int under, string tag, bool key = false, bool flow = false)
    {
        switch (Now)
        {
            case '*':
                int from = ++_at;
                Properties(true);
                return _anchors.TryGetValue(_text[from.._at], out var known) ? Again(known) : throw Wrong($"\"*{_text[from.._at]}\" is nowhere above");
            case '"' or '\'':
                return Tagged(tag, null, Quoted(), true);
            case '[' or '{':
                return Tagged(tag, Flow());
        }
        if (!Starts(flow))
            throw Wrong($"a value can not start with {Now}");
        string word = Words(flow, key, under);
        if (key && word == "<<")
            throw Wrong("\"<<\" is not known");
        return Tagged(tag, null, word);
    }

    private bool Starts(bool flow) => !Blank(Now) && (!"-?:,[]{}#&*!|>'\"%@`".Contains(Now) || !Blank(Next()) && (Now == '-' || !flow && Now is '?' or ':'));

    // Words without quotes; on the next lines too, for as long as those are more to the right.
    private string Words(bool flow, bool oneLine = false, int under = -1)
    {
        var words = new StringBuilder();
        string between = "";
        while (Now != '#' || between.Length == 0)
        {
            int from = _at;
            while (!Blank(Now) && !(Now == ':' && (Blank(Next()) || flow && Next() is ',' or '[' or ']' or '{' or '}')) && !(flow && Now is ',' or '[' or ']' or '{' or '}'))
                _at++;
            if (_at == from)
                break;
            words.Append(between).Append(_text, from, _at - from);
            int end = _at;
            while (Now is ' ' or '\t')
                _at++;
            between = _text[end.._at];
            if (Now == '\n' && !oneLine)
            {
                int breaks = 0;
                while (Now is '\n' or ' ')
                {
                    breaks += Now == '\n' ? 1 : 0;
                    _at++;
                }
                between = breaks == 1 ? " " : new string('\n', breaks - 1);
                if (_at >= _text.Length || AtMark(_at) || Now == '#' || !flow && Column <= under)
                {
                    _at = end;
                    break;
                }
            }
            if (between.Length == 0)
            {
                _at = end;
                break;
            }
        }
        if (!oneLine && !flow && Now == ':' && Blank(Next()))
            throw Wrong("a key must be on one line of its own");
        return words.ToString();
    }

    private string Quoted()
    {
        int start = _at;
        char quote = Now;
        var words = new StringBuilder();
        _at++;
        while (true)
        {
            if (_at >= _text.Length)
                throw Wrong("the quotes are not closed", start);
            char c = Now;
            if (c == quote)
            {
                _at++;
                if (quote != '\'' || Now != '\'')
                    return words.ToString();
                words.Append('\'');
                _at++;
            }
            else if (c == '\\' && quote == '"')
            {
                _at++;
                Escaped(words);
            }
            else if (c is ' ' or '\t' or '\n')
            {
                int from = _at;
                while (Now is ' ' or '\t')
                    _at++;
                if (Now == '\n')
                {
                    int breaks = Breaks();
                    words.Append(breaks == 1 ? " " : new string('\n', breaks - 1));
                }
                else
                    words.Append(_text, from, _at - from);
            }
            else
            {
                words.Append(c);
                _at++;
            }
        }
    }

    // the ends of lines from here, and the spaces the next ones start with
    private int Breaks()
    {
        int breaks = 0;
        while (Now is ' ' or '\t' or '\n')
        {
            breaks += Now == '\n' ? 1 : 0;
            _at++;
            if (AtMark(_at))
                throw Wrong("the quotes are not closed");
        }
        return breaks;
    }

    private void Escaped(StringBuilder words)
    {
        char c = Now;
        _at++;
        int hex = c switch { 'x' => 2, 'u' => 4, 'U' => 8, _ => 0 };
        if (hex > 0)
        {
            if (_at + hex > _text.Length || !uint.TryParse(_text.AsSpan(_at, hex), NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out uint code) || code > 0x10ffff)
                throw Wrong("a character's number is expected after the backslash");
            _at += hex;
            words.Append(code is >= 0xd800 and < 0xe000 or < 0x10000 ? ((char)code).ToString() : char.ConvertFromUtf32((int)code));
            return;
        }
        if (c == '\n')
        {
            int from = _at;
            while (Now is ' ' or '\t' or '\n')
                _at++;
            words.Append('\n', _text.AsSpan(from, _at - from).Count('\n'));
            return;
        }
        int known = "0abt\tnvfre \"/\\N_LP".IndexOf(c);
        if (known < 0)
            throw Wrong($"\\{c} is no character");
        words.Append("\0\a\b\t\t\n\v\f\r\u001b \"/\\\u0085\u00a0\u2028\u2029"[known]);
    }

    // [a, b] and {a: 1, b: 2}, on as many lines as they take.
    private object Flow()
    {
        int start = _at;
        char close = Now == '[' ? ']' : '}';
        var (list, map) = (new List<object>(), new YamlMap());
        if (++_deep > MostDeep)
            throw Wrong("too many things in one another");
        _at++;
        while (true)
        {
            SkipIn();
            if (Now == close)
            {
                _at++;
                _deep--;
                return close == ']' ? list : map;
            }
            int from = _at;
            bool asked = Now == '?';
            if (asked)
            {
                _at++;
                SkipIn();
            }
            int first = _at;
            object key = Now == ':' ? null : Value(), value = null;
            int last = _at;
            SkipIn();
            bool pair = Now == ':';
            if (pair && !asked && _text.AsSpan(first, last - first).Contains('\n'))
                throw Wrong("a key must be on one line", first);
            if (pair)
            {
                _at++;
                SkipIn();
                value = Now is ',' || Now == close ? null : Value();
                SkipIn();
            }
            if (close == '}')
                Add(map, key, value, from);
            else if (pair || asked)
            {
                var one = new YamlMap();
                Add(one, key, value, from);
                list.Add(one);
            }
            else
                list.Add(key);
            if (Now == ',')
                _at++;
            else if (Now != close)
                throw Wrong($"\"{close}\" or a comma is expected here");
        }

        void SkipIn()
        {
            Skip();
            if (_at >= _text.Length || AtMark(_at))
                throw Wrong($"\"{close}\" is missing", start);
        }

        object Value()
        {
            var (anchor, tag) = Properties();
            SkipIn();
            return Named(anchor, (anchor ?? tag) != null && (Now is ',' or ':' || Now == close) ? Tagged(tag, null, "") : Node(-1, tag, false, true));
        }
    }

    // "|" keeps the lines as they are, ">" makes one of them.
    private string Lines(int under)
    {
        bool folded = Now == '>';
        bool? keep = null;
        int? by = null;
        _at++;
        for (; !Blank(Now); _at++)
            if (Now is '+' or '-' && keep == null)
                keep = Now == '+';
            else if (Now is >= '1' and <= '9' && by == null)
                by = Now - '0';
            else
                throw Wrong("nothing else can be written after | or >");
        while (Now is ' ' or '\t')
            _at++;
        if (Now == '#')
            _at = _text.IndexOf('\n', _at) is var end and >= 0 ? end : _text.Length;
        if (Now is not ('\n' or '\0'))
            throw Wrong("the text starts on the next line");
        if (_at < _text.Length)
            _at++;
        int least = Math.Max(under + 1, 1), column;
        string breaks;
        if (by is { } more)
            breaks = Empty(column = least + more - 1);
        else
        {
            int most = 0, count = 0;
            for (; Now is ' ' or '\n'; _at++)
                if (Now == '\n')
                    count++;
                else
                    most = Math.Max(most, Column + 1);
            breaks = new string('\n', count);
            column = Math.Max(least, most);
        }
        var lines = new StringBuilder();
        string last = "";
        while (_at < _text.Length && Column == column)
        {
            lines.Append(breaks);
            bool word = Now is not (' ' or '\t');
            int end = _text.IndexOf('\n', _at) is var found and >= 0 ? found : _text.Length;
            lines.Append(_text, _at, end - _at);
            last = end < _text.Length ? "\n" : "";
            _at = Math.Min(end + 1, _text.Length);
            breaks = Empty(column);
            if (_at >= _text.Length || Column != column)
                break;
            if (!folded || !word || Now is ' ' or '\t' || last.Length == 0)
                lines.Append(last);
            else if (breaks.Length == 0)
                lines.Append(' ');
        }
        if (keep != false)
            lines.Append(last);
        if (keep == true)
            lines.Append(breaks);
        return lines.ToString();

        string Empty(int to)
        {
            int count = 0;
            while (true)
            {
                while (Now == ' ' && Column < to)
                    _at++;
                if (Now != '\n')
                    return new string('\n', count);
                count++;
                _at++;
            }
        }
    }
}
