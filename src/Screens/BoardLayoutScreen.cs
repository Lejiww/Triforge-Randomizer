using Microsoft.Xna.Framework;
using Randomizer.Board;
using Randomizer.Boards;
using Randomizer.Options;
using Triforge.Api;
using Triforge.Presentation.Ui;

namespace Randomizer;

using Box = Randomizer.Board.Box;

/// <summary>
/// The blocks of a tracker put where the player wants them, on the tracker itself. Controller: L / R go from block to block, the cross moves the one
/// chosen, the cross with Y held makes it larger or smaller, A shows what else can be done with it, B goes back. The mouse or a finger drags a block,
/// or its corner.
/// </summary>
internal sealed class BoardLayoutScreen : ModHdScreen
{
    private const int Step = 8, Near = 10, Least = 40;

    private readonly RandomizerMod _mod;
    private readonly BoardSetup _board;
    private readonly BoardCanvas _preview;
    private readonly BoardState _sample = BoardState.Sample();
    private readonly List<OwnPart> _was;         // as they were when the screen opened, null: the scene's own
    private readonly List<(Rectangle Rect, Action Click)> _clicks = new();
    private ValuePicker _menu;
    private int _at, _held;
    private Point _way;
    private double _heldAt;
    private (bool Size, Point From, Box Box)? _drag;
    private Rectangle _place;
    private float _scale = 1;

    public BoardLayoutScreen(RandomizerMod mod, BoardSetup board)
    {
        (_mod, _board, _was) = (mod, board, board.Parts?.ConvertAll(Copy));
        // (swapped left and right: the blocks are taken where they are seen)
        if (board.Values.On("mirrored"))
        {
            foreach (var part in Parts)
                part.X = (int)(board.Scene.Width - part.X - part.W);
            board.Values["mirrored"] = "false";
        }
        _preview = new(mod.Boards.Pictures) { Example = true };
        Changed();
    }

    private static OwnPart Copy(OwnPart p) => new() { Block = p.Block, X = p.X, Y = p.Y, W = p.W, H = p.H, Cells = p.Cells, Dungeons = p.Dungeons, Edge = p.Edge, Bare = p.Bare, Round = p.Round, Words = p.Words };

    public override bool MadeForTouch => true;
    public override bool HasTouchBack => false;

    private List<OwnPart> Parts => _board.OwnParts();
    private OwnPart Now => _at < Parts.Count ? Parts[_at] : null;
    private static string NameOf(OwnPart part) => Enum.TryParse(part.Block, out Block block) ? Blocks.Name(block) : part.Block;

    private void Changed()
    {
        _board.Values["blocks"] = "own";
        _board.Changed();
        _preview?.Again();
    }

    // ---- input ------------------------------------------------------------------------------------------------------
    public override void Update(UiInput input)
    {
        if (_menu != null)
        {
            var menu = _menu;
            if (menu.Update(input) && _menu == menu)
                _menu = null;
            return;
        }
        if (Parts.Count > 0 && (input.PrevTab || input.NextTab))
        {
            _at = (_at + (input.NextTab ? 1 : Parts.Count - 1)) % Parts.Count;
            Look.Moved();
        }
        var way = new Point((input.Right ? 1 : 0) - (input.Left ? 1 : 0), (input.Down ? 1 : 0) - (input.Up ? 1 : 0));
        if (way != Point.Zero && Now != null)
        {
            // (held: faster)
            _held = way == _way && Age - _heldAt < 0.2 ? _held + 1 : 0;
            int by = Step * (_held > 20 ? 5 : _held > 6 ? 3 : 1);
            if (input.HoldsPageUp) Put(Now.X, Now.Y, Now.W + way.X * by, Now.H + way.Y * by);
            else Put(Now.X + way.X * by, Now.Y + way.Y * by, Now.W, Now.H);
            (_way, _heldAt) = (way, Age);
        }
        if (input.Confirm) Menu();
        else if (input.Back && _drag == null) Leave();
        Drag(input);
    }

