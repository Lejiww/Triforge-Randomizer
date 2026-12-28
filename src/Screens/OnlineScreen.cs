using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Randomizer.Online;
using Randomizer.Options;
using Triforge.Api;
using Triforge.Presentation.Ui;

namespace Randomizer;

/// <summary>
/// Joining the game a seed is played in with others, on a server of Archipelago: where, as who, and what is shared. Written
/// with the keys drawn under the settings (controller, mouse) or straight on the keyboard; on a phone each setting opens its
/// own page. The connection is tried at once: what the server says of it shows here, and only one that works is kept.
/// Controller: A writes, X takes a letter away, Y pastes, B goes back.
/// </summary>
internal sealed class OnlineScreen : ModHdScreen
{
    private const int Server = 0, Player = 1, Password = 2, Deaths = 3, Messages = 4, Go = 5;   // (the rows; the last one: a phone's button)
    private const int MostLetters = 120;
    private static readonly string[] s_plain = { "1234567890", "qwertyuiop", "asdfghjkl:", "zxcvbnm.-_" }, s_shifted = { "!@#$%^&*()", "QWERTYUIOP", "ASDFGHJKL;", "ZXCVBNM,'/" };
    private static readonly (string Name, int Wide)[] s_under = { ("Shift", 2), ("Space", 4), ("Delete", 2), ("Connect", 2) };
    private const int Columns = 10, KeyRows = 5;

    private readonly RandomizerMod _mod;
    private readonly string _hash;
    private readonly OnlineRecord _of;
    private readonly MultiworldRecord _worlds;
    private readonly bool _newGame;
    private readonly Action _done;
    private readonly RoomAccount _account;
    private readonly string[] _texts = new string[3];
    private readonly Option _deaths, _messages;
    private readonly List<(Rectangle Rect, Action Click)> _clicks = new();

    private int _at;                    // the row under the cursor, or the one written in while the cursor is on the keys
    private bool _onKeys, _shift, _lowScreen;
    private int _keyRow = 1, _keyColumn;
    private Question _question;
    private ValuePicker _picker;
    private bool _asked;                // the connection is being tried
    private string _said;
    private KeyboardState _before = Keyboard.GetState();

    /// <param name="worlds">The players, null when the seed is played alone.</param>
    /// <param name="newGame">A new game file is waiting for its seed.</param>
    /// <param name="done">The game is joined (the screen closes).</param>
    public OnlineScreen(RandomizerMod mod, string hash, OnlineRecord online, MultiworldRecord worlds, bool newGame, Action done)
    {
        (_mod, _hash, _of, _worlds, _newGame, _done) = (mod, hash, online, worlds, newGame, done);
        _account = mod.Online.Draft(hash, online);
        (_texts[Server], _texts[Player], _texts[Password]) = (_account.Server, _account.Player, _account.Password);
        _at = Math.Max(0, Array.FindIndex(_texts, t => t.Length == 0) is var empty and < Password ? empty : Server);
        _deaths = new Option
        {
            Key = "deaths", Name = "Shared deaths", Kind = OptionKind.Choice, Help = "When a player who shares their deaths dies, everyone else who shares theirs dies too.",
            Choices = new Choice[]
            {
                new(nameof(DeathsShared.AsTheSeed), "As the seed says", online.Deaths ? "It shares them." : "It does not share them."),
                new(nameof(DeathsShared.Never), "Never", "Nobody's death comes here, and yours stays here."),
                new(nameof(DeathsShared.Always), "Always", "Your deaths are shared, even when the seed does not ask for it."),
            },
        };
        _messages = new Option
        {
            Key = "messages", Name = "Show messages in the game", Kind = OptionKind.Choice, Help = "All of them stay on the online game's page, whatever is shown while you play.",
            Choices = new Choice[]
            {
                new(nameof(MessagesShown.Mine), "Mine only", "What you find for the others, what they find for you, what is said, and hints."),
                new(nameof(MessagesShown.All), "All of them", "Also what the others find for each other, and who comes and goes."),
                new(nameof(MessagesShown.None), "None", "Only the items given to you."),
            },
        };
    }

