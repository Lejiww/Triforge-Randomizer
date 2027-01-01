using Microsoft.Xna.Framework;
using Randomizer.Gen;
using Randomizer.Makers;
using Randomizer.Options;
using Triforge.Api;
using Triforge.Presentation.Ui;

namespace Randomizer;

/// <summary>
/// The settings of a new seed, whichever randomizer makes it: the groups on the left, the settings of all of them one
/// under the other, on the right what the one under the cursor does, at the foot the seed's code. What differs from the
/// closest preset has a small mark. Controller: up / down move, left / right change the value, L / R go from group to
/// group, A shows all the values, Y lets the seed draw it (Archipelago) or opens the Customizer (ALttPR), X makes the seed,
/// B goes back. A phone has the groups in tabs, tall rows to touch and the button that makes the seed under the thumb.
/// </summary>
internal sealed class SettingsScreen : ModHdScreen
{
    private const string PresetGroup = "Preset";

    // A line of the list: a setting, a preset (its place), or what else the settings come from and go to.
    private const int Code = -1, FromFile = -2, ToFile = -3;
    private sealed record Line(string Group, Option Option = null, int Preset = -1);

    private readonly RandomizerMod _mod;
    private readonly bool _playsIt;             // the seed made is played at once (a new game)
    private readonly Action<Seed> _made;
    private SeedMaker _maker;
    private OptionSet _settings;
    private int[] _code;
    private Line[] _lines;
    private string[] _groups;
    private int _at;
    private readonly RowList _rows = new();
    private readonly NumberSteps _steps = new();
    private readonly Stops _stops = new();   // what makes the seed, the Customizer and the code, under the list
    private ValuePicker _picker;
    private readonly SeedMaking _making;
    private readonly List<(Rectangle Rect, Action Click)> _clicks = new();

    /// <param name="settings">The settings to start from (null: the last ones used).</param>
    /// <param name="code">The seed's code (null: a new one).</param>
    /// <param name="made">Given the seed once it is made and this screen closed.</param>
    public SettingsScreen(RandomizerMod mod, OptionList list, OptionSet settings, int[] code, bool playsIt, Action<Seed> made)
    {
        (_mod, _playsIt, _made, _making) = (mod, playsIt, made, new SeedMaking(mod));
        Load(list, settings ?? mod.LastSettings(list), code ?? SeedCode.Random(new Random()));
        if (code == null)   // (another seed's name says nothing of this one)
            foreach (var o in list.Options.Where(o => o.Label))
                _settings[o.Key] = o.Default;
        _at = Array.FindIndex(_lines, l => l.Option != null);
    }

    private readonly Action<OptionSet> _kept;

    /// <summary>Archipelago's settings, only to be chosen: no seed is made of them here.</summary>
    public SettingsScreen(RandomizerMod mod, OptionSet settings, Action<OptionSet> kept) : this(mod, OptionLists.Archipelago, settings, SeedCode.Random(new Random()), false, null) => _kept = kept;

    private OptionList List => _maker.List;
    private string Title => _kept != null ? "My world's settings" : $"New {List.Name} seed";
    private Line Now => _lines[_at];
    private Option Custom => List.Options.FirstOrDefault(o => o.Key == "customizer");
    private string MakeLabel => _kept != null ? "Keep them" : _playsIt ? "Make and play" : "Make the seed";

    public override bool KeepsSound => _playsIt;
    public override bool MadeForTouch => true;
    public override bool HasTouchBack => false;   // (its own, in the header)

    private void Load(OptionList list, OptionSet settings, int[] code)
    {
        _maker = SeedMaker.Of(list);
        _settings = settings.Copy();
        _code = code;
        _lines = list.Presets.Select((_, i) => new Line(PresetGroup, Preset: i)).Append(new Line(PresetGroup)).Append(new Line(PresetGroup, Preset: FromFile)).Append(new Line(PresetGroup, Preset: ToFile))
            .Concat(list.Groups.SelectMany(g => list.Of(g).Select(o => new Line(g, o)))).ToArray();
        _groups = _lines.Select(l => l.Group).Distinct().ToArray();
        _at = Math.Min(_at, _lines.Length - 1);
    }

