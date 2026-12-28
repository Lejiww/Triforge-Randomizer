using Triforge.Api;

namespace Randomizer;

/// <summary>
/// The items that share a place of the game's item menu, both kept once found, as the randomizers do: the two
/// boomerangs, the mushroom and the magic powder, the shovel and the flute, the bow and the silver arrows. The game knows one value for each place and
/// forgets the item that was there; the mod remembers every one found in the game file and shows the one chosen.
/// <list type="bullet">
/// <item>In the game's item menu, Y on one of these places shows its other item (alttpr's way).</item>
/// <item>The other item is on the mods' page of the menu too (and in any menu that lists the mods' items): chosen
/// there, it takes the place.</item>
/// </list>
/// The mushroom given to the witch is gone, the powder found stays; the flute the bird knows still calls it after the
/// shovel was in hand.
/// </summary>
internal sealed class Slots
{
    [Flags]
    private enum Owned
    {
        None = 0, Boomerang = 1, RedBoomerang = 2, Mushroom = 4, Powder = 8, Shovel = 16, Flute = 32,
        /// <summary>The flute was played at Kakariko's weathervane: the bird comes.</summary>
        BirdCalled = 64,
        /// <summary>The silver arrows, found before a bow or with it.</summary>
        SilverArrows = 128,
        /// <summary>A bow, which shoots the wooden ones.</summary>
        Bow = 256,
    }

    // One place of the item menu: its byte of the game file, its item on the menu, its two items (value, name).
    private sealed record Place(int Address, ItemId Item, Owned First, Owned Second, string FirstName, string SecondName);

    private static readonly Place kBoomerangs = new(0xf341, ItemId.Boomerang, Owned.Boomerang, Owned.RedBoomerang, "BLUE    BOOM    ", "RED     BOOM    ");
    private static readonly Place kMushroom = new(0xf344, ItemId.Mushroom, Owned.Mushroom, Owned.Powder, "MUSHROOM        ", "MAGIC   POWDER  ");
    private static readonly Place kFlute = new(0xf34c, ItemId.Flute, Owned.Shovel, Owned.Flute, "SHOVEL          ", "FLUTE           ");
    private static readonly Place kBow = new(0xf340, ItemId.Bow, Owned.Bow, Owned.SilverArrows, "BOW &   ARROWS  ", "SILVER  ARROWS  ");
    private static readonly Place[] kPlaces = { kBoomerangs, kMushroom, kFlute }, kSwapped = { kBoomerangs, kMushroom, kFlute, kBow };

    private const int WitchsRoom = 0x109, WitchHasMushroom = 0x80;   // save_dung_info's word and bit

    private readonly ModContext _ctx;
    private readonly OtherItem[] _others;
    private Owned _owned;
    private bool _playing;
    private bool _yDown, _yAlone;   // Y pressed in the item menu, nothing else since

    private readonly Func<ItemPowers> _powers;   // (null: a seed of the mod's own generator, where the bow turns to silver for good)

    public Slots(ModContext ctx, Func<ItemPowers> powers)
    {
        (_ctx, _powers) = (ctx, powers);
        _others = kSwapped.Select(p => ctx.RegisterItem(new OtherItem(this, p))).ToArray();
    }

    private static byte[] Ram => Game.Memory.g_ram;

    private static Owned Of(string item) => item switch
    {
        "Boomerang" => Owned.Boomerang,
        "RedBoomerang" => Owned.RedBoomerang,
        "Mushroom" => Owned.Mushroom,
        "Powder" => Owned.Powder,
        "Shovel" => Owned.Shovel,
        "OcarinaInactive" or "Flute" => Owned.Flute,
        "OcarinaActive" => Owned.Flute | Owned.BirdCalled,
        "SilverArrowUpgrade" => Owned.SilverArrows,
        _ => Owned.None,
    };

