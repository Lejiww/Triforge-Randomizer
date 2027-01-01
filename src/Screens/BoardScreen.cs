using Microsoft.Xna.Framework;
using Randomizer.Board;
using Randomizer.Boards;
using Randomizer.Options;
using Triforge.Api;
using Triforge.Presentation.Ui;

namespace Randomizer;

/// <summary>
/// One tracker changed: its settings by groups at the left, the tracker itself at the right, which follows each change. Controller: up / down move, left / right
/// change, L / R go from group to group, A shows all the values (drawn, for what is seen), Y gives back the usual one, B goes back.
/// </summary>
internal sealed class BoardScreen : ModHdScreen
{
    private readonly RandomizerMod _mod;
    private readonly BoardPlayer _boards;
    private readonly BoardSetup _board;
    private readonly BoardCanvas _preview;
    private readonly BoardState _sample = BoardState.Sample();
    private readonly RowList _rows = new();
    private readonly NumberSteps _numbers = new();
    private readonly List<(Rectangle Rect, Action Click)> _clicks = new();
    private readonly string[] _groups = BoardOptions.List.Groups.ToArray();
    private Option[] _lines;
    private ValuePicker _picker;
    private int _group, _at;

    public BoardScreen(RandomizerMod mod, BoardSetup board)
    {
        (_mod, _boards, _board) = (mod, mod.Boards, board);
        _preview = new(_boards.Pictures) { Example = true };
        _lines = BoardOptions.List.Of(_groups[0]).ToArray();
    }

    public override bool MadeForTouch => true;
    public override bool HasTouchBack => false;

    private Option Now => _lines[_at];
    private OptionSet Values => _board.Values;

    // ---- input ------------------------------------------------------------------------------------------------------
    public override void Update(UiInput input)
    {
        if (_picker != null)
        {
            if (_picker.Update(input))
                _picker = null;
            return;
        }
        if (input.PrevTab || input.Swipe > 0) ToGroup((_group + _groups.Length - 1) % _groups.Length);
        if (input.NextTab || input.Swipe < 0) ToGroup((_group + 1) % _groups.Length);
        if (input.Up && _at > 0) Go(_at - 1);
        if (input.Down && _at < _lines.Length - 1) Go(_at + 1);
        if (input.Left || input.Right) Change(input.Right ? 1 : -1);
        if (input.Confirm) Enter();
        if (input.PageUp) Set(Now, Now.Default);
        if (input.Back) Leave();
        _rows.Update(input);
        if (input.Click)
            _clicks.FirstOrDefault(c => c.Rect.Contains(input.Mouse)).Click?.Invoke();
    }

    private void Leave()
    {
        Look.Refused();
        _boards.Shelf.Save();
        _preview.Dispose();
        Close();
    }

    private void Go(int line)
    {
        _at = line;
        _rows.Follow();
        Look.Moved();
    }

    private void ToGroup(int group)
    {
        (_group, _at) = (group, 0);
        _lines = BoardOptions.List.Of(_groups[group]).ToArray();
        _rows.Follow();
        Look.Moved();
    }

    private void Change(int by)
    {
        if (Now.Kind is OptionKind.Choice or OptionKind.Range)
            Set(Now, _numbers.Next(Now, Values[Now.Key], by, Age));
    }

    private void Set(Option option, string value)
    {
        if (Values[option.Key] == value)
            return;
        _board.Set(option.Key, value);
        _preview.Again();
        Look.Moved();
    }

    private void Enter()
    {
        var option = Now;
        if (option.Key == "blocks")
        {
            Look.Chosen();
            Game.Ui.Screens.Open(new BoardLayoutScreen(_mod, _board));
        }
        else if (BoardExample.Has(option.Key))
        {
            Look.Chosen();
            Game.Ui.Screens.Open(new BoardPicker(option.Name, _board.Name, Cards(option), Values[option.Key], _boards.Pictures, State(option.Key), value => Set(option, value)));
        }
        else if (option.Kind == OptionKind.Text)
        {
            Look.Chosen();
            Game.Ui.Screens.Open(new NameScreen(option.Name, Values[option.Key], value => Set(option, value.Trim()), option.Key == "words" ? 120 : 32, "Keep it", true));
        }
        else if (option.Choices.Length == 2)
            Set(option, option.Next(Values[option.Key], 1));
        else
        {
            Look.Chosen();
            _picker = new ValuePicker(option, Values[option.Key], value => Set(option, value));
        }
    }

    private Func<BoardState> State(string key) => () =>
    {
        var state = BoardsScreen.StateOf(_mod, _sample, _board.Scene);
        return key == "motion" ? BoardExample.Moving(_sample, 0.38) : state.Have.Count == 0 ? _sample : key is "scene" or "design" or "color" ? state : _sample;
    };

