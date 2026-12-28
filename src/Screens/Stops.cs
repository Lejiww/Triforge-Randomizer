using Microsoft.Xna.Framework;
using Triforge.Presentation.Ui;

namespace Randomizer;

/// <summary>
/// A screen's buttons beside its own cursor (a list, a grid): the arrows go from one to the other as the eye does, A presses
/// the one they are on, B or the way back returns to the screen's own cursor. The screen says when its cursor goes out of its
/// list (<see cref="Enter"/>). Whatever can be clicked is one of them, or a place of the screen's own cursor.
/// </summary>
internal sealed class Stops
{
    private const int Own = -1;
    private const double HeldFor = 0.12;   // seconds: two moves closer than that are one arrow held

    private readonly List<(Rectangle Rect, string Label, string Group, Action Act)> _all = new();   // as last drawn
    private Rectangle? _own;           // the place of the screen's own cursor; null: it has nowhere to be
    private int _at = Own, _from = Own;
    private Point _way;                // the last way taken, from _from
    private double _moved;
    private bool _held;

    public static readonly Point Up = new(0, -1), Down = new(0, 1), Left = new(-1, 0), Right = new(1, 0);

    /// <summary>There are some (once the screen is drawn).</summary>
    public bool Any => _all.Count > 0;

    /// <summary>The cursor is on one of them.</summary>
    public bool On => _at >= 0;

    /// <summary>The one it is on, and its group.</summary>
    public string Label => On && _at < _all.Count ? _all[_at].Label : "";
    public string Group => On && _at < _all.Count ? _all[_at].Group : "";

    // ---- drawing: all of them, each time
    /// <summary>Before the screen's buttons are drawn.</summary>
    public void Clear()
    {
        _all.Clear();
        _own = null;
    }

    /// <summary>The place of the screen's own cursor, when it has one.</summary>
    public void OwnAt(Rectangle own) => _own = own;

    /// <summary>One drawn there; true: the cursor is on it.</summary>
    public bool Add(Rectangle r, string label, Action act, string group = "")
    {
        _all.Add((r, label, group, act));
        return _at == _all.Count - 1;
    }

    // ---- the cursor
    /// <summary>The screen's own cursor goes out that way: on the first of a group (null: of all); false when there is none, or
    /// when the arrow is held (it stops at the end of the list).</summary>
    public bool Enter(Point way, string group = null)
    {
        int to = _held ? -1 : _all.FindIndex(s => group == null || s.Group == group);
        if (to < 0)
            return false;
        (_at, _from, _way) = (to, Own, way);
        Look.Moved();
        return true;
    }

    /// <summary>Back on the screen's own cursor.</summary>
    public void Leave() => (_at, _from, _way) = (Own, Own, Point.Zero);

    /// <param name="now">The screen's age.</param>
    /// <returns>The arrows, A and B were for them: they are not for the screen's own cursor.</returns>
    public bool Update(UiInput input, double now)
    {
        var way = new Point((input.Right ? 1 : 0) - (input.Left ? 1 : 0), (input.Down ? 1 : 0) - (input.Up ? 1 : 0));
        if (way != Point.Zero)
        {
            _held = now - _moved < HeldFor;
            _moved = now;
        }
        if (_all.Count == 0 || input.Click)
            Leave();
        if (!On)
            return false;
        _at = Math.Min(_at, _all.Count - 1);
        if (way != Point.Zero)
            Go(way);
        else if (input.Confirm)
            _all[_at].Act();
        else if (input.Back)
        {
            if (_own == null)
                return false;
            Leave();
            Look.Moved();
        }
        return true;
    }

    private void Go(Point way)
    {
        // (up or down, the way it came from: back where it was; sideways they are in a row, the next one is meant)
        bool back = _way.Y != 0 && way == new Point(-_way.X, -_way.Y) && (_from != Own || _own != null) && _from < _all.Count;
        int to = back ? _from : Nearest(way);
        if (to == _at || to == Own && _held)
            return;
        (_from, _at, _way) = (_at, to, way);
        if (to == Own)
            Leave();
        Look.Moved();
    }

    // The nearest that way, one straight ahead before one aside; the same when there is none.
    private int Nearest(Point way)
    {
        var from = _all[_at].Rect;
        int best = _at;
        float least = float.MaxValue;
        void Try(int i, Rectangle r)
        {
            int along = way.X > 0 ? r.Left - from.Right : way.X < 0 ? from.Left - r.Right : way.Y > 0 ? r.Top - from.Bottom : from.Top - r.Bottom;
            int aside = way.X != 0 ? Math.Max(r.Top - from.Bottom, from.Top - r.Bottom) : Math.Max(r.Left - from.Right, from.Left - r.Right);
            float far = Math.Max(0, along) + 2f * Math.Max(0, aside);
            if (along >= -2 && far < least)
                (best, least) = (i, far);
        }
        for (int i = 0; i < _all.Count; i++)
            if (i != _at)
                Try(i, _all[i].Rect);
        if (_own is { } own)
            Try(Own, own);
        return best;
    }

    /// <summary>The line of keys while the cursor is on one.</summary>
    public (string[], string)[] Keys => _own == null ? new[] { (new[] { "Cross" }, "Choose"), (new[] { "Confirm" }, Label) }
        : new[] { (new[] { "Cross" }, "Choose"), (new[] { "Confirm" }, Label), (new[] { "Back" }, "Back") };
}

/// <summary>A button: its label, what it does, and the key that does it from anywhere on the screen ("PageDown"...; null: none),
/// whose sign is drawn on it.</summary>
internal readonly record struct Press(string Label, Look.Kind Kind, Action Act, string Key = null);