    /// <summary>
    /// A game file starts or a state is loaded: what it owns, as the file keeps it and as its seed says
    /// (<paramref name="found"/>: the items of the locations taken, those Link started with), so that a file that
    /// does not say what it owns gets it from what was found. Null: no seed, the game is the original's.
    /// </summary>
    public void Read(IEnumerable<string> found)
    {
        _playing = found != null;
        _owned = Owned.None;
        _yDown = false;
        if (!_playing)
            return;
        _owned = (Owned)_ctx.FileData.Get("Slots", 0);
        foreach (var item in found)
            _owned |= Of(item);
        _ctx.FileData.Set("Slots", (int)_owned);
    }

    /// <summary>What a new game starts with, as the randomizers' save says it: the places that hold two items, the bows.</summary>
    public void StartWith(int shared, int bows)
    {
        var had = Owned.None;
        foreach (var (bit, what) in new[] { (0x80, Owned.Boomerang), (0x40, Owned.RedBoomerang), (0x28, Owned.Mushroom), (0x10, Owned.Powder), (0x04, Owned.Shovel),
                     (0x02, Owned.Flute), (0x01, Owned.Flute | Owned.BirdCalled) })
            if ((shared & bit) != 0)
                had |= what;
        had |= ((bows & 0x80) != 0 ? Owned.Bow : 0) | ((bows & 0x40) != 0 ? Owned.SilverArrows : 0);
        if ((had & Owned.SilverArrows) != 0 && _powers() is { } p)
            SilverChosen = !p.SilversOnlyAtGanon && Game.Items[ItemId.Bow].Level >= 3;
        Own(had);
    }

    /// <summary>Link got an item of the seed.</summary>
    public void Got(string item)
    {
        if (item == "SilverArrowUpgrade" && !Has(Owned.SilverArrows) && _powers() is { } p)
            SilverChosen = !p.SilversOnlyAtGanon && ((p.SilversEquip & 1) != 0 || Game.Items[ItemId.Bow].Level == 0);   // (a bow found after them is silver)
        Own(Of(item));
    }

    private void Own(Owned what)
    {
        if ((_owned & what) == what)
            return;
        _owned |= what;
        _ctx.FileData.Set("Slots", (int)_owned);
    }

    // The mushroom is the witch's once given to her.
    private bool Has(Owned what) =>
        (_owned & what) != 0 && !(what == Owned.Mushroom && (Game.Memory.Get_save_dung_info(WitchsRoom) & WitchHasMushroom) != 0);

    private bool HasBoth(Place p) => p == kBow ? CanSwapBow : Has(p.First) && Has(p.Second);

    // The place shows its second item.
    private static bool Second(Place p) => p == kBow ? Ram[p.Address] >= 3 : Ram[p.Address] != 1;

    private byte ValueOf(Place p, bool second) => (byte)(!second ? 1 : p == kFlute && Has(Owned.BirdCalled) ? 3 : 2);

    /// <summary>The flute is Link's, whatever its place shows (the grove's boy is gone).</summary>
    public bool HasFlute => Has(Owned.Flute);
    /// <summary>Link has the silver arrows, with or without a bow.</summary>
    public bool HasSilverArrows => Has(Owned.SilverArrows);

    /// <summary>After each frame of the game, its memory as the game left it.</summary>
    public void Frame()
    {
        if (!_playing || Game.World.Module is not (GameModule.Dungeon or GameModule.Overworld or GameModule.OverworldSpecial or GameModule.Interface))
            return;
        foreach (var p in kPlaces)
        {
            int now = Ram[p.Address];
            if (now != 0)
                Own(now == 1 ? p.First : now == 3 && p == kFlute ? p.Second | Owned.BirdCalled : p.Second);
            if (now == 0 && (Has(p.First) || Has(p.Second)))
                Ram[p.Address] = ValueOf(p, p == kMushroom ? !Has(p.First) : Has(p.Second));   // (the powder back once the witch has the mushroom)
            else if (now == 2 && ValueOf(p, true) == 3)
                Ram[p.Address] = 3;
        }
        SilverBow();
        SwapInMenu();
        FollowChoice();
    }