    // ---- input ------------------------------------------------------------------------------------------------------
    public override void Update(UiInput input)
    {
        if (_making.Update(input))
            return;
        if (_picker != null)
        {
            if (_picker.Update(input))
                _picker = null;
            return;
        }
        if (input.PrevTab) Group(-1);
        if (input.NextTab || input.Swipe < 0) Group(1);
        if (input.Swipe > 0) Group(-1);
        if (!_stops.Update(input, Age))
        {
            if (input.Up) Move(-1);
            if (input.Down) Move(1);
            if (input.Left || input.Right) Change(input.Right ? 1 : -1);
            if (input.Confirm) Enter();
            if (input.Back) Leave();
        }
        if (input.PageUp && Now.Option is { Draws: true } drawn) Set(drawn, Option.Random);
        else if (input.PageUp && Custom != null) Customize();
        if (input.PageDown) Make();
        _rows.Update(input);
        if (input.Click)
        {
            var (_, click) = _clicks.FirstOrDefault(c => c.Rect.Contains(input.Mouse));
            click?.Invoke();
        }
    }

    private void Leave()
    {
        Look.Refused();
        Close();
    }

    private void Go(int line)
    {
        _at = line;
        _making.Error = null;
        _stops.Leave();
        _rows.Follow();
        Look.Moved();
    }

    private void Move(int by)
    {
        if (_at + by >= 0 && _at + by < _lines.Length)
            Go(_at + by);
        else
            _stops.Enter(by < 0 ? Stops.Up : Stops.Down);
    }

    private void Group(int by) => ToGroup((Array.IndexOf(_groups, Now.Group) + by + _groups.Length) % _groups.Length);

    private void ToGroup(int group)
    {
        Go(Array.FindIndex(_lines, l => l.Group == _groups[group]));
        _rows.ShowGroup();
    }

    private void Change(int by)
    {
        if (Now.Option is { Kind: OptionKind.Choice or OptionKind.Range } option)
            Set(option, _steps.Next(option, _settings[option.Key], by, Age));
    }

    private void Set(Option option, string value)
    {
        if (_settings[option.Key] == value && !_settings.IsDrawn(option.Key))
            return;
        _settings[option.Key] = value;
        _making.Error = null;
        Look.Moved();
    }

    private void Enter()
    {
        if (Now.Option == null)
        {
            if (Now.Preset < 0)
            {
                Look.Chosen();
                if (Now.Preset == Code)
                    Game.Ui.Screens.Open(new CodeScreen(List, Entered));
                else if (Now.Preset == FromFile)
                    Game.Ui.Files.Choose("Choose a settings file", _kept != null ? SeenFile.SettingsKinds : SeenFile.SettingsKinds.Append(".json").ToArray(), Opened);
                else
                    Game.Ui.Screens.Open(new ExportScreen(List, _settings, KeepsSound, _mod.Comfort.Settings));
                return;
            }
            var kept = _settings;
            _settings = List.Presets[Now.Preset].Settings.Copy();
            foreach (var o in List.Options.Where(o => o.Kept || o.Label))
                if (kept.Weights(o.Key) is { } w) _settings.SetWeights(o.Key, w); else _settings[o.Key] = kept[o.Key];
            _making.Error = null;
            Look.Chosen();
            return;
        }
        var option = Now.Option;
        if (option.Kind is OptionKind.Choice or OptionKind.Range)
        {
            Look.Chosen();
            _picker = new ValuePicker(option, _settings[option.Key], v => Set(option, v));
        }
        else if (option.Kind == OptionKind.Text)
        {
            Look.Chosen();
            Game.Ui.Screens.Open(new NameScreen(option.Name, _settings[option.Key] == Option.Random ? "" : _settings[option.Key], v => Set(option, v), option.Max > 0 ? option.Max : 32, "Keep it", true));
        }
        else if (option == Custom)
            Customize();
        else if (option.Key == "override_start_screen")
        {
            Look.Chosen();
            Game.Ui.Screens.Open(new StartItemsScreen(_settings[option.Key], v => Set(option, v)));
        }
        else if (List == OptionLists.Archipelago && NameLists.Has(option.Key))
        {
            Look.Chosen();
            Game.Ui.Screens.Open(new NamesScreen(option, _settings[option.Key], v => Set(option, v)));
        }
        else
            Look.Refused();
    }