    private void Drag(UiInput input)
    {
        if (input.Click && _clicks.FirstOrDefault(c => c.Rect.Contains(input.Mouse)) is { Click: { } click })
        {
            click();
            return;
        }
        if (input.PressedAt is not { } at)
        {
            _drag = null;
            return;
        }
        var on = new Point((int)((at.X - _place.X) / _scale), (int)((at.Y - _place.Y) / _scale));
        if (input.Click)
        {
            // the corner of the one chosen, then the smallest block there
            int corner = (int)(18 * (input.Touch ? 2 : 1) / _scale);
            if (Now is { } now && Math.Abs(on.X - now.X - now.W) < corner && Math.Abs(on.Y - now.Y - now.H) < corner)
                _drag = (true, on, BoxOf(now));
            else if (Enumerable.Range(0, Parts.Count).Where(i => BoxOf(Parts[i]) is var b && on.X >= b.X && on.X < b.Right && on.Y >= b.Y && on.Y < b.Bottom).OrderBy(i => Parts[i].W * Parts[i].H).Cast<int?>().FirstOrDefault() is { } i)
            {
                if (_at != i)
                    Look.Moved();
                _at = i;
                _drag = (false, on, BoxOf(Now));
            }
        }
        else if (_drag is var (size, from, box) && Now != null)
        {
            int dx = on.X - from.X, dy = on.Y - from.Y;
            if (size) Put((int)box.X, (int)box.Y, Snapped(box.X + box.W + dx, true) - (int)box.X, Snapped(box.Y + box.H + dy, false) - (int)box.Y);
            else Put(Side(box.X + dx, Now.W, true), Side(box.Y + dy, Now.H, false), Now.W, Now.H);
        }
    }

    private static Box BoxOf(OwnPart p) => new(p.X, p.Y, p.W, p.H);

    // A side near another block's, or near the edge of the scene, goes to it.
    private int Snapped(float v, bool across)
    {
        var lines = Parts.Where(o => o != Now).SelectMany(o => across ? new[] { o.X, o.X + o.W, o.X - Near, o.X + o.W + Near } : new[] { o.Y, o.Y + o.H, o.Y - Near, o.Y + o.H + Near }).Append(0).Append((int)(across ? _board.Scene.Width : _board.Scene.Height));
        int near = lines.MinBy(l => Math.Abs(l - v));
        return Math.Abs(near - v) <= Near ? near : (int)MathF.Round(v);
    }

    private int Side(float from, int size, bool across)
    {
        int first = Snapped(from, across), last = Snapped(from + size, across);
        return first != (int)MathF.Round(from) ? first : last != (int)MathF.Round(from + size) ? last - size : first;
    }

    private void Put(int x, int y, int w, int h)
    {
        int width = (int)_board.Scene.Width, height = (int)_board.Scene.Height;
        (w, h) = (Math.Clamp(w, Least, width), Math.Clamp(h, Least, height));
        (x, y) = (Math.Clamp(x, 0, width - w), Math.Clamp(y, 0, height - h));
        if ((x, y, w, h) == (Now.X, Now.Y, Now.W, Now.H))
            return;
        (Now.X, Now.Y, Now.W, Now.H) = (x, y, w, h);
        Changed();
    }

    private void Leave()
    {
        Look.Refused();
        _mod.Boards.Shelf.Save();
        _preview.Dispose();
        Close();
    }

