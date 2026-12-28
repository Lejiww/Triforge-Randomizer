// Ported from the generator of alttpr.com (sporchia/alttp_vt_randomizer), MIT License, Copyright (c) 2016 sporchia.
namespace Randomizer.Alttpr;

/// <summary>The end's scenes: what is written under each.</summary>
/// <param name="archipelagos">Written with Archipelago's own signs: its ROM draws more of the large ones.</param>
internal sealed class CreditsRoll(bool archipelagos = false)
{
    private enum Size { Small, SmallAlt, Large }

    private sealed class Line(Size size, int x, int y, string text)
    {
        public readonly Size Size = size;
        public readonly int Y = y;
        public int X = x;
        public string Text = text;
    }

    private readonly (string Scene, Line[] Lines)[] _scenes =
    [
        ("castle", [new(Size.Small, 5, 19, "The return of the King"), new(Size.Large, 9, 23, "Hyrule Castle")]),
        ("sanctuary", [new(Size.Small, 8, 19, "The loyal priest"), new(Size.Large, 11, 23, "Sanctuary")]),
        ("kakariko", [new(Size.Small, 4, 19, "Sahasralah's Homecoming"), new(Size.Large, 9, 23, "Kakariko Town")]),
        ("desert", [new(Size.Small, 4, 19, "vultures rule the desert"), new(Size.Large, 9, 23, "Desert Palace")]),
        ("hera", [new(Size.Small, 4, 19, "the bully makes a friend"), new(Size.Large, 9, 23, "Mountain Tower")]),
        ("house", [new(Size.Small, 6, 19, "your uncle recovers"), new(Size.Large, 11, 23, "Your House")]),
        ("zora", [new(Size.Small, 6, 19, "finger webs for sale"), new(Size.Large, 8, 23, "Zora's Waterfall")]),
        ("witch", [new(Size.Small, 4, 19, "the witch and assistant"), new(Size.Large, 11, 23, "Magic Shop")]),
        ("lumberjacks", [new(Size.Small, 8, 19, "twin lumberjacks"), new(Size.Large, 9, 23, "Woodsmen's Hut")]),
        ("grove", [new(Size.Small, 4, 19, "ocarina boy plays again"), new(Size.Large, 9, 23, "Haunted Grove")]),
        ("well", [new(Size.Small, 4, 19, "venus, queen of faeries"), new(Size.Large, 10, 23, "Wishing Well")]),
        ("smithy", [new(Size.Small, 4, 19, "the dwarven swordsmiths"), new(Size.Large, 12, 23, "Smithery")]),
        ("kakariko2", [new(Size.Small, 6, 19, "the bug-catching kid"), new(Size.Large, 9, 23, "Kakariko Town")]),
        ("bridge", [new(Size.Small, 8, 19, "the lost old man"), new(Size.Large, 9, 23, "Death Mountain")]),
        ("woods", [new(Size.Small, 8, 19, "the forest thief"), new(Size.Large, 11, 23, "Lost Woods")]),
        ("pedestal", [new(Size.Small, 6, 19, "and the master sword"), new(Size.SmallAlt, 8, 21, "sleeps again..."), new(Size.Large, 12, 23, "Forever!")]),
    ];

    /// <summary>The small line of a scene, in the middle.</summary>
    public string this[string scene]
    {
        set
        {
            var line = Array.Find(_scenes, s => s.Scene == scene).Lines?[0];
            if (line != null)
                (line.Text, line.X) = (value.Length > 32 ? value[..32] : value, Math.Max(0, (32 - value.Length) / 2));
        }
    }

    public (int[] Pointers, List<int> Data) Bytes()
    {
        var pointers = new List<int>();
        var data = new List<int>();
        foreach (var (_, lines) in _scenes)
        {
            pointers.Add(data.Count);
            foreach (var line in lines)
                switch (line.Size)
                {
                    case Size.Small:
                        Put(line.X, line.Y, line.Text, Small);
                        // (its apostrophes and its commas are half a line up and down)
                        Marks('\'', ',', -1);
                        Marks(',', '\'', 1);
                        void Marks(char mark, char drawn, int down)
                        {
                            int first = line.Text.IndexOf(mark), last = line.Text.LastIndexOf(mark);
                            if (first >= 0)
                                Put(line.X + first, line.Y + down, string.Concat(line.Text[first..(last + 1)].Select(c => c == mark ? drawn : ' ')), Small);
                        }
                        break;
                    case Size.SmallAlt: Put(line.X, line.Y, line.Text, c => c is >= 'a' and <= 'z' ? c - 0x29 : c == '.' ? 0x52 : 0x9f); break;
                    case Size.Large:
                        Put(line.X, line.Y, line.Text, c => c is >= 'a' and <= 'z' ? c - 0x04 : c switch { '\'' => archipelagos ? 0x77 : 0xd9, '!' => archipelagos ? 0x78 : 0xe5, '_' => 0xde, _ => 0x9f });
                        Put(line.X, line.Y + 1, line.Text, c => c is >= 'a' and <= 'z' ? c + 0x22 : c switch { '\'' => archipelagos ? 0x9d : 0xec, '!' => archipelagos ? 0x9e : 0xf8, '_' => 0xf1, _ => 0x9f });
                        break;
                }
        }
        pointers.Add(data.Count);
        return (pointers.ToArray(), data);

        void Put(int x, int y, string text, Func<char, int> letter)
        {
            int at = 0x6000 | y >> 5 << 11 | (y & 0x1f) << 5 | x >> 5 << 10 | x & 0x1f, length = text.Length * 2 - 1;
            data.AddRange([at >> 8, at & 0xff, length >> 8, length & 0xff]);
            foreach (char c in text)
                data.Add(letter(c is >= 'A' and <= 'Z' ? (char)(c | 0x20) : c));
        }
    }

    private static int Small(char c) => c is >= 'a' and <= 'z' ? c - 0x47 : c switch { ',' => 0x34, '.' => 0x37, '-' => 0x36, '\'' => 0x35, _ => 0x9f };
}
