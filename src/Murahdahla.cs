using Triforge.Api;

namespace Randomizer;

/// <summary>
/// Triforce hunt (alttpr's Murahdahla, a person its ROM adds): Sahasrahla's and Aginah's brother stands in
/// Hyrule Castle's courtyard. Talked to, he says how many pieces are still missing; with the pieces asked, he gives
/// the Triforce and the game is won.
/// </summary>
internal sealed class Murahdahla
{
    // the castle's courtyard; his place in it, where the ROM's list puts him (whatever its doors lead to)
    private const int CastleArea = 0x1b, PlaceX = (CastleArea & 7) * 512 + 0x19 * 16, PlaceY = (CastleArea >> 3) * 512 + 0x12 * 16;

    private readonly Func<bool> _hunting;
    private readonly Func<int> _have, _need;
    private readonly Action _told, _won;
    private readonly Message _msgMissing, _msgWon;
    private Person _npc;
    private int _giving;   // the Triforce given: 1 his words asked, 2 shown; the game won once they are read

    public Murahdahla(Func<bool> hunting, Func<int> have, Func<int> need, Action told, Action won)
    {
        _hunting = hunting;
        _have = have;
        _need = need;
        (_told, _won) = (told, won);
        _msgMissing = Game.Texts.Add("...");
        _msgWon = Game.Texts.Add("I am Murahdahla, brother of Sahasrahla and Aginah. You found the pieces! " +
                                    "Here is the Triforce, [Name]. Your quest is over!");
        Game.Events.Frame.Ended.Subscribe(_ => Update());
    }

    private void Update()
    {
        if (_giving == 1 && !Game.World.IsPlaying)
            _giving = 2;
        else if (_giving == 2 && Game.World.IsPlaying)
        {
            _giving = 0;
            if (Game.Link.Health > 0)
                _won();
        }
        // (not under the rain: the ROM has him only in its later lists of sprites)
        if (!_hunting() || Game.Story.Progress < StoryProgress.ZeldaRescued || !Game.World.IsPlaying || Game.World.IsIndoors || Game.World.ModWorld != null || Game.World.IsDarkWorld
            || Game.World.Area != (AreaId)CastleArea || _npc is { Exists: true })
            return;
        _npc = Game.Actors.Spawn(PersonId.Murahdahla, PlaceX, PlaceY);
        if (_npc != null)
            _npc.Talked.Subscribe(Talk);
    }

    /// <summary>One of his texts (always shown: the setting "Skip the texts" leaves them).</summary>
    public bool Says(Message message) => message == _msgMissing || message == _msgWon;

    /// <summary>What he says in the seeds that have their own texts (null: the mod's words): he then gives the Triforce without a word.</summary>
    public Func<string> Words { get; set; } = () => null;

    private void Talk()
    {
        if (!Game.World.IsPlaying || Game.Link.Health <= 0 || _giving != 0)
            return;
        _told();
        int missing = _need() - _have();
        if (Words() is { } own)
        {
            if (missing <= 0)
                _won();
            else if (own.Length > 0)
            {
                _msgMissing.Text = own;
                _msgMissing.Show();
            }
            return;
        }
        if (missing > 0)
        {
            _msgMissing.Text = $"I am Murahdahla, brother of Sahasrahla and Aginah. Bring me {_need()} pieces " +
                                         $"of the Triforce and it is yours. {missing} more to find!";
            _msgMissing.Show();
            return;
        }
        _msgWon.Show();
        _giving = 1;
    }
}