    public override bool KeepsSound => _newGame;
    public override bool MadeForTouch => true;
    public override bool HasTouchBack => false;
    public override bool TakesKeyboard => true;

    private bool Writes => _at <= Password;

    // ---- input ----------------------------------------------------------------------------------------------------------
    public override void Update(UiInput input)
    {
        Listen();
        var keys = input.Keyboard;
        bool Pressed(Keys key) => keys.IsKeyDown(key) && !_before.IsKeyDown(key);
        bool ctrl = keys.IsKeyDown(Keys.LeftControl) && !keys.IsKeyDown(Keys.RightAlt) || keys.IsKeyDown(Keys.RightControl);
        bool pastes = ctrl && Pressed(Keys.V), erases = Pressed(Keys.Back), enters = Pressed(Keys.Enter), tabs = Pressed(Keys.Tab);
        _before = keys;
        if (_question is { } asked)
        {
            if (asked.Update(input) && _question == asked)
                _question = null;
            return;
        }
        if (_picker is { } picker)
        {
            if (picker.Update(input))
                _picker = null;
            return;
        }
        // (what is typed is only that: its key may also be one of the controller's)
        if (Writes && (input.Text.Length > 0 || pastes || erases))
        {
            _onKeys = false;
            if (pastes) Paste();
            else if (erases) Erase();
            else Write(input.Text);
            return;
        }
        if (Writes && keys.GetPressedKeys().Any(k => k is >= Keys.A and <= Keys.Z or >= Keys.D0 and <= Keys.D9 or >= Keys.NumPad0 and <= Keys.Divide or Keys.Space or Keys.Back or >= Keys.OemSemicolon and <= Keys.Oem8))
            return;
        if (tabs)
            Row((_at + (keys.IsKeyDown(Keys.LeftShift) ? Messages : 1)) % (Messages + 1));
        else if (_onKeys)
            MoveOnKeys(input);
        else
            MoveOnRows(input, enters);
        if (input.PageDown && Writes) Erase();
        if (input.PageUp && Writes) Paste();
        if (input.Back)
            Leave();
        if (input.Click)
        {
            var (_, click) = _clicks.FirstOrDefault(c => c.Rect.Contains(input.Mouse));
            click?.Invoke();
        }
    }

    private void Row(int at)
    {
        (_at, _onKeys) = (at, false);
        Look.Moved();
    }

    private void MoveOnRows(UiInput input, bool enters)
    {
        int last = _lowScreen ? Go : Messages;
        if (input.Up)
        {
            if (_at > 0) Row(_at - 1);
            else if (!_lowScreen) ToKeys(KeyRows - 1);
        }
        if (input.Down)
        {
            if (_at < last) Row(_at + 1);
            else if (!_lowScreen) ToKeys(0);
        }
        if (_at is Deaths or Messages && (input.Left || input.Right))
            Change(_at, input.Left ? -1 : 1);
        if (!input.Confirm)
            return;
        if (_at == Go || enters && Writes)
            Connect();
        else if (_lowScreen)
            Open(_at);
        else if (Writes)
            ToKeys(_keyRow);
        else
            Change(_at, 1);
    }

    // (from a row that is not written: into the first empty one, else the server's)
    private void ToKeys(int row)
    {
        if (!Writes)
            _at = Math.Max(0, Array.FindIndex(_texts, t => t.Length == 0) is var empty and < Password ? empty : Server);
        (_onKeys, _keyRow) = (true, row);
        Look.Moved();
    }

