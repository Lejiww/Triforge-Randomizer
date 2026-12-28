using Randomizer.Roms;
using Triforge.Api;

namespace Randomizer;

/// <summary>
/// The end of a seed that comes from a ROM, as that ROM shows it: its own titles over the scenes, the randomizer's
/// contributors in the staff roll, then the statistics of the game played. Y held or L pressed: four times as fast. After "The End", those statistics
/// again on a screen of their own (<see cref="FinishedScreen"/>), for every seed.
/// </summary>
internal sealed class EndCredits
{
    private static readonly string[] s_changed = { "kEnding0_Offs", "kEnding0_Data", "kEnding_MapData", "kEnding_Credits_Offs", "kEnding_Credits_Text" };

    private readonly Func<SeedRecord> _seed;
    private readonly RunRecord _run;
    private Dictionary<string, byte[]> _before;   // the credits as they were before the seed's, while these are there
    private bool _fast;
    private int _end;   // frames spent on the game's last picture, since the statistics were shown the last time
    private bool _told;

    /// <param name="tell">Shows the statistics, on "The End": by itself the first time, then when a button is pressed.</param>
    public EndCredits(Func<SeedRecord> seed, RunRecord run, Action tell)
    {
        (_seed, _run) = (seed, run);
        Game.Events.Game.ModuleChanged.Subscribe(e =>
        {
            if (e.Current is not (GameModule.TriforceRoom or GameModule.Credits))
                PutBack();
            else if (_before == null && _seed()?.Credits is { } credits)
                Write(credits);
        });
        Game.Events.Frame.Ended.Subscribe(_ =>
        {
            if (_before != null && Game.World.Module == GameModule.Credits && (Game.Memory.filtered_joypad_L & 0x20) != 0)
                _fast = !_fast;
            if (_seed() == null || Game.World.Module != GameModule.Credits || Game.Memory.submodule_index != TheEnd)
            {
                (_end, _told) = (0, false);
                return;
            }
            if (++_end < Shortly || !Pressed && (_told || _end < Later))
                return;
            (_end, _told) = (0, true);
            tell();
        });
    }

    private const int TheEnd = 38, Shortly = 40, Later = 240;
    private static bool Pressed => (Game.Memory.filtered_joypad_L & 0xc0 | Game.Memory.filtered_joypad_H & 0xd0) != 0;

    private void PutBack()
    {
        if (_before == null)
            return;
        foreach (var (name, bytes) in _before)
            Game.Data.Assets.Replace(name, bytes);
        _before = null;
        (Game.Story.Credits.IsFast, Game.Story.Credits.TellsDeaths) = (null, true);
    }

    private void Write(SeedCredits credits)
    {
        var story = Game.Story.Credits;
        _before = s_changed.ToDictionary(name => name, name => Game.Data.Assets.Get(name));
        for (int scene = 0; scene < credits.Titles.Count && scene < story.SceneCount; scene++)
            story.SetCaption((CreditsScene)scene, credits.Titles[scene], credits.Names[scene]);
        story.SetStaffRoll(Lines(credits, _run.Counts, story.StaffLineCount));
        _fast = false;
        (story.IsFast, story.TellsDeaths) = (() => _fast || (Game.Memory.joypad1H_last & 0x40) != 0, false);
    }

    // ---- the lines -------------------------------------------------------------------------------------------------
    private const int Supporters = 249;
    private const int TimeColumn = 19, KillsColumn = 23, CountColumn = 26, ItemsColumn = 22;

    private static string[] Lines(SeedCredits credits, RunCounts counts, int count)
    {
        var lines = new string[count];
        foreach (string line in (credits.Archipelago ? CreditLines.Archipelago : CreditLines.Alttpr).Split('\n'))
            lines[int.Parse(line.AsSpan(0, 3))] = line[4..].TrimEnd('\r');

        void Put(int line, int column, string text)
        {
            // (a big line is 28 letters wide, from the screen's third)
            string label = lines[line][1..].TrimEnd().PadRight(28);
            lines[line] = "#" + label[..(column - 2)] + text + label[(column - 2 + text.Length)..];
        }
        void Number(int line, int column, int value) => Put(line, column, Math.Min(value, 9999).ToString().PadLeft(4));
        void Time(int line, long frames) => Put(line, TimeColumn, frames >= 100L * 216000 ? "99:59:59.59"
            : $"{frames / 216000:00}:{frames / 3600 % 60:00}:{frames / 60 % 60:00}.{frames % 60:00}");

        Time(310, counts.Sword);
        Time(313, counts.Boots);
        Time(316, counts.Flute);
        Time(319, counts.Mirror);
        for (int sword = 0; sword < 5; sword++)
            Number(327 + sword * 3, KillsColumn, counts.Bosses[sword]);
        int next = 346;
        if (credits.Archipelago)
            Total(next, KillsColumn, counts.TowerItems, credits.TowerItems);
        else
        {
            Number(next, CountColumn, counts.Damage);
            Number(next += 3, CountColumn, counts.Magic);
        }
        Number(next += 3, CountColumn, counts.Bonks);
        Number(next += 3, CountColumn, counts.SavesAndQuits);
        Number(next += 3, CountColumn, counts.Deaths);
        Number(next += 3, CountColumn, counts.Revivals);
        Time(next += 3, counts.InMenu);
        Time(next + 3, 0);   // (no lag here)
        Total(380, ItemsColumn, counts.Items, credits.Items);
        Time(383, counts.Frames);

        void Total(int line, int column, int value, int of)
        {
            string total = $"/{of}";
            lines[line] = lines[line][..(1 + column + 4 - 2)] + total.PadRight(28 - (column + 4 - 2));
            Number(line, column, value);
        }

        if (!credits.Archipelago)
            for (int i = 0; i < 3; i++)
                lines[Supporters + 2 + i * 3] = credits.Supporters.ElementAtOrDefault(i) is { Length: > 0 } name ? "#" + name : null;
        return lines;
    }
}
