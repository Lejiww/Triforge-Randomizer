using Triforge.Api;

namespace Randomizer;

/// <summary>
/// The places that ask the game's inventory whether they were visited: the library's book is gone once Link has a Book
/// of Mudora, the witch's helper has nothing once he has powder, the smiths temper nothing for one who has a tempered
/// sword... In a seed the item there is another, and the book may come from anywhere: each of them asks here instead
/// whether its own location was taken, as the randomizers' code does. A place not taken is always there; a place taken
/// gives nothing more.
/// <para>
/// How: the byte of the game file such a place reads says "Link has it" exactly when its location is taken, only
/// while the game runs the code of that place (its arrival, or its frame); what Link really has is back right after.
/// </para>
/// <para>
/// A heart piece lying somewhere is counted by the game, which only gives an item (a heart) for the fourth: each of them
/// is the fourth here, so that all of them give the seed's item.
/// </para>
/// </summary>
internal sealed class Places
{
    // The game file's bytes (WRAM addresses).
    private const int Mushroom = 0xf344, Bombos = 0xf347, Ether = 0xf348, Quake = 0xf349, Flute = 0xf34c, BugNet = 0xf34d,
        Book = 0xf34e, Boots = 0xf355, Flippers = 0xf356, Sword = 0xf359, HeartPieces = 0xf36b, MagicUse = 0xf37b, StoryMarks = 0xf3c9, WitchsRoom = 0xf000 + 0x109 * 2;
    private const int StumpyIsTree = 8;
    private const int FirstItem = 0xf340;   // the item menu's first item (its places are numbered from 1)

    private readonly Func<string, bool> _taken;
    private readonly Action<string> _grant;
    private readonly Func<bool> _hasFlute;
    private readonly List<(ActorType Type, IBehavior Behavior)> _behaviors = new();
    private bool _playing;

    /// <summary>The seed is played as its own ROM plays it.</summary>
    public bool AsTheirRoms { get; set; }

    // the bytes changed now, the last one last: (address, what was there)
    private readonly List<(int Address, byte Was)> _masks = new();
    private int _onY = -1;       // the item on Y before the first of them
    private int _putBackOnY;     // the game moved the cursor off an item it could not see: put back once Link is free

    /// <param name="taken">Whether a location of the seed was taken.</param>
    /// <param name="grant">Gives a location's item (held up once Link is free).</param>
    /// <param name="hasFlute">The flute is Link's.</param>
    public Places(Func<string, bool> taken, Action<string> grant, Func<bool> hasFlute)
    {
        _taken = taken;
        _grant = grant;
        _hasFlute = hasFlute;
        _behaviors.Add((Game.Npcs[NpcId.Elder], Behavior.From(a => Run(a, (Boots, Owned("Sahasrahla", 1))))));
        _behaviors.Add((Game.Npcs[NpcId.Catfish], Behavior.From(a => Run(a, (Quake, Owned("Catfish", 1))))));
        _behaviors.Add((Game.Npcs[NpcId.FluteKid], Behavior.From(Stumpy)));
        _behaviors.Add((Game.Npcs[NpcId.MagicBat], Behavior.From(MadBatter)));
        _behaviors.Add((Game.Npcs[NpcId.Smithy], Behavior.From(a => Run(a, (Sword, Owned("Blacksmith", 4, 1))))));
        _behaviors.Add((Game.Pickups[PickupId.HeartPiece], Behavior.From(a => Run(a, (HeartPieces, 3)))));
        Game.Events.Sprites.Loading.Subscribe(e => { if (_playing && !e.Cancel) Arriving(e.Type); });
        Game.Events.Frame.Starting.Subscribe(_ => FrameStarting());
        Game.Events.Game.Saving.Subscribe(_ => Unmask());
    }

    private static byte[] Ram => Game.Memory.g_ram;

    /// <summary>A seed is played (or not: the game's own code alone).</summary>
    public void Play(bool seed)
    {
        Unmask();
        _putBackOnY = 0;
        if (_playing == seed)
            return;
        _playing = seed;
        foreach (var (type, behavior) in _behaviors)
            type.Behavior = seed ? behavior : null;
    }

    private byte Owned(string location, byte yes, byte no = 0) => _taken(location) ? yes : no;

    // ---------------------------------------------------------------- the bytes changed

    private void Mask(int address, byte value)
    {
        if (_masks.Count == 0)
            _onY = Game.Memory.hud_cur_item;
        _masks.Add((address, Ram[address]));
        Ram[address] = value;
    }

    /// <summary>What Link really has, back (before an item is given, a save, at the end of the frame).</summary>
    public void Unmask() => Unmask(0);

    private void Unmask(int keep)
    {
        bool any = _masks.Count > keep;
        while (_masks.Count > keep)
        {
            var (address, was) = _masks[^1];
            Ram[address] = was;
            _masks.RemoveAt(_masks.Count - 1);
        }
        if (any && _masks.Count == 0 && _onY > 0 && Game.Memory.hud_cur_item != _onY && Ram[FirstItem + _onY - 1] != 0)
            _putBackOnY = _onY;
    }

    // The frame of someone whose code asks: the game's own, the bytes changed around it.
    private void Run(Actor a, params (int Address, byte Value)[] bytes)
    {
        int before = _masks.Count;
        foreach (var (address, value) in bytes)
            Mask(address, value);
        try { a.RunOriginal(); }
        finally { Unmask(before); }
    }

