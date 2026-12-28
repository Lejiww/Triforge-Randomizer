using Microsoft.Xna.Framework;
using Randomizer.Options;
using Triforge.Api;
using Triforge.Presentation.Ui;

namespace Randomizer;

/// <summary>
/// What the player sets once for all their seeds (<see cref="ComfortOptions"/>), as the settings of a seed are shown: the groups
/// on the left, their settings one under the other, what the one under the cursor does and looks like on the right. A change counts at
/// once. Controller: up / down move, left / right change, L / R go from group to group, A shows all the values, Y gives back
/// the default, B goes back.
/// </summary>
internal sealed class ComfortScreen : ModHdScreen
{
    private const string About = "Randomizer · never changes a seed";

    private readonly RandomizerMod _mod;
    private readonly PlayerComfort _comfort;
    private readonly ComfortPictures _pictures;
    private readonly RowList _rows = new();
    private readonly List<(Rectangle Rect, Action Click)> _clicks = new();
    private readonly IReadOnlyList<Option> _lines = ComfortOptions.List.Options;
    private readonly string[] _groups = ComfortOptions.List.Groups.ToArray();
    private ValuePicker _picker;
    private Question _question;
    private int _at;
    private string _said;

    public ComfortScreen(RandomizerMod mod)
    {
        (_mod, _comfort) = (mod, mod.Comfort);
        _pictures = new ComfortPictures(_comfort);
        _comfort.Read();
    }

    public override bool MadeForTouch => true;
    public override bool HasTouchBack => false;

    private Option Now => _lines[_at];
    private OptionSet Settings => _comfort.Settings;
    private int GroupAt => Array.IndexOf(_groups, Now.Group);

    // ---- input ------------------------------------------------------------------------------------------------------
    public override void Update(UiInput input)
    {
        if (_question != null)
        {
            if (_question.Update(input))
                _question = null;
            return;
        }
        if (_picker != null)
        {
            if (_picker.Update(input))
                _picker = null;
            return;
        }
        if (input.PrevTab || input.Swipe > 0) ToGroup((GroupAt + _groups.Length - 1) % _groups.Length);
        if (input.NextTab || input.Swipe < 0) ToGroup((GroupAt + 1) % _groups.Length);
        if (input.Up && _at > 0) Go(_at - 1);
        if (input.Down && _at < _lines.Count - 1) Go(_at + 1);
        if (input.Left || input.Right) Change(input.Right ? 1 : -1);
        if (input.Confirm) Enter();
        if (input.PageUp) Set(Now, Now.Default);
        if (input.Back) Leave();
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
        _said = null;
        _rows.Follow();
        Look.Moved();
    }

    private void ToGroup(int group)
    {
        Go(_lines.TakeWhile(o => o.Group != _groups[group]).Count());
        _rows.ShowGroup();
    }

    private void Change(int by)
    {
        if (Now.Kind == OptionKind.Choice)
            Set(Now, Now.Next(Settings[Now.Key], by));
    }

    private void Set(Option option, string value)
    {
        if (_comfort.Forbidden(option.Key) is { } why)
        {
            Look.Refused();
            _said = why;
            return;
        }
        if (Settings[option.Key] == value)
            return;
        _comfort.Set(option.Key, value);
        Look.Moved();
    }

    private void Enter()
    {
        if (_comfort.Forbidden(Now.Key) is { } why)
        {
            Look.Refused();
            _said = why;
            return;
        }
        Look.Chosen();
        var option = Now;
        if (option.Kind == OptionKind.Choice)
            _picker = new ValuePicker(option, Settings[option.Key], v => Set(option, v));
        else if (option.Key == "sprite")
            Game.Ui.Screens.Open(new CharactersScreen(_mod));
        else if (Settings["oof"].Length == 0)
            Cry();
        else
            _question = new Question("Link's cry", $"It is {Settings["oof"]} now.", ("Keep it", Look.Kind.Plain, null), ("Another one", Look.Kind.Plain, Cry), ("The game's", Look.Kind.Main, () => Set(Now, "")));
    }

    private void Cry() => Game.Ui.Files.Choose("Choose Link's cry", PlayerComfort.CryKinds, (name, bytes) =>
    {
        try { _said = _comfort.TakeCry(name, bytes) ? null : $"{name} is not a sound the game can play."; }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { _said = $"{name} could not be kept: {ex.Message}"; }
    });

    // ---- drawing ----------------------------------------------------------------------------------------------------
    public override void Draw(UiPainter p)
    {
        _clicks.Clear();
        if (Phone.Is(p))
            DrawPhone(p);
        else
            DrawWide(p);
        _picker?.Draw(p);
        _question?.Draw(p);
    }

