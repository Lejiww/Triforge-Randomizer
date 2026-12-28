using Microsoft.Xna.Framework;
using Randomizer.Online;
using Triforge.Api;
using Triforge.Presentation.Ui;

namespace Randomizer;

/// <summary>
/// The online game over the game played: the item just given and who found it, the last things said at the bottom left;
/// the state of the connection (<see cref="CornerHud"/> shows it).
/// </summary>
internal sealed class OnlineHud
{
    private const double LineTime = 7, Fade = 0.6, HeldTime = 3.5;
    private const int MostLines = 4;

    private readonly OnlineGame _online;
    private readonly List<(RoomMessage Message, double At)> _lines = new();
    private (string Item, string From, ModImage Picture, double At) _held;
    private static double Now => Environment.TickCount64 / 1000.0;

    public OnlineHud(OnlineGame online)
    {
        _online = online;
        Game.Ui.Hud.Add("Randomizer.Received", "Item received", DrawReceived);
        Game.Ui.Hud.Add("Randomizer.Messages", "Messages of the multiworld", DrawMessages);
    }

    /// <summary>The state to show when no server of Archipelago is joined: that of a multiworld played on Triforge's, null: none.</summary>
    public Func<(string Text, Color Ink)?> Elsewhere { get; set; }

    /// <summary>The state of the connection, for the corner of the screen; null: nothing online.</summary>
    public Pills.Pill Connection => (_online.Room is { } room ? State(room) : Elsewhere?.Invoke()) is { } state ? new(state.Text, state.Ink) : null;

    public void Show(RoomMessage message, MessagesShown wanted)
    {
        bool shown = message.Kind switch
        {
            MessageKind.Notice => message.Mine,
            MessageKind.Own => false,
            MessageKind.Coming => wanted == MessagesShown.All,
            _ => wanted == MessagesShown.All || wanted == MessagesShown.Mine && message.Mine,
        };
        if (!shown)
            return;
        _lines.Add((message, Now));
        if (_lines.Count > MostLines)
            _lines.RemoveAt(0);
    }

    public void Held(string item, string from, ModImage picture) => _held = (item, from, picture, Now);

    private static bool Playing => Game.World.Module is >= GameModule.Dungeon and <= GameModule.GameOver;

    private void DrawReceived(UiPainter p)
    {
        if (!Playing || Now - _held.At >= HeldTime)
            return;
        p.Alpha = Opacity(Now - _held.At, HeldTime);
        DrawHeld(p);
    }

    private void DrawMessages(UiPainter p)
    {
        if (Playing)
            DrawLines(p);
        else if (Game.World.Module <= GameModule.FileSelect)
            _lines.Clear();
    }

    private static float Opacity(double age, double time) => (float)Math.Clamp(Math.Min(age / 0.15, (time - age) / Fade), 0, 1);

    private static readonly Color s_box = new(0x1C, 0x14, 0x0C);

    private void DrawHeld(UiPainter p)
    {
        float S = p.S, large = p.LineHeight(UiTextSize.Large), normal = p.LineHeight(UiTextSize.Normal);
        float w = Math.Clamp(Math.Max(p.Measure(_held.Item, UiTextSize.Large).X, p.Measure(_held.From, UiTextSize.Normal).X) + 116 * S, 340 * S, p.Width * 0.6f), h = large + normal + 22 * S;
        var r = new Rectangle((int)((p.Width - w) / 2), (int)p.UnderAchievement(p.GamePoint(0, 42).Y), (int)w, (int)h);
        p.Fill(r, s_box * 0.94f);
        p.Frame(r, UiTheme.Gold, Look.Line(p));
        int side = 16 * Math.Max(1, (int)MathF.Round(48 * S / 16));
        if (_held.Picture != null)
            p.Image(_held.Picture, 0, new Rectangle((int)(r.X + 18 * S), r.Y + (r.Height - side) / 2, side, side));
        float x = r.X + 80 * S;
        Look.OneLine(p, _held.Item, x, r.Y + 10 * S, r.Right - 16 * S - x, UiTheme.Gold, UiTextSize.Large);
        Look.OneLine(p, _held.From, x, r.Y + 12 * S + large, r.Right - 16 * S - x, UiTheme.Text);
    }

    private void DrawLines(UiPainter p)
    {
        _lines.RemoveAll(l => Now - l.At >= LineTime);
        bool touch = Game.Controls.ByTouch;   // (a phone's corners are the buttons': they stay on the game's picture)
        float S = p.S, h = p.LineHeight(UiTextSize.Normal) + 14 * S, y = Math.Min(p.Height - 24 * S, p.Foot - 6 * S) - h, most = touch ? 240 * p.GameScale : p.Width * 0.62f;
        float left = touch ? p.GamePoint(8, 0).X : 26 * S;
        foreach (var (message, at) in Enumerable.Reverse(_lines))
        {
            p.Alpha = Opacity(Now - at, LineTime);
            var parts = Fitting(p, message.Parts, most - 34 * S);
            var r = new Rectangle((int)left, (int)y, (int)(parts.Sum(t => p.Measure(t.Text, UiTextSize.Normal).X) + 34 * S), (int)h);
            p.Fill(r, s_box * 0.88f);
            p.Fill(new Rectangle(r.X, r.Y, Math.Max(2, (int)(3 * S)), r.Height), UiTheme.NoteBar);
            float x = r.X + 18 * S;
            foreach (var part in parts)
                x += p.Text(part.Text, x, r.Y + 7 * S, Ink(part.Ink));
            p.Foot = y;
            y -= h + 6 * S;
        }
    }

    /// <summary>The ink of what a message names.</summary>
    public static Color Ink(PartInk ink) => ink switch { PartInk.Item => UiTheme.Gold, PartInk.Player => UiTheme.Text, PartInk.Place => UiTheme.NoteBar, _ => Look.Soft };

    // Its beginning, when it is wider than there is room for.
    private static List<MessagePart> Fitting(UiPainter p, IReadOnlyList<MessagePart> parts, float room)
    {
        var fit = new List<MessagePart>();
        foreach (var part in parts)
        {
            float w = p.Measure(part.Text, UiTextSize.Normal).X;
            if (w > room)
            {
                fit.Add(part with { Text = p.Ellipsis(part.Text, room, UiTextSize.Normal) });
                break;
            }
            fit.Add(part);
            room -= w;
        }
        return fit;
    }

    /// <summary>The state of the connection in a few words, and its color.</summary>
    public static (string Text, Color Ink) State(ArchipelagoRoom room)
    {
        string left = room.Untold > 0 ? $" · {room.Untold} to send" : "";
        return room.State switch
        {
            RoomState.On => ("online", UiTheme.Ok),
            RoomState.Refused => ("not connected", UiTheme.Bad),
            RoomState.Lost => ("offline" + left, UiTheme.Bad),
            _ => ("connecting" + left, UiTheme.Dim),
        };
    }
}