    // ---- the two bows ----------------------------------------------------------------------------------------------
    // The silver arrows chosen, on the bow's place; some seeds only let them fly where Ganon is.
    private bool SilverChosen { get => _ctx.FileData.Get("Silver", false); set => _ctx.FileData.Set("Silver", value); }
    private bool _atGanon;

    private static bool AtGanon => (int?)Game.World.Room == 0;

    private bool CanSwapBow => _powers() is { } p && Has(Owned.SilverArrows) && Game.Items[ItemId.Bow].Level > 0 && (!p.SilversOnlyAtGanon || AtGanon);

    private void SilverBow()
    {
        var bow = Game.Items[ItemId.Bow];
        if (_powers() is not { } p)
        {
            if (Has(Owned.SilverArrows) && bow.Level is 1 or 2)
                bow.Level += 2;
            return;
        }
        if (bow.Level >= 3 && !Has(Owned.SilverArrows))
        {
            Own(Owned.SilverArrows);
            SilverChosen = !p.SilversOnlyAtGanon && (p.SilversEquip & 1) != 0;
        }
        bool there = AtGanon;
        if (there && !_atGanon && (p.SilversEquip & 2) != 0)
            SilverChosen = true;
        else if (!there && p.SilversOnlyAtGanon && SilverChosen)
            SilverChosen = false;
        _atGanon = there;
        if (Has(Owned.SilverArrows) && bow.Level > 0 && bow.Level >= 3 != SilverChosen)
            bow.Level += SilverChosen ? 2 : -2;
    }

    // The place shows its other item.
    private void Swap(Place p)
    {
        if (p == kBow)
        {
            // (not while an arrow flies)
            if (HasBoth(p) && !Enumerable.Range(0, 10).Any(k => Game.Memory.ancilla_type[k] == 9))
            {
                SilverChosen = !SilverChosen;
                SilverBow();
            }
        }
        else if (HasBoth(p))
            Ram[p.Address] = ValueOf(p, Ram[p.Address] == 1);
    }

    /// <summary>
    /// After a frame of play, the ROMs' own quick swap: L and R take the item before and after the one in hand. Pressing one while the
    /// other is held goes back to the item and shows the other one of its pair (or the next bottle); while one stays held, each new press only
    /// does that. Both at once do it straight away.
    /// </summary>
    public void QuickSwap()
    {
        var m = Game.Memory;
        bool left = (m.filtered_joypad_L & 0x20) != 0, right = (m.filtered_joypad_L & 0x10) != 0;
        if (!left && !right || m.hud_cur_item == 0 || !Game.World.IsPlaying || Game.Items.Mods.Equipped != null)
            return;
        bool pair = true;
        if (left != right)
        {
            pair = (m.joypad1L_last & (left ? 0x10 : 0x20)) != 0;
            if (!pair)
                _paired = false;
            if (!_paired)
                Next(right ? 1 : -1);
        }
        if (pair)
        {
            _paired = true;
            SwapInHand();
        }
        m.sound_effect_2 = 32;
    }

    private bool _paired;   // the pair was changed since one of the two is held

    // The item after or before the one in hand, of those Link has.
    private static void Next(int by)
    {
        const int Last = (int)ItemId.Mirror;
        int at = Game.Memory.hud_cur_item;
        for (int n = 1; n < Last; n++)
        {
            at = (at - 1 + by + Last) % Last + 1;
            if ((ItemId)at == ItemId.Bottle ? Game.Memory.link_item_bottle_index is > 0 and var bottle && Game.Items.Bottles[bottle - 1].Equip()
                : Game.Items[(ItemId)at].Has && Game.Items[(ItemId)at].Equip())
                return;
        }
    }