    // Each value of a setting, drawn with the rest of the tracker as it is.
    private List<BoardCard> Cards(Option option) => option.Choices.Select(choice =>
    {
        string tab = option.Key switch { "scene" => Scenes.Name(Scenes.Of(choice.Key).Use), "design" => Designs.Name(Designs.Of(choice.Key).Kind), _ => null };
        return new BoardCard(choice.Key, choice.Name, choice.Help, tab, () =>
        {
            var with = BoardSetup.Of(_board.Keep());
            with.Set(option.Key, choice.Key);
            var (scene, looks) = BoardExample.Of(with, option.Key);
            return (scene, with.Design, looks);
        });
    }).ToList();

    // ---- drawing ----------------------------------------------------------------------------------------------------
    public override void Draw(UiPainter p)
    {
        _clicks.Clear();
        _boards.MoreOfTheMaps(_board);
        bool phone = Phone.Is(p);
        float S = p.S, M = phone ? Phone.Margin(p) : Look.Margin(p), W = p.Width - 2 * M;
        float y = phone ? Phone.Header(p, _board.Name, "", _clicks, Leave) : Look.Header(p, _board.Name, $"{_board.Scene.Name}, {_board.Design.Name}");
        y = OptionRows.PhoneTabs(p, y, _groups, _group, _clicks, ToGroup);
        float bottom = p.Touching ? p.Height - 14 * S : Look.KeysTop(p) - 14 * S, gap = 18 * S, lw = W * (phone ? 0.5f : 0.45f), x = M + lw + gap, w = W - lw - gap;
        var list = new Rectangle((int)M, (int)y, (int)lw, (int)(bottom - y));
        _rows.Draw(p, list, _lines.Length, null, _at, phone ? 54 * S : Math.Max(44 * S, p.LineHeight(UiTextSize.Normal) + 14 * S), (i, r) => Row(p, r, list, i, phone));

        // the tracker, then what the setting under the cursor does
        float help = Math.Min((bottom - y) * 0.42f, (phone ? 84 : 150) * S), room = bottom - y - help;
        var scene = _board.Scene;
        float k = Math.Min(w / scene.Width, room / scene.Height);
        var place = new Rectangle((int)(x + (w - scene.Width * k) / 2), (int)(y + (phone ? 0 : (room - scene.Height * k) / 2)), (int)(scene.Width * k), (int)(scene.Height * k));
        p.Fill(new Rectangle((int)x, (int)y, (int)w, (int)room), UiTheme.Value);
        var state = BoardsScreen.StateOf(_mod, _sample, scene);
        if (Now.Key == "motion")
            state = BoardExample.Moving(state.Have.Count == 0 ? _sample : state, Age);
        _preview.Ask(_board, scene, _board.Looks, state, place.Width, place.Height);
        if (_preview.Picture() is { } picture)
            p.Picture(picture, place);
        float ty = y + room + 12 * S, lines = bottom - ty;
        if (!phone)
        {
            Look.OneLine(p, Now.Name, x, ty, w, UiTheme.HelpTitle, UiTextSize.Large);
            ty += p.LineHeight(UiTextSize.Large) + 2 * S;
        }
        string its = Now.HelpOf(Values[Now.Key]), said = Now.Help;
        if (its.Length > 0)
            said = said.Length == 0 ? its : $"{said} {Now.Show(Values[Now.Key])}: {its}";
        p.Paragraph(said, x, ty, w, UiTheme.HelpText, UiTextSize.Small, Math.Max(1, (int)((bottom - ty) / p.LineHeight(UiTextSize.Small))));

        var keys = new List<(string[], string)> { (new[] { "UpDown" }, "Setting") };
        if (Now.Kind is OptionKind.Choice or OptionKind.Range)
            keys.Add((new[] { "LeftRight" }, "Value"));
        keys.Add((new[] { "Confirm" }, Now.Key == "blocks" ? "Move them" : Now.Kind == OptionKind.Text ? "Write" : Now.Choices.Length == 2 ? "Change" : "All values"));
        keys.Add((new[] { "PrevTab", "NextTab" }, "Group"));
        if (Values[Now.Key] != Now.Default)
            keys.Add((new[] { "PageUp" }, Now.Key == "blocks" ? "As the scene" : "Default"));
        keys.Add((new[] { "Back" }, "Back"));
        Look.Keys(p, keys.ToArray());
        _picker?.Draw(p);
    }

    private void Row(UiPainter p, Rectangle r, Rectangle area, int at, bool phone)
    {
        var option = _lines[at];
        var picture = option.Key.StartsWith("show_") ? ItemPictures.OnScreens(Cases.All.First(c => "show_" + c.Id == option.Key).Pictures[0]) : null;
        OptionRows.Row(p, r, area, option, Values, at == _at, null, Values[option.Key] != option.Default, phone, _clicks, () => Go(at), Change, Enter, picture);
    }
}
