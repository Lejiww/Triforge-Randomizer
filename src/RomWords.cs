using Randomizer.Roms;
using Triforge.Api;

namespace Randomizer;

/// <summary>
/// The texts of the seeds that come from a ROM, as it has them: all the game's, those their authors keep silent, and the
/// ones its game chooses otherwise (the signs before Ganon's Tower and on the pyramid, what Ganon says...).
/// </summary>
internal sealed class RomWords
{
    // The randomizers' own messages.
    private const int GanonUnhurtFalls = 0x18e, GanonUnhurtInTheDark = 0x18f, BridgeSign = 0x190, FishThanks = 0x191, TowerSign = 0x192, GanonSign = 0x193,
        NoBow = 0x194, NoSilversSecondBow = 0x195, NoSilvers = 0x196, SilversSeen = 0x197, Murahdahlas = 0x198;

    private readonly Func<SeedRecord> _seed;
    private readonly Func<string, bool> _taken;
    private readonly Goals _goals;
    private readonly Slots _slots;
    private readonly List<MessageId> _changed = new();
    private readonly Dictionary<int, Message> _added = new();

    private readonly Action<string> _log;

    public RomWords(Func<SeedRecord> seed, Func<string, bool> taken, Goals goals, Slots slots, Action<string> log)
    {
        (_seed, _taken, _goals, _slots, _log) = (seed, taken, goals, slots, log);
        Game.Events.Text.Showing.Subscribe(Say);
        Game.Events.World.SignReading.Subscribe(Read);
        Game.Events.Frame.Ended.Subscribe(_ => Tell());
    }

    private Dictionary<int, string> Texts => _seed()?.Texts is { Count: > 0 } texts ? texts : null;

    /// <summary>The seed says its texts: what shows and what does not is its own.</summary>
    public bool Speaks => Texts != null;

    /// <summary>What Murahdahla says, null: the mod's words.</summary>
    public string OfMurahdahla => Texts?.GetValueOrDefault(Murahdahlas);

    /// <summary>The game's texts back.</summary>
    public void Undo()
    {
        foreach (var (area, x, y) in _putUp)
            Game.World.Overworld.ResetTile(area, x, y);
        _putUp.Clear();
        Game.Rules.Enemies.GroveRabbitSays = null;
        foreach (var id in _changed)
            Game.Texts[id].Reset();
        _changed.Clear();
        AskWhereToStart(false);
    }

    /// <summary>The seed's texts in the game's place.</summary>
    public void Apply()
    {
        PutUp();
        foreach (var (number, text) in Texts ?? new())
            try
            {
                if (number >= RomTexts.FirstAdded)
                {
                    if (_added.TryGetValue(number, out var own))
                        own.Text = text;
                    else
                        _added[number] = Game.Texts.Add(text);
                }
                else if (text.Length > 0 && Game.Texts.Find((MessageId)number) is { } message)
                {
                    message.Text = text;
                    _changed.Add(message.Id);
                }
            }
            catch (FormatException ex)
            {
                _log($"text {number:x} stays the game's: {ex.Message}");   // (a text is no reason not to begin the game)
            }
        Game.Rules.Enemies.GroveRabbitSays = Texts?.ContainsKey(RomTexts.OfTheRabbit) == true ? _added[RomTexts.OfTheRabbit] : null;
        AskWhereToStart(_seed() != null);
    }

    // Where to start from, asked when a file is loaded: the game offers the mountain to whoever has the mirror, the randomizers to
    // whoever helped the old man there, with the mirror or without it. Both questions say the same then, in the words set before.
    private bool _asksForTheOldMan;

    private void AskWhereToStart(bool asTheRandomizers)
    {
        Message two = Game.Texts[MessageId.StartPlaceChoiceTwo], three = Game.Texts[MessageId.StartPlaceChoiceThree];
        if (_asksForTheOldMan)
        {
            two.Reset();
            three.Reset();
        }
        _asksForTheOldMan = asTheRandomizers;
        if (!asTheRandomizers)
            return;
        string without = two.Text, with = three.Text;
        string Words() => _taken("Old Man") ? with : without;
        two.SetText(Words);
        three.SetText(Words);
    }

    // ---- the signs ------------------------------------------------------------------------------------------------
    // Those the ROMs put up: before the broken bridge of Death Mountain, and in the world as it is before Ganon's Tower
    // and by the pyramid's statue (a peg on its left). In Archipelago's inverted world, one more for the flute's players.
    private const int SignTile = 0x101, Peg = 0x5c5;
    private static readonly (AreaId Area, int X, int Y, int Tile)[] s_always = { ((AreaId)0x05, 12, 28, SignTile) },
        s_upright = { ((AreaId)0x43, 40, 10, SignTile), ((AreaId)0x5b, 27, 15, SignTile), ((AreaId)0x5b, 26, 15, Peg) },
        s_inverted = { ((AreaId)0x58, 34, 28, SignTile) };
    private readonly List<(AreaId Area, int X, int Y)> _putUp = new();