    // The item in hand gives its place to the other one of its pair; a bottle, to the next one.
    private void SwapInHand()
    {
        var m = Game.Memory;
        if (kSwapped.FirstOrDefault(p => (int)p.Item == m.hud_cur_item) is { } place)
        {
            if (!HasBoth(place))
                return;
            Swap(place);
            Game.Items[place.Item].Equip();
        }
        else if (m.hud_cur_item == (int)ItemId.Bottle)
        {
            var bottles = Game.Items.Bottles;
            for (int i = 0; i < bottles.Count - 1; i++)
                if (bottles[(m.link_item_bottle_index + i) % bottles.Count] is { Content: not BottleContent.None } next)
                {
                    next.Equip();
                    break;
                }
        }
    }

    // Y pressed and let go in the game's item menu (with a direction, it moves the item instead: the game's L / R
    // switching), the cursor on one of the shared places.
    private void SwapInMenu()
    {
        var m = Game.Memory;
        bool menu = Game.World.Module == GameModule.Interface && m.submodule_index == 1 && m.overworld_map_state == 4 && Game.Items.Mods.Equipped == null;
        bool y = (m.joypad1H_last & 0x40) != 0, other = (m.joypad1H_last & 0xbf) != 0 || m.joypad1L_last != 0;
        if (!menu)
            _yAlone = false;
        else if (y && !_yDown)
            _yAlone = !other;
        else if (y && other)
            _yAlone = false;
        else if (!y && _yDown && _yAlone && kSwapped.FirstOrDefault(p => (int)p.Item == m.hud_cur_item) is { } place && HasBoth(place))
        {
            Swap(place);
            m.timer_for_flashing_circle = 16;
            m.sound_effect_2 = 32;   // the cursor's sound
        }
        _yDown = y;
    }

    // The mods' page (and the menus that list the mods' items): each pair's other item, there while both are Link's; chosen
    // there, it takes its pair's place on Y as soon as Link walks around.
    private void FollowChoice()
    {
        var mods = Game.Items.Mods;
        foreach (var other in _others)
        {
            bool both = HasBoth(other.Place);
            if (both && !mods.Has(other))
            {
                mods.Give(other);
                Tell(other.Place);
            }
            else if (!both && mods.Has(other))
                mods.Take(other);
        }
        if (Game.World.IsPlaying && mods.Equipped is OtherItem chosen)
            Choose(chosen.Place);
    }

    private void Choose(Place p)
    {
        Swap(p);
        Game.Items[p.Item].Equip();
    }

    // Both items of a place found: how to change, once per place and game file.
    private void Tell(Place p)
    {
        // (short: a card is narrow; the button as the player's own controller or keyboard names it)
        string title = p == kBow ? "Silver arrows" : p == kBoomerangs ? "Two boomerangs" : p == kMushroom ? "Mushroom, powder" : "Shovel and flute";
        string y = Game.Controls.ConnectedControllers().Count > 0 ? Game.Controls.Controller(Buttons.Y)?.Name
            : OperatingSystem.IsAndroid() ? null : Game.Controls.Keyboard(Buttons.Y) is { } key ? key.Name + " key" : null;
        Game.Ui.Notifications.Show(IconOf(p, !Second(p)), 0, title, $"Item menu, {y ?? "Y"}: swap");
    }

    private readonly Dictionary<(ItemId, int), ModImage> _icons = new();

    private ModImage IconOf(Place p, bool second)
    {
        int level = p == kBow ? second ? 4 : 2 : second ? 2 : 1;
        return _icons.TryGetValue((p.Item, level), out var icon) ? icon
            : _icons[(p.Item, level)] = Game.Items[p.Item].IconAt(level, fromGameData: true);
    }

    /// <summary>The item of a pair its place does not show now.</summary>
    private sealed class OtherItem : ModItemType
    {
        private readonly Slots _slots;
        public readonly Place Place;

        public OtherItem(Slots slots, Place place) => (_slots, Place) = (slots, place);

        private bool Second => !Slots.Second(Place);   // (the one its place does not show)

        public override string Id => "Other" + Place.Item;
        public override string Name => Second ? Place.SecondName : Place.FirstName;
        public override ModImage Icon => _slots.IconOf(Place, Second);
        public override int Cooldown => 0;
        public override void Use(ItemUse use) => _slots.Choose(Place);
    }
}