    private void MoveOnKeys(UiInput input)
    {
        var (row, column) = (_keyRow, _keyColumn);
        bool under = _keyRow == KeyRows - 1;
        if (input.Left) _keyColumn = under ? (FirstOf(Under(_keyColumn)) + Columns - 1) % Columns : (_keyColumn + Columns - 1) % Columns;
        if (input.Right) _keyColumn = under ? (FirstOf(Under(_keyColumn)) + s_under[Under(_keyColumn)].Wide) % Columns : (_keyColumn + 1) % Columns;
        if (input.Down) _keyRow = Math.Min(KeyRows - 1, _keyRow + 1);
        if (input.Up && _keyRow == 0)
        {
            Row(Messages);
            return;
        }
        if (input.Up) _keyRow--;
        if ((row, column) != (_keyRow, _keyColumn)) Look.Moved();
        if (input.Confirm) Press(_keyRow, _keyColumn);
    }

    // The wide keys of the last row: which one a column is on, and its first column.
    private static int Under(int column)
    {
        int key = 0;
        while (column >= s_under[key].Wide)
            column -= s_under[key++].Wide;
        return key;
    }

    private static int FirstOf(int key) => s_under.Take(key).Sum(k => k.Wide);

    private void Press(int row, int column)
    {
        (_onKeys, _keyRow, _keyColumn) = (true, row, column);
        if (!Writes)
            _at = Server;
        if (row < KeyRows - 1)
        {
            Write((_shift ? s_shifted : s_plain)[row][column].ToString());
            _shift = false;
            return;
        }
        switch (s_under[Under(column)].Name)
        {
            case "Shift": _shift = !_shift; Look.Moved(); break;
            case "Space": Write(" "); break;
            case "Delete": Erase(); break;
            default: Connect(); break;
        }
    }

    private void Write(string text)
    {
        text = new string(text.Where(c => !char.IsControl(c)).ToArray());
        if (text.Length == 0 || _texts[_at].Length + text.Length > MostLetters)
        {
            Look.Refused();
            return;
        }
        _texts[_at] += text;
        Written();
        Look.Moved();
    }

    private void Erase()
    {
        if (_texts[_at].Length > 0)
            _texts[_at] = _texts[_at][..^1];
        Written();
        Look.Refused();
    }

    // What the player copied: a whole address (or a room's link, which also says who plays) takes the place of what was there.
    private void Paste()
    {
        string text = new string(Game.Ui.ClipboardText.Trim().TakeWhile(c => c is not ('\r' or '\n')).Where(c => !char.IsControl(c)).Take(MostLetters).ToArray());
        if (_at == Server && ServerAddress.Read(text) is { } address)
        {
            Take(address);
            Look.Moved();
        }
        else
            Write(text);
    }

    // The server's address, and the player and the password when it is a room's link, which says them too.
    private void Take(ServerAddress address)
    {
        _texts[Server] = address.Said;
        if (address.Player.Length > 0) _texts[Player] = address.Player;
        if (address.Password.Length > 0) _texts[Password] = address.Password;
        Written();
    }

    // (what was said of the last try is not of what is written now)
    private void Written()
    {
        (_said, _asked) = (null, false);
        (_account.Server, _account.Player, _account.Password) = (_texts[Server], _texts[Player], _texts[Password]);
    }

    private void Change(int row, int by)
    {
        if (row == Deaths)
            _account.Deaths = Enum.Parse<DeathsShared>(_deaths.Next(_account.Deaths.ToString(), by));
        else
            _account.Messages = Enum.Parse<MessagesShown>(_messages.Next(_account.Messages.ToString(), by));
        Look.Moved();
    }

    // A phone's row, touched: its own page, or all its values.
    private void Open(int row)
    {
        _at = row;
        Look.Chosen();
        if (row == Deaths)
            _picker = new ValuePicker(_deaths, _account.Deaths.ToString(), v => _account.Deaths = Enum.Parse<DeathsShared>(v));
        else if (row == Messages)
            _picker = new ValuePicker(_messages, _account.Messages.ToString(), v => _account.Messages = Enum.Parse<MessagesShown>(v));
        else
            Game.Ui.Screens.Open(new NameScreen(Name(row), _texts[row], typed =>
            {
                _texts[row] = typed;
                if (row == Server && ServerAddress.Read(typed) is { } address)
                    Take(address);
                else
                    Written();
            }, MostLetters, "Keep it", empty: true));
    }