    private void PutUp()
    {
        if (_seed() is not { Rules.AsTheirRoms: true } seed)
            return;
        var signs = seed.Rules.Start != StoryStart.Inverted ? s_always.Concat(s_upright) : seed.Origin == SeedOrigin.Archipelago ? s_always.Concat(s_inverted) : s_always;
        foreach (var (area, x, y, tile) in signs)
        {
            Game.World.Overworld.SetTile(area, x, y, tile);
            _putUp.Add((area, x, y));
        }
    }

    // In a large area, the sign of the quarter Link is in.
    private void Read(SignArgs sign)
    {
        if (Texts == null)
            return;
        int quarter = (int)sign.Area.Id + (sign.East ? 1 : 0) + (sign.South ? 8 : 0);
        int added = quarter switch { 0x05 => BridgeSign, 0x44 or 0x1b => TowerSign, 0x5b or 0x1c => GanonSign, _ => 0 };
        if (_added.TryGetValue(added, out var own))
            sign.Message = own;
        else if (Game.World.Areas[(AreaId)quarter].SignMessage is { } its)
            sign.Message = its;
    }

    // ---- a dungeon's item found -----------------------------------------------------------------------------------
    private static readonly Dictionary<int, string> kDungeons = new()
    {
        [1] = "Hyrule Castle", [2] = "Eastern Palace", [3] = "Desert Palace", [4] = "Castle Tower", [5] = "Swamp Palace", [6] = "Dark Palace", [7] = "Misery Mire",
        [8] = "Skull Woods", [9] = "Ice Palace", [10] = "Tower of Hera", [11] = "Thieves Town", [12] = "Turtle Rock", [13] = "Ganons Tower",
    };

    private readonly Message _found = Game.Texts.Add("...");
    private int _tellIn;

    /// <summary>
    /// A dungeon's item found: a text says which and whose, once Link no longer holds it up. False: a seed that tells it
    /// otherwise (the mod's own).
    /// </summary>
    public bool Found(string item)
    {
        if (_seed()?.Rules is not { AsTheirRoms: true } rules)
            return false;
        if (DungeonItems.Of(item) is not { } its)
            return true;
        var (kind, words) = its.Kind switch
        {
            "Key" => (DungeonItemKinds.SmallKeys, "This is a[2]small key to"), Roms.RomItems.Ring => (DungeonItemKinds.SmallKeys, "This is a[2]key ring to"),
            "BigKey" => (DungeonItemKinds.BigKeys, "Oh look! it's[2]the big key of"),
            "Map" => (DungeonItemKinds.Maps, "You have found[2]the map of"), _ => (DungeonItemKinds.Compasses, "You have found[2]the compass of"),
        };
        if (!rules.Announced.HasFlag(kind))
            return true;
        string text = $"{words}[3]{(DungeonItems.IsHere(its.Dungeon) ? "this dungeon" : kDungeons[its.Dungeon])}";
        _found.Text = rules.InCapitals ? text.ToUpperInvariant() : text;
        _tellIn = 2;
        return true;
    }

    private void Tell()
    {
        if (_tellIn == 0 || !Game.World.IsPlaying || Game.Memory.link_pose_for_item != 0 || Game.Memory.flag_is_link_immobilized != 0)
            return;
        if (--_tellIn == 0)
            _found.Show();
    }

    // ---- the words chosen otherwise -------------------------------------------------------------------------------
    private void Say(MessageShowingArgs e)
    {
        if (Texts is not { } texts || !e.Message.IsGame)
            return;
        int number = Chosen((int)e.Message.Id);
        if (number < 0 || texts.TryGetValue(number, out var text) && text.Length == 0)
            e.Skip = true;
        else if (number != (int)e.Message.Id && text != null)
            e.Text = text;
    }

    private const int SahasrahlasRoom = 0x105, SahasrahlaHappy = 0x31, SahasrahlaGave = 3;
    private const int BombShopAsks = 0x117, BombShopSells = 0x118;

    // The number of the text shown for a message of the game's, -1: none.
    private int Chosen(int message)
    {
        switch (message)
        {
            case 0x16f when _goals.GanonUnhurt:
                return GanonUnhurtFalls;
            case 0x170:
                return _goals.GanonUnhurt ? GanonUnhurtInTheDark : !Game.Items[ItemId.Bow].Has ? NoBow : _slots.HasSilverArrows ? SilversSeen
                    : _seed().Rules.SecondBow is { Length: > 0 } second && _taken(second) ? NoSilversSecondBow : NoSilvers;
            case 0x176 when !Game.World.IsIndoors:
                return FishThanks;
            case BombShopAsks when (Game.Memory.link_has_crystals & 5) == 5:
                return BombShopSells;
            // (Sahasrahla only talks of the green pendant, and of its reward when he gives it)
            case 0x30 or 0x31 or 0x32 or 0x34 or 0x37 or 0x38 or 0x39 when Game.World.Room is { } room && (int)room == SahasrahlasRoom && !Gives():
                return (Game.Memory.link_which_pendants & 4) != 0 ? SahasrahlaHappy : -1;
        }
        return message;
    }

    private static bool Gives() => Game.Actors.Any(a => a is Sprite { IsAlive: true } s && (int)s.GameType == 0x16 && s.AiState == SahasrahlaGave);
}
