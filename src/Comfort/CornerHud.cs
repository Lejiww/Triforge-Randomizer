using Microsoft.Xna.Framework;
using Triforge.Api;
using Triforge.Presentation.Ui;

namespace Randomizer;

/// <summary>The top right corner over the game played: what the mod has to say there, one under the other (<see cref="Pills"/>).</summary>
internal sealed class CornerHud
{
    private readonly Func<IEnumerable<Pills.Pill>> _said;
    private Rectangle _opens;   // where a finger opens the tracker (empty: nowhere now)
    private ScreenFinger? _on;

    public CornerHud(Func<IEnumerable<Pills.Pill>> said)
    {
        _said = said;
        Game.Ui.Hud.Add("Randomizer.Corner", "Items found, connection", Draw);
    }

    /// <summary>A finger landed on what opens and was lifted there: asked once a frame of the game.</summary>
    public bool Tapped()
    {
        if (_opens.IsEmpty)
        {
            _on = null;
            return false;
        }
        var fingers = Game.Controls.Fingers;
        if (_on is { } last)
        {
            int at = -1;
            for (int i = 0; i < fingers.Count; i++)
                if (fingers[i].Id == last.Id)
                    at = i;
            _on = at < 0 ? null : fingers[at];
            return at < 0 && _opens.Contains((int)last.X, (int)last.Y);
        }
        foreach (var finger in fingers)
            if (!_known.Contains(finger.Id) && _opens.Contains((int)finger.X, (int)finger.Y))
                _on = finger;
        _known.Clear();
        _known.UnionWith(fingers.Select(f => f.Id));
        return false;
    }

    private readonly HashSet<int> _known = new();   // (a finger that slides onto it does not open it)

    private void Draw(UiPainter p)
    {
        _opens = Rectangle.Empty;
        if (Game.World.Module is < GameModule.Dungeon or > GameModule.GameOver)
            return;
        var pills = _said().ToArray();
        if (pills.Length == 0)
            return;
        // (the cards of what is picked up are at the picture's right edge, which may be the corner's too)
        float S = p.S, w = pills.Max(pill => Pills.Width(p, pill)), cards = Game.Ui.Notifications.Bottom;
        var at = p.Corner;
        if (!p.Moved && cards > at.Y && at.X - w < p.GameView.Right && at.X > p.GameView.Right - 330 * S)
            at.Y = cards + 8 * S;
        // (under the hearts where they are in its way)
        var life = Game.Ui.Hud.PlaceOf(HudPart.Life);
        Vector2 from = p.GamePoint(life.X - 8, life.Y - 3), to = p.GamePoint(life.Right + 6, life.Bottom - 1);
        if (!p.Moved && at.X > from.X && at.X - w < to.X && at.Y < to.Y && at.Y + Pills.Tall(p, pills) > from.Y)
            at.Y = to.Y + 4 * S;
        int around = (int)(6 * S);
        Pills.Draw(p, at, pills, r => _opens = p.WhereShown(new(r.X - around, r.Y - around, r.Width + 2 * around, r.Height + 2 * around)));
    }
}
