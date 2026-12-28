using Triforge.Api;

namespace Randomizer;

/// <summary>
/// A death shared with other players: another's comes to Link here, and his own is told to the others - never the one that
/// came from them.
/// </summary>
internal sealed class SharedDeath
{
    private const int OneHeart = 8, Patience = 60;
    private int _coming;   // another's death to come: frames since it was last tried

    /// <param name="mine">Link died by himself here.</param>
    public SharedDeath(Action mine) => Game.Events.Game.ModuleChanged.Subscribe(e =>
    {
        if (e.Current != GameModule.GameOver)
            return;
        bool theirs = _coming > 0;
        _coming = 0;
        if (!theirs)
            mine();
    });

    public void Come()
    {
        if (Game.World.Module is >= GameModule.Dungeon and < GameModule.GameOver)
            _coming = Patience;
    }

    public void Forget() => _coming = 0;

    /// <summary>After each frame of the game: his last heart goes at the next moment he can be hurt; a fairy in a bottle
    /// saves him, as from any death.</summary>
    public void Frame()
    {
        if (_coming == 0 || ++_coming < Patience || !Game.World.IsPlaying || Game.Memory.link_disable_sprite_damage != 0 || Game.Link.Health == 0 && Game.Memory.link_give_damage != 0)
            return;
        _coming = 1;
        Game.Memory.link_health_current = 0;
        Game.Memory.link_give_damage = OneHeart;
    }
}