    // ---------------------------------------------------------------- arriving

    // A sprite comes in: its set-up, later this frame, reads the inventory.
    private void Arriving(SpriteId type)
    {
        switch (type)
        {
            case SpriteId.DashItem when Game.World.IsIndoors && Game.World.Room == RoomId.KakarikoLibraryAndShed:
                Mask(Book, Owned("Library", 1));
                break;
            case SpriteId.SickKid:
                Mask(BugNet, Owned("Sick Kid", 1));
                break;
            case SpriteId.KingZora:
                Mask(Flippers, Owned("King Zora", 1));
                break;
            case SpriteId.Mushroom:
                Mask(Mushroom, Owned("Mushroom", 2));
                if (!_taken("Mushroom"))
                    Mask(WitchsRoom, (byte)(Ram[WitchsRoom] & 0x7f));   // (the game's option that hides the mushroom once the witch has hers)
                break;
            case SpriteId.PotionShop:
                Mask(Mushroom, Owned("Potion Shop", 2));
                break;
            case SpriteId.MedallionTablet:
                Mask(Ether, Owned("Ether Tablet", 1));
                Mask(Bombos, Owned("Bombos Tablet", 1));
                break;
            case SpriteId.FluteKid when Game.World.IsDarkWorld:
                Mask(Flute, StumpyHeard);
                break;
            // the grove's boy and his animals: gone once the flute is Link's, the shovel in hand or not
            case SpriteId.FluteKid or SpriteId.HauntedGroveOstrich or SpriteId.HauntedGroveRabbit or SpriteId.HauntedGroveBird when _hasFlute():
                Mask(Flute, 2);
                break;
        }
    }

    private void FrameStarting()
    {
        Unmask();
        if (!_playing)
            return;
        // the sprites put in their places by the frame before, set up in this one (a room entered by its door, the next area's
        // people in the open world, who may be past the game's sixteen)
        foreach (var s in Game.Actors.Sprites)
            if (s.State == SpriteState.Initializing && s.ModType == null)
                Arriving(s.GameType);
    }

    /// <summary>After each frame, first of all.</summary>
    public void Frame()
    {
        Unmask();
        if (!_playing)
            return;
        OldMan();
        // a flute dug up again where it was: nothing comes out
        if (Game.World.Area == AreaId.HauntedGrove && !Game.World.IsIndoors && _taken("Flute Spot"))
            foreach (var a in Game.Actors.OfType<Ancilla>().Where(a => a.Id == AncillaId.Flute).ToList())
                a.Remove();
        if (_putBackOnY != 0 && Game.World.IsPlaying)
        {
            if (Game.Items.Mods.Equipped == null)
                Game.Items[(ItemId)_putBackOnY].Equip();
            _putBackOnY = 0;
        }
    }

    // In the game, the old man lost in the cave is not there for one who has the mirror. He arrives in the middle of the change of rooms:
    // he is put back (or taken away) right after, until Link walks in the room.
    private const RoomId OldMansRoom = RoomId.DeathMountainExpressLower;
    private bool _oldManSet;

    private void OldMan()
    {
        var m = Game.Memory;
        if (Game.World.Module != GameModule.Dungeon || Game.World.Room != OldMansRoom)
        {
            _oldManSet = false;
            return;
        }
        if (_oldManSet || m.follower_indicator != 0)
            return;
        for (int k = 0; k < 16; k++)
            if (Ram[m.sprite_type_offset + k] == (int)SpriteId.LostOldMan && Ram[m.sprite_state_offset + k] is 0 or 9)
                Ram[m.sprite_state_offset + k] = (byte)(_taken("Old Man") ? 0 : 9);
        _oldManSet = m.submodule_index == 0;
    }

    // ---------------------------------------------------------------- those with more to say

    // The dark world's Stumpy gives his item once, whether Link has the shovel, the flute or nothing; what the game
    // has him do with the flute then is over. (In the light world, the boy of the grove.)
    private void Stumpy(Actor a)
    {
        if (a is not Sprite { Subtype2: not 0 } s)
        {
            Run(a, (Flute, (byte)(_hasFlute() ? 2 : 0)));
            return;
        }
        if (!_taken("Stumpy") && s.AiState >= 3)
            (s.AiState, s.Frame) = (0, 0);   // (he had the flute played to him before his item was given)
        Run(a, (Flute, StumpyHeard));
        if (AsTheirRoms)
            Ram[StoryMarks] &= 0xff & ~StumpyIsTree;
    }

    // His item given: a tree for good, or (as in the randomizers) he says thanks, asks for the flute and is a tree only
    // until Link comes back.
    private byte StumpyHeard => Owned("Stumpy", (byte)(AsTheirRoms ? 2 : 3));

    // The Mad Batter halves Link's magic himself, with no item: the magic stays as it is and the seed's item is given.
    private void MadBatter(Actor a)
    {
        bool taken = _taken("Magic Bat");
        int before = _masks.Count;
        Mask(MagicUse, (byte)(taken ? 2 : 0));
        bool done = false;
        try
        {
            a.RunOriginal();
            done = !taken && _masks.Count > before && Ram[MagicUse] == 1;
        }
        finally { Unmask(before); }
        if (done)
        {
            _putBackOnY = Game.Memory.hud_cur_item;   // (the HUD drawn again: the game's showed the magic halved)
            _grant("Magic Bat");
        }
    }
}