    // What the Customizer changes is kept as it is left; it may also ask for the seed.
    private void Customize()
    {
        Look.Chosen();
        Game.Ui.Screens.Open(new CustomizerScreen(_settings, MakeLabel, (custom, make) =>
        {
            _settings[Custom.Key] = custom;
            _making.Error = null;
            if (make)
                Make();
        }));
    }

    // a file of settings: the Customizer's, a player's YAML (the first of several), or a seed's own
    private void Opened(string name, byte[] bytes)
    {
        var files = SeenFile.Of(name, bytes, RandomizerMod.JapaneseGame);
        var seen = files.FirstOrDefault(f => f.Problem.Length == 0) ?? files[0];
        var (list, settings) = seen.Settings != null ? (seen.List, seen.Settings) : seen.Seeds.Count > 0 ? (seen.Seeds[0].OptionList, seen.Seeds[0].Options) : (null, null);
        if (settings == null || !_mod.Makers.Any(m => m.List == list) || _kept != null && list != OptionLists.Archipelago)
        {
            Look.Refused();
            _making.Error = seen.Problem.Length > 0 ? $"{name}: {seen.Problem}." : $"There are no settings in {name}.";
            return;
        }
        Load(list, settings, _code);
        _making.Error = null;
    }

    // a code entered: of the settings and the seed, or the seed's alone
    private void Entered(OptionList list, OptionSet settings, int[] code)
    {
        if (_kept != null && list != null && list != OptionLists.Archipelago)
        {
            Look.Refused();
            _making.Error = "This code is not for Archipelago's settings.";
            return;
        }
        Load(list ?? List, settings ?? _settings, code ?? _code);
        _making.Error = null;
    }

    private void Make()
    {
        if (_kept != null)
        {
            Look.Chosen();
            Close();
            _kept(_settings);
            return;
        }
        var (maker, settings, code) = (_maker, _settings.Copy(), _code);
        _making.Start(() => maker.Make(settings, code), seed =>
        {
            _mod.Remember(List, _settings);
            Close();
            _made(seed);
        });
    }

    // ---- drawing: every place measured from the window ---------------------------------------------------------------
    private string About
    {
        get
        {
            var near = List.Nearest(_settings);
            return near.Name + (near.Changes == 0 ? "" : near.Changes == 1 ? ", 1 change" : $", {near.Changes} changes");
        }
    }

    // What the screen is for: make the seed; the Customizer. (Y is for the value drawn on a line that has one.)
    private Press[] Buttons
    {
        get
        {
            var make = new Press(MakeLabel, Look.Kind.Main, Make, "PageDown");
            return Custom == null ? new[] { make } : new[] { make, new Press(Custom.Name, Look.Kind.Plain, Customize, Now.Option is { Draws: true } ? null : "PageUp") };
        }
    }

    public override void Draw(UiPainter p)
    {
        _clicks.Clear();
        _stops.Clear();
        if (Phone.Is(p))
            DrawPhone(p);
        else
            DrawWide(p);
        _picker?.Draw(p);
        _making.Draw(p, Age);
    }

    private (string[], string)[] Keys
    {
        get
        {
            if (_stops.On)
                return _stops.Keys;
            var keys = new List<(string[], string)> { (new[] { "UpDown" }, "Setting") };
            if (Now.Option is { Kind: OptionKind.Choice or OptionKind.Range }) keys.Add((new[] { "LeftRight" }, "Value"));
            keys.Add((new[] { "Confirm" }, Now.Option == null ? Now.Preset < 0 ? "Open" : "Use it" : Now.Option.Kind == OptionKind.Text ? "Write" : Now.Option.Kind == OptionKind.List ? "Open" : "All values"));
            keys.Add((new[] { "PrevTab", "NextTab" }, "Group"));
            if (Now.Option is { Draws: true }) keys.Add((new[] { "PageUp" }, "Random value"));
            keys.Add((new[] { "Back" }, "Back"));
            return keys.ToArray();
        }
    }