    // ---- what else can be done ----------------------------------------------------------------------------------------
    private void Menu()
    {
        Look.Chosen();
        var all = new List<Choice>();
        if (Now is { } now)
        {
            if (now.Block == nameof(Block.Items)) all.Add(new("cells", "Its cases", "Another shape for this block only."));
            if (now.Block == nameof(Block.Dungeons)) all.Add(new("dungeons", "What it shows", "Another way to show the dungeons, for this block only."));
            if (now.Block == nameof(Block.Words)) all.Add(new("words", "Its words", "For this block only."));
            if (now.Block is nameof(Block.Camera) or nameof(Block.Camera2)) all.Add(new("round", now.Round ? "Square" : "Round"));
            if (now.Block is not nameof(Block.Camera) and not nameof(Block.Camera2) and not nameof(Block.Game) and not nameof(Block.Name)) all.Add(new("bare", now.Bare ? "With its ground" : "Without its ground"));
            if (now.Block is nameof(Block.Game) or nameof(Block.Camera) or nameof(Block.Camera2) or nameof(Block.Rival) or nameof(Block.Chat)) all.Add(new("edge", "Its frame", "Another frame for this block only."));
            all.Add(new("front", "In front of the others"));
            all.Add(new("middle", "In the middle", "Of the width of the scene."));
            all.Add(new("remove", "Take it away"));
        }
        if (Parts.Count < BoardSetup.MostParts) all.Add(new("add", "Add a block"));
        all.Add(new("undo", "As they were", "As before you opened this page."));
        all.Add(new("scene", "As the scene has them", "All of them back in their place."));
        _menu = new ValuePicker(new Option { Key = "block", Name = Now == null ? "Blocks" : NameOf(Now), Kind = OptionKind.Choice, Choices = all.ToArray() }, null, Do);
    }

    private void Ask(string name, IEnumerable<Choice> choices, string was, Action<string> done) => _menu = new ValuePicker(new Option { Key = "its", Name = name, Kind = OptionKind.Choice, Choices = choices.ToArray() }, was ?? "", value =>
    {
        done(value);
        Changed();
    });

    private static IEnumerable<Choice> Own<T>(Func<T, string> name) where T : struct, Enum => Enum.GetValues<T>().Select(v => new Choice(v.ToString(), name(v))).Prepend(new("", "As the others"));

    private void Do(string what)
    {
        var now = Now;
        switch (what)
        {
            case "cells": Ask("Its cases", Own<Cell>(Cells.Name), now.Cells, v => now.Cells = v.Length == 0 ? null : v); return;
            case "dungeons": Ask("What it shows", Own<DungeonLook>(BoardOptions.Name), now.Dungeons, v => now.Dungeons = v.Length == 0 ? null : v); return;
            case "edge": Ask("Its frame", Own<Edge>(Edges.Name), now.Edge, v => now.Edge = v.Length == 0 ? null : v); return;
            case "words": Game.Ui.Screens.Open(new NameScreen("Its words", now.Words, v => { now.Words = v.Trim().Length == 0 ? null : v.Trim(); Changed(); }, 120, "Keep it", true)); return;
            case "round": now.Round = !now.Round; break;
            case "bare": now.Bare = !now.Bare; break;
            case "middle": now.X = ((int)_board.Scene.Width - now.W) / 2; break;
            case "front":
                Parts.Remove(now);
                Parts.Add(now);
                _at = Parts.Count - 1;
                break;
            case "remove":
                Parts.Remove(now);
                _at = Math.Clamp(_at, 0, Math.Max(0, Parts.Count - 1));
                break;
            case "add":
                Ask("Add a block", Enum.GetValues<Block>().Where(b => b != Block.Game || !Parts.Exists(part => part.Block == nameof(Block.Game))).Select(b => new Choice(b.ToString(), Blocks.Name(b))), "", Add);
                return;
            case "undo":
                _board.Parts = _was?.ConvertAll(Copy);
                _at = 0;
                _ = Parts;
                break;
            case "scene":
                _board.Parts = null;
                _at = 0;
                _ = Parts;
                break;
        }
        Changed();
    }