    private (string[], string)[] Keys
    {
        get
        {
            var keys = new List<(string[], string)> { (new[] { "UpDown" }, "Setting") };
            if (Now.Kind == OptionKind.Choice)
                keys.Add((new[] { "LeftRight" }, "Value"));
            keys.Add((new[] { "Confirm" }, Now.Kind == OptionKind.Choice ? "All values" : "Choose"));
            keys.Add((new[] { "PrevTab", "NextTab" }, "Group"));
            if (Settings[Now.Key] != Now.Default)
                keys.Add((new[] { "PageUp" }, "Default"));
            keys.Add((new[] { "Back" }, "Back"));
            return keys.ToArray();
        }
    }

    private void DrawWide(UiPainter p)
    {
        float S = p.S, M = Look.Margin(p), W = p.Width - 2 * M, y = Look.Header(p, "Comfort", About), gap = 14 * S, bottom = Look.KeysTop(p) - 14 * S;
        float groupsW = OptionRows.GroupsWidth(p, _groups), helpW = W * 0.31f;
        var groups = new Rectangle((int)M, (int)y, (int)groupsW, (int)(bottom - y));
        var help = new Rectangle((int)(M + W - helpW), (int)y, (int)helpW, (int)(bottom - y));
        var rows = new Rectangle((int)(groups.Right + gap), (int)y, (int)(help.X - gap - groups.Right - gap), (int)(bottom - y));
        OptionRows.Groups(p, groups, _groups.Select(g => (g, (string)null)).ToArray(), GroupAt, _clicks, ToGroup);
        _rows.Draw(p, rows, _lines.Count, i => _lines[i].Group, _at, Math.Max(46 * S, p.LineHeight(UiTextSize.Normal) + 16 * S), (i, r) => DrawRow(p, r, rows, i, false));
        var (values, notes) = OptionRows.About(Now, Settings, Now.Default);
        OptionRows.Help(p, help, Now.Name, Now.Help, values, Notes(notes), _pictures.Of(p, Now.Key, Age));
        Look.Keys(p, Keys);
    }

    private void DrawPhone(UiPainter p)
    {
        float S = p.S, M = Phone.Margin(p), W = p.Width - 2 * M, y = Phone.Header(p, "Comfort", "", _clicks, Leave);
        y = OptionRows.PhoneTabs(p, y, _groups, GroupAt, _clicks, ToGroup);
        var picture = _pictures.Of(p, Now.Key, Age);
        float side = picture != null ? W * 0.27f : 0;
        var rows = new Rectangle((int)M, (int)y, (int)(W - (side > 0 ? side + 12 * S : 0)), (int)(Phone.FootTop(p) - y));
        int first = _lines.TakeWhile(o => o.Group != Now.Group).Count();
        _rows.Draw(p, rows, _lines.Count(o => o.Group == Now.Group), null, _at - first, 58 * S, (i, r) => DrawRow(p, r, rows, first + i, true));
        picture?.Invoke(new Rectangle((int)(M + W - side), (int)y, (int)side, (int)Math.Min(rows.Height, side * 0.75f)));
        string its = Now.HelpOf(Settings[Now.Key]);
        Phone.Foot(p, _said ?? _comfort.Forbidden(Now.Key) ?? (its is { Length: > 0 } && Now.Help.Length > 90 ? its : Now.Help), _said != null ? UiTheme.Bad : Look.Soft, _clicks, null);
        Look.Keys(p, Keys);
    }

    private void DrawRow(UiPainter p, Rectangle r, Rectangle area, int at, bool phone)
    {
        var option = _lines[at];
        OptionRows.Row(p, r, area, option, Settings, at == _at, null, Settings[option.Key] != option.Default, phone, _clicks, () => Go(at), Change, Enter, null, _comfort.Forbidden(option.Key) != null ? _comfort.Of(option.Key) : null);
    }

    // what else is to be known: why it cannot be changed, when it is seen
    private List<string> Notes(List<string> notes)
    {
        if (_said != null)
            notes.Insert(0, _said);
        else if (_comfort.Forbidden(Now.Key) is { } why)
            notes.Insert(0, why);
        if (Now.Group == ComfortOptions.Colors)
            notes.Add(_comfort.Plays ? "The colors of the seed played. They show from the next area or room." : "An example: every seed draws its own.");
        else if (Now.Key is "menuspeed" or "quickswap" or "fastfanfare" or "dungeon_counters" && _comfort.Forbidden(Now.Key) == null)
            notes.Add("A race may lock this setting: it is then greyed out here, with the reason.");
        return notes;
    }
}
