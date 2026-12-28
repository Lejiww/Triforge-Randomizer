using Triforge.Api;

namespace Randomizer;

/// <summary>
/// Swimming without the flippers (some ways into the water let Link do it): once in another area than the one he fell
/// in the water in, he may have no way out. The first hit is then the last, fairies or not (Archipelago's flipperkill).
/// </summary>
internal sealed class DeepWater
{
    private const int AllHealth = 0xa0;
    private const byte Swimming = 4, ThrownBack = 6;

    private readonly Func<GameRules> _rules;
    private int _area = -1, _fellIn = -1;
    private byte _state;
    private bool _stuck, _noFairy;

    public DeepWater(Func<GameRules> rules)
    {
        _rules = rules;
        Game.Events.Frame.Ended.Subscribe(_ => Frame());
        Game.Events.Player.Damaging.Subscribe(hurt =>
        {
            if (!Swims || !_stuck || hurt.Amount <= 0 || hurt.Cancel || Game.Memory.link_item_flippers != 0 || Area == _fellIn)
                return;
            hurt.Amount = AllHealth;
            (_stuck, _noFairy) = (false, true);
        });
        Game.Events.Player.Reviving.Subscribe(fairy => fairy.Cancel |= _noFairy);
    }

    private static bool Swims => Game.Memory.link_player_handler_state == Swimming;
    private static int Area => Game.Memory.overworld_screen_index;

    private void Frame()
    {
        if (_rules() is not { DeepWaterKills: true } || Game.World.Module <= GameModule.LoadingFile)
        {
            (_area, _fellIn, _state, _stuck, _noFairy) = (-1, -1, 0, false, false);
            return;
        }
        byte state = Game.Memory.link_player_handler_state;
        if (_noFairy && Game.World.Module != GameModule.GameOver && Game.Memory.link_health_current != 0)
            _noFairy = false;
        if (Game.World.IsIndoors)
        {
            (_area, _state) = (Area, state);
            return;
        }
        if (state == Swimming && _state != Swimming)
        {
            _fellIn = _area < 0 ? Area : _area;   // (the area is read before Link goes on into the next one)
            _stuck &= _state == ThrownBack;
        }
        if (_area >= 0 && Area != _area && state == Swimming)
            _stuck = Game.Memory.link_item_flippers == 0;
        (_area, _state) = (Area, state);
    }
}