    private void DrawWide(UiPainter p)
    {
        float S = p.S, M = Look.Margin(p), W = p.Width - 2 * M, y = Look.Header(p, Title, "Preset: " + About);
        float codeH = Look.BarHeight(p), codeY = Look.BarTop(p);
        float gap = 14 * S, bottom = codeY - 10 * S;
        float groupsW = OptionRows.GroupsWidth(p, _groups), helpW = W * 0.31f;
        var groups = new Rectangle((int)M, (int)y, (int)groupsW, (int)(bottom - y));
        var help = new Rectangle((int)(M + W - helpW), (int)y, (int)helpW, (int)(bottom - y));
        var rows = new Rectangle((int)(groups.Right + gap), (int)y, (int)(help.X - gap - groups.Right - gap), (int)(bottom - y));

        OptionRows.Groups(p, groups, _groups.Select(g => (g, g == PresetGroup ? null : List.Of(g).Count().ToString())).ToArray(), Array.IndexOf(_groups, Now.Group), _clicks, ToGroup);
        _rows.Draw(p, rows, _lines.Length, i => _lines[i].Group, _at, Math.Max(46 * S, p.LineHeight(UiTextSize.Normal) + 16 * S), (i, r) => DrawRow(p, r, rows, i, false));
        var (title, intro, values, notes) = Help();
        OptionRows.Help(p, help, title, intro, values, notes, Now.Option is { Key: "pots" } pots
            ? r => PotPictures.Draw(p, r, _settings.IsDrawn(pots.Key) ? pots.Choices[(int)(Age / 1.5) % pots.Choices.Length].Key : _settings[pots.Key], Age) : null);

        // under them, from the right: what makes the seed, then the code, and what to know (an error first)
        _stops.OwnAt(rows);
        float left = Look.Buttons(p, M + W, codeY, codeH, W * 0.5f, _clicks, _stops, Buttons, true) - 10 * S;
        var bar = new Rectangle((int)M, (int)codeY, (int)(left - M), (int)codeH);
        p.Panel(bar);
        float x = bar.X + 16 * S, size = codeH - 14 * S;
        if (_kept != null)   // (the server draws the seed)
            x += p.Text("Each player chooses for their own world.", x, bar.Y + (codeH - p.LineHeight(UiTextSize.Normal)) / 2, UiTheme.Dim) + 20 * S;
        else
        {
            x += p.Text("Seed code", x, bar.Y + (codeH - p.LineHeight(UiTextSize.Normal)) / 2, UiTheme.Dim) + 18 * S;
            x += Look.Code(p, _code, x, bar.Y + (codeH - size) / 2, size) + 20 * S;
            void EnterCode() { ToGroup(0); _at = List.Presets.Length; Enter(); }
            _clicks.Add((bar, EnterCode));
            if (_stops.Add(bar, "Enter a code", EnterCode))
                p.Ringed(bar);
        }
        string said = _making.Error ?? (List == OptionLists.Archipelago ? List.Rules + " rules" : "Same code and settings, same seed.");
        Look.OneLineRight(p, said, bar.Right - 16 * S, bar.Y + (codeH - p.LineHeight(UiTextSize.Small)) / 2, bar.Right - 16 * S - x, _making.Error != null ? UiTheme.Bad : UiTheme.Dim, UiTextSize.Small);
        Look.Keys(p, Keys);
    }

    private void DrawPhone(UiPainter p)
    {
        float S = p.S, M = Phone.Margin(p), W = p.Width - 2 * M, y = Phone.Header(p, Title, About, _clicks, Leave);
        y = OptionRows.PhoneTabs(p, y, _groups, Array.IndexOf(_groups, Now.Group), _clicks, ToGroup);
        var rows = new Rectangle((int)M, (int)y, (int)W, (int)(Phone.FootTop(p) - y));
        int first = Array.FindIndex(_lines, l => l.Group == Now.Group);
        _rows.Draw(p, rows, _lines.Count(l => l.Group == Now.Group), null, _at - first, 58 * S, (i, r) => DrawRow(p, r, rows, first + i, true));
        string help = _making.Error ?? (Now.Option is { } o ? _settings.IsDrawn(o.Key) ? "The seed draws it." : o.HelpOf(_settings[o.Key]) is { Length: > 0 } its ? its : o.Help
            : Now.Preset < 0 ? Way(Now.Preset).Help : "Settings chosen for you.");
        _stops.OwnAt(rows);
        Phone.Foot(p, help, _making.Error != null ? UiTheme.Bad : Look.Soft, _clicks, _stops, Buttons);
        Look.Keys(p, Keys);
    }