    private void Leave()
    {
        Look.Refused();
        _mod.Online.GiveUp(_hash);
        Close();
    }

    // ---- the connection ---------------------------------------------------------------------------------------------------
    private void Connect()
    {
        if (ServerAddress.Read(_texts[Server]) is not { } address)
        {
            _said = _texts[Server].Trim().Length == 0 ? "Which server? Its address is on the page of the room, like archipelago.gg:38281."
                : "This is not the address of a server. It is on the page of the room, like archipelago.gg:38281.";
            Row(Server);
            Look.Refused();
            return;
        }
        Take(address);
        if (_texts[Player].Trim().Length == 0)
        {
            _texts[Player] = _of.Player;
            Written();
        }
        if (_mod.MayPlayOnline)
        {
            Try();
            return;
        }
        Look.Chosen();
        _question = new Question("Go on the Internet?", $"To play with the others, the game connects to {address.Host} and stays connected while you play this seed. The server receives your player name, "
            + "the password, the places you open, the hints you read, when you finish, your deaths if you share them, what you write to the others, and a random number that tells your devices apart. "
            + "Nothing else about you or your other games is sent. You can change this in Comfort, under Internet.",
            ("Not now", Look.Kind.Plain, null), ("Allow", Look.Kind.Main, () =>
            {
                _mod.MayPlayOnline = true;
                Try();
            }));
    }

    private void Try()
    {
        Look.Chosen();
        (_asked, _said) = (true, null);
        _mod.Online.Join(_hash, _of, _worlds is { } w ? w.Slot + 1 : 0, _account);
    }

    // What came of it.
    private void Listen()
    {
        if (!_asked || _mod.Online.Room is not { } room)
            return;
        if (room.State == RoomState.On)
        {
            _asked = false;
            Look.Chosen();
            Close();
            _done();
        }
        else if (room.State == RoomState.Refused)
        {
            (_asked, _said) = (false, room.Why);
            if (room.WantsPassword)
                (_at, _onKeys) = (Password, false);
            Look.Refused();
        }
    }

    // What there is to say of the connection now, and its color.
    private (string Text, Color Ink) Now()
    {
        if (_said != null)
            return (_said, UiTheme.Bad);
        if (!_asked || _mod.Online.Room is not { } room)
            return ("", UiTheme.Dim);
        if (room.State != RoomState.Lost)
            return ("Connecting to " + _account.Server + "…", UiTheme.Text);
        int seconds = Math.Max(0, (int)Math.Ceiling((room.NextTry - DateTime.UtcNow).TotalSeconds));
        return ($"{room.Why} Trying again in {seconds} s.", UiTheme.Bad);
    }

    // ---- the screen ---------------------------------------------------------------------------------------------------------
    private static string Name(int row) => row switch { Server => "Server", Player => "Player name", Password => "Password", Deaths => "Shared deaths", _ => "Show messages in the game" };

    // "With Mia and Sam · 3 players"
    private string With()
    {
        if (_worlds is not { Players: > 1 } worlds)
            return "You play alone: the server keeps what you find, and gives hints.";
        var others = Enumerable.Range(0, worlds.Players).Where(i => i != worlds.Slot).Select(i => worlds.Names?.ElementAtOrDefault(i) is { Length: > 0 } name ? name : $"player {i + 1}").ToList();
        string said = others.Count <= 3 ? string.Join(", ", others.SkipLast(1)) + (others.Count > 1 ? " and " : "") + others[^1] : string.Join(", ", others.Take(3)) + $" and {others.Count - 3} more";
        return $"With {said} · {worlds.Players} players";
    }

    private const string About = "Your items may be in other players' games, and theirs in yours. They are given the moment they are found.",
        Drops = "You go on playing. What you found is sent, and what you missed is given, once it is back.",
        Sent = "Sent to this server: your player name, the password, the places you open, the hints you read, when you finish, your deaths if they are shared, and what you write to the others.";