    private void Add(string name)
    {
        var size = Enum.Parse<Block>(name) switch
        {
            Block.Game => (960, 720), Block.Camera or Block.Camera2 or Block.Rival => (480, 300), Block.Items => (460, 300), Block.Dungeons => (460, 320), Block.Clock => (400, 96), Block.Goal or Block.Places or Block.LastFind or Block.Seed => (400, 96),
            Block.Finds or Block.Chat => (420, 380), Block.LightMap or Block.DarkMap => (360, 360), Block.Maps => (560, 290), Block.Words => (700, 90), Block.Name => (360, 52), _ => (360, 120),
        };
        int w = Math.Min(size.Item1, (int)_board.Scene.Width), h = Math.Min(size.Item2, (int)_board.Scene.Height);
        Parts.Add(new() { Block = name, W = w, H = h, X = ((int)_board.Scene.Width - w) / 2, Y = ((int)_board.Scene.Height - h) / 2 });
        _at = Parts.Count - 1;
    }

    // ---- drawing ----------------------------------------------------------------------------------------------------
    public override void Draw(UiPainter p)
    {
        _clicks.Clear();
        _mod.Boards.MoreOfTheMaps(_board);
        p.Background();
        float S = p.S, M = 12 * S, foot = p.Touching ? Phone.Finger * S + 16 * S : p.Height - Look.KeysTop(p) + 10 * S;
        var scene = _board.Scene;
        float room = p.Height - M - foot, k = Math.Min((p.Width - 2 * M) / scene.Width, room / scene.Height);
        (_scale, _place) = (k, new Rectangle((int)((p.Width - scene.Width * k) / 2), (int)(M + (room - scene.Height * k) / 2), (int)(scene.Width * k), (int)(scene.Height * k)));
        p.Fill(_place, UiTheme.Value);
        _preview.Ask(_board, scene, _board.Looks, BoardsScreen.StateOf(_mod, _sample, scene), _place.Width, _place.Height);
        if (_preview.Picture() is { } picture)
            p.Picture(picture, _place);
        for (int i = 0; i < Parts.Count; i++)
            if (i != _at)
                p.Frame(On(Parts[i]), Color.White * 0.35f, Math.Max(1, (int)S));
        if (Now is { } now)
        {
            var r = On(now);
            p.Frame(r, UiTheme.Gold, Look.Line(p) * 2);
            int c = (int)((p.Touching ? 26 : 14) * S);
            p.Fill(new Rectangle(r.Right - c, r.Bottom - c, c, c), UiTheme.Gold);
            string said = $"{NameOf(now)}   {now.X}, {now.Y}   {now.W} x {now.H}";
            float w = p.Measure(said, UiTextSize.Small).X + 16 * S, h = p.LineHeight(UiTextSize.Small) + 6 * S;
            var label = new Rectangle((int)Math.Clamp(r.X, _place.X, Math.Max(_place.X, _place.Right - w)), (int)(r.Y - h >= _place.Y ? r.Y - h : r.Bottom + h <= _place.Bottom ? r.Bottom : r.Bottom - h - c), (int)w, (int)h);
            p.Fill(label, UiTheme.Gold);
            p.Text(said, label.X + 8 * S, label.Y + 3 * S, Look.DarkInk, UiTextSize.Small);
        }
        if (p.Touching)
            Look.Buttons(p, M, p.Height - foot + 8 * S, Phone.Finger * S, p.Width - 2 * M, _clicks, null, [new("Back", Look.Kind.Plain, Leave), new("What to do", Look.Kind.Main, Menu)]);
        else
            Look.KeysAt(p, Look.Margin(p), Look.KeysTop(p), p.Width - 2 * Look.Margin(p), (["PrevTab", "NextTab"], "Block"), (["Cross"], "Move"), (["PageUp", "Cross"], "Size"), (["Confirm"], "What to do"), (["Back"], "Back"));
        _menu?.Draw(p);
    }

    private Rectangle On(OwnPart part) => new((int)(_place.X + part.X * _scale), (int)(_place.Y + part.Y * _scale), (int)(part.W * _scale), (int)(part.H * _scale));
}