    private void DrawRow(UiPainter p, Rectangle r, Rectangle area, int at, bool phone)
    {
        var line = _lines[at];
        void Take() { Go(at); Enter(); }
        if (line.Option is { } option)
        {
            // (marked: what differs from the closest preset)
            OptionRows.Row(p, r, area, option, _settings, at == _at, _stops, !option.Label && !_settings.Same(option.Key, List.Nearest(_settings).Settings), phone, _clicks, () => Go(at), Change, Enter);
            return;
        }
        float S = p.S;
        Look.Row(p, r, at == _at);
        // (a preset has the whole row, but for its "in use")
        OptionRows.Name(p, r, line.Preset < 0 ? Way(line.Preset).Name : List.Presets[line.Preset].Name, r.X + 22 * S,
                        r.Right - 30 * S - (line.Preset < 0 ? 0 : p.Measure("in use", UiTextSize.Small).X), UiTheme.Text, false);
        if (line.Preset >= 0)
        {
            if (_settings.SameAs(List.Presets[line.Preset].Settings))
                p.TextRight("in use", r.Right - 18 * S, r.Y + (r.Height - p.LineHeight(UiTextSize.Small)) / 2, UiTheme.Ok, UiTextSize.Small);
        }
        else if (phone && _kept == null && line.Preset == Code)
        {
            float size = 30 * S;
            Look.Code(p, _code, r.Right - 18 * S - Look.CodeWidth(_code.Length, size), r.Y + (r.Height - size) / 2, size);
        }
        if (at == _at && !p.Touching && !_stops.On)
            p.Ringed(r);
        _clicks.Add((Rectangle.Intersect(r, area), Take));
    }

    // The code, a file to open, a file to keep.
    private (string Name, string Help) Way(int way) => way switch
    {
        Code => ("Enter a code…", _kept != null ? "Another player's code: the same settings." : "Another player's code: the same seed."),
        FromFile => ("Open a file…", _kept != null ? "A player's YAML file for Archipelago: its settings for your world."
            : "Settings from a file: an Archipelago player's YAML file, or one saved by alttpr.com's Customizer."),
        _ => ("Save these settings…", List == OptionLists.Archipelago ? "As a player's YAML file: Archipelago reads it too." : "As the file alttpr.com's Customizer opens."),
    };

    // ---- what the line under the cursor does
    private (string Title, string Intro, List<(string Name, string Help, bool On)> Values, List<string> Notes) Help()
    {
        if (Now.Option is not { } o)
        {
            var values = new List<(string, string, bool)>();
            var notes = new List<string>();
            if (Now.Preset is FromFile or ToFile)
                return (Way(Now.Preset).Name.TrimEnd('…'), Way(Now.Preset).Help, values, notes);
            if (Now.Preset < 0)
                return ("Enter a code", _kept != null ? "The code of a seed whose settings you want for your world." : "Another player's code makes the same seed here: the items of its settings, then the seven of the seed. The seven alone keep the settings you have.", values, notes);
            var preset = List.Presets[Now.Preset];
            foreach (var option in List.Options.Where(x => !x.Kept && !preset.Settings.Same(x.Key, List.Default)))
                values.Add((option.Name, preset.Settings.Show(option.Key), false));
            return (preset.Name, values.Count == 0 ? "Every setting at its default." : "What it changes from the defaults:", values, notes);
        }
        var about = OptionRows.About(o, _settings, List.Default[o.Key]);
        return (o.Name, o.Help, about.Values, about.Notes);
    }
}