    public override void Draw(UiPainter p)
    {
        _clicks.Clear();
        _lowScreen = Phone.Is(p);
        if (_lowScreen)
            DrawPhone(p);
        else
            DrawWide(p);
        _question?.Draw(p);
        _picker?.Draw(p);
    }

    private void DrawWide(UiPainter p)
    {
        float S = p.S, M = Look.Margin(p), W = p.Width - 2 * M, y = Look.Header(p, "Join an online game", "Archipelago"), gap = 4 * S, between = 14 * S;
        float bottom = Look.KeysTop(p) - 16 * S, side = Math.Clamp(W * 0.33f, 340 * S, 480 * S), w = W - side - between;
        float rowH = Math.Max(48 * S, p.LineHeight(UiTextSize.Normal) + 20 * S);
        var panel = new Rectangle((int)(M + W - side), (int)y, (int)side, (int)(bottom - y));
        for (int row = 0; row <= Messages; row++)
        {
            DrawRow(p, new Rectangle((int)M, (int)y, (int)w, (int)rowH), row);
            y += rowH + gap;
        }
        y += 12 * S;
        float keyGap = 6 * S, keyH = Math.Min(54 * S, (bottom - y - (KeyRows - 1) * keyGap) / KeyRows), keyW = (w - (Columns - 1) * keyGap) / Columns;
        for (int r = 0; r < KeyRows; r++)
        {
            bool under = r == KeyRows - 1;
            for (int k = 0; k < (under ? s_under.Length : Columns); k++)
            {
                int column = under ? FirstOf(k) : k, wide = under ? s_under[k].Wide : 1, row = r;
                bool on = _onKeys && _keyRow == r && (under ? Under(_keyColumn) == k : _keyColumn == k);
                string label = under ? s_under[k].Name : (_shift ? s_shifted : s_plain)[r][k].ToString();
                var at = new Rectangle((int)(M + column * (keyW + keyGap)), (int)y, (int)(wide * keyW + (wide - 1) * keyGap), (int)keyH);
                p.Fill(at, on ? UiTheme.Gold : UiTheme.Row);
                if (on)
                    p.Ringed(at);
                float big = under ? 1 : 1.2f;
                bool gold = label == "Connect" || label == "Shift" && _shift;
                p.TextCentered(label, at.Center.X, at.Y + (at.Height - p.LineHeight(UiTextSize.Normal) * big) / 2, on ? Look.DarkInk : gold ? UiTheme.Gold : UiTheme.Text, UiTextSize.Normal, big);
                _clicks.Add((at, () => Press(row, column)));
            }
            y += keyH + keyGap;
        }
        DrawPanel(p, panel);
        Look.Keys(p, (new[] { "Cross" }, "Move"), (new[] { "Confirm" }, _onKeys && _keyRow == KeyRows - 1 && Under(_keyColumn) == s_under.Length - 1 ? "Connect" : Writes ? "Type" : "Change"),
            (new[] { "PageDown" }, "Delete"), (new[] { "PageUp" }, "Paste"), (new[] { "Back" }, "Back"));
    }

    private void DrawRow(UiPainter p, Rectangle r, int row)
    {
        float S = p.S, valueX = OptionRows.ValueX(r), ty = r.Y + (r.Height - p.LineHeight(UiTextSize.Normal)) / 2;
        bool on = row == _at;
        Look.Row(p, r, on);
        OptionRows.Name(p, r, Name(row), r.X + 18 * S, valueX - 8 * S, UiTheme.Text, false);
        int edge = Look.Line(p);
        var cell = new Rectangle((int)valueX, r.Y + edge, r.Right - edge - (int)valueX, r.Height - 2 * edge);
        p.Fill(cell, UiTheme.Value);
        if (row > Password)
        {
            var option = row == Deaths ? _deaths : _messages;
            string value = option.Show(row == Deaths ? _account.Deaths.ToString() : _account.Messages.ToString());
            float side = 34 * S;
            if (on)
                p.Fill(cell, UiTheme.Gold);
            foreach (int dir in new[] { -1, 1 })
            {
                p.Triangle(new Vector2(dir < 0 ? cell.X + side / 2 : cell.Right - side / 2, cell.Y + cell.Height / 2f), dir, 11 * S, on ? Look.DarkInk : UiTheme.ArrowInk);
                int d = dir;
                _clicks.Add((new Rectangle(dir < 0 ? cell.X : cell.Right - (int)side, cell.Y, (int)side, cell.Height), () => { Row(row); Change(row, d); }));
            }
            p.TextCentered(p.Ellipsis(value, cell.Width - 2 * side, UiTextSize.Normal), cell.Center.X, ty, on ? Look.DarkInk : UiTheme.Text);
            if (on)
                p.Ringed(cell);
            _clicks.Add((cell, () => { Row(row); Change(row, 1); }));
            _clicks.Add((r, () => Row(row)));
            return;
        }
        bool blink = on && (int)(Age * 2) % 2 == 0;
        string text = Shown(row, on);
        float room = cell.Width - 30 * S;
        int from = 0;   // (its end, when it is longer than its cell)
        while (from < text.Length && p.Measure((from > 0 ? "…" : "") + text[from..], UiTextSize.Normal).X > room)
            from++;
        float end = text.Length == 0 && !on ? p.Text(None(row), cell.X + 14 * S, ty, UiTheme.Dim) : p.Text((from > 0 ? "…" : "") + text[from..], cell.X + 14 * S, ty, UiTheme.Text);
        if (blink)
            p.Fill(new Rectangle((int)(cell.X + 16 * S + (text.Length == 0 ? 0 : end)), (int)ty, Look.Line(p), (int)p.LineHeight(UiTextSize.Normal)), UiTheme.Gold);
        if (on && !_onKeys)
            p.Ringed(cell);
        else if (on)
            p.Frame(cell, UiTheme.Gold, Look.Line(p));
        _clicks.Add((r, () => Row(row)));
    }

    private static string None(int row) => row == Password ? "none" : "to fill in";

    // (a password shows only while it is written)
    private string Shown(int row, bool on) => row == Password && !on ? new string('•', Math.Min(16, _texts[row].Length)) : _texts[row];

    private void DrawPanel(UiPainter p, Rectangle panel)
    {
        float S = p.S, x = panel.X + 20 * S, w = panel.Width - 40 * S, small = p.LineHeight(UiTextSize.Small);
        var (said, ink) = Now();
        float saidH = said.Length == 0 ? 0 : p.Wrap(said, w - 28 * S, UiTextSize.Small).Count * small + 20 * S;
        if (_at is Deaths or Messages && !_onKeys && said.Length == 0)
        {
            var option = _at == Deaths ? _deaths : _messages;
            string now = _at == Deaths ? _account.Deaths.ToString() : _account.Messages.ToString();
            OptionRows.Help(p, panel, option.Name, option.Help, option.Choices.Select(c => (c.Name, c.Help, c.Key == now)).ToList(), new List<string>());
            return;
        }
        p.Panel(panel);
        float y = OptionRows.Title(p, panel, "What happens");
        y += p.Paragraph(About, x, y, w, UiTheme.HelpText, UiTextSize.Small) + 10 * S;
        y += Said(p, x, y, w, "With this seed", With(), true) + 10 * S;
        y += Said(p, x, y, w, "If the connection drops", Drops, false) + 14 * S;
        OptionRows.Notes(p, panel, y, new[] { Sent });
        if (said.Length == 0)
            return;
        // what came of the connection, at the foot of the panel
        var r = new Rectangle((int)x, (int)(panel.Bottom - 18 * S - saidH), (int)w, (int)saidH);
        p.Fill(r, UiTheme.Row);
        p.Fill(new Rectangle(r.X, r.Y, Math.Max(2, (int)(4 * S)), r.Height), ink);
        p.Paragraph(said, x + 16 * S, r.Y + 10 * S, w - 28 * S, ink, UiTextSize.Small);
    }

    private static float Said(UiPainter p, float x, float y, float w, string name, string text, bool on)
    {
        float S = p.S, normal = p.LineHeight(UiTextSize.Normal), h = 10 * S + normal + p.Wrap(text, w - 28 * S, UiTextSize.Small).Count * p.LineHeight(UiTextSize.Small) + 8 * S;
        if (on)
        {
            p.Fill(new Rectangle((int)x, (int)y, (int)w, (int)h), UiTheme.Row);
            p.Fill(new Rectangle((int)x, (int)y, Math.Max(2, (int)(4 * S)), (int)h), UiTheme.Gold);
        }
        p.Text(name, x + 16 * S, y + 6 * S, on ? UiTheme.Section : UiTheme.Text);
        p.Paragraph(text, x + 16 * S, y + 6 * S + normal, w - 28 * S, UiTheme.NoteBar, UiTextSize.Small);
        return h;
    }

    // A phone: the settings to touch on the left, what happens on the right, the connection under the thumb.
    private void DrawPhone(UiPainter p)
    {
        float S = p.S, M = Phone.Margin(p), W = p.Width - 2 * M, y = Phone.Header(p, "Join an online game", "Archipelago", _clicks, Leave), foot = Phone.FootTop(p), gap = 5 * S;
        float w = W * 0.56f, rowH = Math.Min(62 * S, (foot - y - Messages * gap) / (Messages + 1));
        var panel = new Rectangle((int)(M + w + 14 * S), (int)y, (int)(W - w - 14 * S), (int)(foot - y - 4 * S));
        for (int row = 0; row <= Messages; row++)
        {
            var r = new Rectangle((int)M, (int)y, (int)w, (int)rowH);
            bool on = row == _at && !p.Touching;
            Look.Row(p, r, on);
            float ty = r.Y + (r.Height - p.LineHeight(UiTextSize.Normal)) / 2, valueX = r.X + r.Width * 0.46f;
            OptionRows.Name(p, r, Name(row), r.X + 18 * S, valueX - 8 * S, UiTheme.Text, false);
            string value = row == Deaths ? _deaths.Show(_account.Deaths.ToString()) : row == Messages ? _messages.Show(_account.Messages.ToString()) : Shown(row, false);
            p.Triangle(new Vector2(r.Right - 22 * S, r.Y + r.Height / 2f), 1, 11 * S, on ? UiTheme.Gold : UiTheme.ArrowInk);
            p.TextRight(value.Length == 0 ? None(row) : p.Ellipsis(value, r.Right - 40 * S - valueX, UiTextSize.Normal), r.Right - 40 * S, ty, value.Length == 0 ? UiTheme.Dim : on ? UiTheme.Gold : UiTheme.Text);
            if (on)
                p.Ringed(r);
            int k = row;
            _clicks.Add((r, () => Open(k)));
            y += rowH + gap;
        }
        p.Panel(panel);
        float px = panel.X + 16 * S, pw = panel.Width - 32 * S, py = panel.Y + 12 * S;
        foreach (var (text, color) in new[] { (With(), UiTheme.Section), (About, UiTheme.HelpText), ("If the connection drops, you go on playing: what was missed is made up once it is back.", UiTheme.HelpText) })
        {
            if (py + p.Wrap(text, pw, UiTextSize.Small).Count * p.LineHeight(UiTextSize.Small) > panel.Bottom - 6 * S)
                break;
            py += p.Paragraph(text, px, py, pw, color, UiTextSize.Small) + 8 * S;
        }
        var (said, ink) = Now();
        Phone.Foot(p, said.Length > 0 ? said : Sent, said.Length > 0 ? ink : Look.Soft, _clicks, null, new Press("Connect", Look.Kind.Main, Connect));
        if (_at == Go && !p.Touching)
            p.Ringed(_clicks[^1].Rect);
        Look.Keys(p, (new[] { "UpDown" }, "Choose"), (new[] { "Confirm" }, _at == Go ? "Connect" : Writes ? "Write" : "Change"), (new[] { "Back" }, "Back"));
    }
}
