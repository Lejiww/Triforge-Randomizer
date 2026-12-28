using Randomizer.Alttpr;
using Randomizer.Makers;
using Randomizer.Options;

namespace Randomizer.Tracking;

using Items = Alttpr.Items;

/// <summary>
/// Where Link can go in a seed of alttpr.com whose doors are the game's: by the site's own rules. They ask what some places
/// hold and who waits in the bosses' rooms; when the player has not seen it, the rules are asked again with each answer there
/// can be: the same each time, it is sure, else it depends on something not seen yet.
/// </summary>
internal sealed class SiteLogic : Logic
{
    private const int MostTimes = 600;
    private readonly List<(World World, Items Items)> _worlds = new();
    private readonly Dictionary<Id, int> _left = new();
    private readonly SeedRecord _record;
    private readonly Sight _sight;

    // what was answered this time, in order, and which answers may still be another
    private readonly List<(string Asked, bool Answer, bool Open)> _said = new();
    private int _at;

    public SiteLogic(SeedRecord record, SeedLogic logic, Sight sight)
    {
        (_record, _sight) = (record, sight);
        foreach (var (settings, strict) in logic.Site.Select((s, i) => (s, i == 0)))
        {
            var (world, items) = Known(settings, strict);
            _worlds.Add((world, items));
            if (record.Rules.GanonCrystalsHidden && logic.Site.Count == 1)
                _worlds.Add(Known(settings, false));
        }
    }

    public override Reach OfDoor(string door) => Reach.Yes;

    public override Reach Of(string place)
    {
        bool yes = false, no = false;
        foreach (var (world, items) in _worlds)
            if (world.Locations.Find(place) is { } location)
                Ask(() => location.CanAccess(Swept(world, items)), ref yes, ref no);
            else
                yes = no = true;
        return yes && no ? Reach.Maybe : yes ? Reach.Yes : Reach.No;
    }

    // ---- the world as it is known ---------------------------------------------------------------------------------------
    private (World, Items) Known(OptionSet settings, bool strict)
    {
        var rules = _record.Rules;
        var asked = AlttprMaker.Asked(settings);
        string Crystals(int count) => (rules.GanonCrystalsHidden ? strict ? 7 : 0 : count).ToString();
        asked["crystals"] = new System.Text.Json.Nodes.JsonObject { ["ganon"] = Crystals(rules.GanonCrystals), ["tower"] = Crystals(rules.TowerCrystals) };
        var world = SiteSeed.Empty(asked, new Dice(new Gen.Rng(1)), settings["customizer"].Length > 0);
        world.Believes = (place, item) => Believes(place, item);

        var pool = world.DungeonPool().GroupBy(i => i.Id).ToDictionary(g => g.Key, g => g.Count());
        foreach (var place in world.Locations.List.Where(l => !l.IsPrize || l.Spot != Spot.PrizeEvent))
        {
            bool sign = place.Spot == Spot.Medallion;
            string held = !sign ? _sight.Held.GetValueOrDefault(place.Name)
                : (place.Name.StartsWith("Misery") ? _sight.Mire : _sight.TurtleRock) is not Archipelago.Thing.Nothing and var medallion ? medallion.ToString() : null;
            place.Unseen = held == null;
            place.SetItem(held != null && Enum.TryParse<Id>(held, out var id) ? world.Item(id) : null);
        }
        foreach (var (region, level) in World.Fights)
            if (_record.Bosses.Count > 0)
                world.GetRegion(region).SetBoss(BossOf(world, region, level), level);

        var items = new Items();
        if (world.Text("mode.state") != "standard" || _sight.Zelda)
            items.Add(world.Item(Id.RescueZelda));
        var had = new Dictionary<Id, int>();
        foreach (string name in _sight.Items)
            if (Enum.TryParse<Id>(name, out var id) && Enum.IsDefined(id))
            {
                had[id] = had.GetValueOrDefault(id) + 1;
                items.Add(world.Item(id));
            }
        // (the site tells the sword of the uncle from the others)
        if (!items.Has(Id.UncleSword) && items.HasSword())
            items.Remove(Id.ProgressiveSword).Add(world.Item(Id.UncleSword));
        // (a key for any door is one for each dungeon)
        for (int i = had.GetValueOrDefault(Id.KeyGK); i > 0; i--)
            foreach (var key in pool.Keys.Where(k => k.ToString().StartsWith("Key") && k != Id.KeyGK))
                items.Add(world.Item(key));
        if (_sight.Agahnim1)
            items.Add(world.Item(Id.DefeatAgahnim));

        // (customized, there may be more of them than the dungeons have)
        foreach (var (id, count) in pool)
            _left[id] = (world.Text("difficulty") == "custom" ? 99 : count) - had.GetValueOrDefault(id)
                - _sight.Held.Count(h => !_sight.Taken.Contains(h.Key) && Enum.TryParse<Id>(h.Value, out var seen) && seen == id);
        return (world, items);
    }

    // Who waits there; not seen: what all of them would let by is sure, what none would is not.
    private Boss BossOf(World world, string region, string level)
    {
        string place = level.Length > 0 ? region + " " + level : region;
        if (_sight.Bosses.TryGetValue(place, out string seen) && world.Bosses.TryGetValue(seen, out var boss))
            return boss;
        var there = world.GetRegion(region);
        var able = world.Bosses.Values.Where(b => there.CanPlaceBoss(b.Name, level)).ToList();
        return new Boss("?", "?", (locations, items) =>
        {
            int beaten = able.Count(b => b.CanBeat(items, locations));
            return beaten == able.Count || beaten > 0 && Answer("boss " + place + string.Join(",", able.Where(b => b.CanBeat(items, locations)).Select(b => b.Name)));
        });
    }

    // What is only an errand, and what is always for sale, is as good as had.
    private Items Swept(World world, Items items)
    {
        var all = items.Copy();
        var errands = world.Locations.List.Where(l => l.Spot == Spot.PrizeEvent && l.HasItem() && l.Name is not ("Agahnim" or "Agahnim 2" or "Ganon")).ToList();
        bool keys = world.On("rom.genericKeys"), arrows = world.On("rom.rupeeBow");
        for (bool more = true; more;)
        {
            more = errands.RemoveAll(e =>
            {
                bool can = !all.Has(e.Item.Id) && e.CanAccess(all);
                if (can)
                    all.Add(e.Item);
                return can;
            }) > 0;
            foreach (var (sold, wanted) in new[] { (Id.ShopKey, keys), (Id.ShopArrow, arrows) })
                if (wanted && !all.Has(sold) && Sells(world, all, sold))
                {
                    all.Add(world.Item(sold));
                    more = true;
                }
        }
        return all;
    }

    // Whether a shop one can go to sells it for ever.
    private bool Sells(World world, Items items, Id what)
    {
        bool unseen = false;
        foreach (var shop in world.Shops.Where(s => s.Kind == ShopKind.Plain))
        {
            if (!shop.CanAccess(items))
                continue;
            var known = _record.Shops.Find(s => s.Room == shop.Room && s.Door == shop.Door - 1);
            if (known == null)
                continue;
            if (!_sight.Shops.Contains(Ways.NameOf(known, _record)))
                unseen = true;
            else if (known.Slots.Exists(s => s.Max == 0 && s.Item == (what == Id.ShopKey ? "Small Key (Universal)" : "Single Arrow")))
                return true;
        }
        return unseen && Answer("sold " + what);
    }

    // ---- the answers ----------------------------------------------------------------------------------------------------
    private void Ask(Func<bool> rule, ref bool yes, ref bool no)
    {
        _said.Clear();
        for (int times = 0; !(yes && no); times++)
        {
            _at = 0;
            if (times == MostTimes)
            {
                yes = no = true;
                break;
            }
            if (rule())
                yes = true;
            else
                no = true;
            // the last answer that may be another is, and what came after it is asked again
            while (_said.Count > 0 && !_said[^1].Open)
                _said.RemoveAt(_said.Count - 1);
            if (_said.Count == 0)
                break;
            _said[^1] = (_said[^1].Asked, true, false);
        }
    }

    private bool Answer(string asked)
    {
        for (int i = 0; i < _at; i++)
            if (_said[i].Asked == asked)
                return _said[i].Answer;
        if (_at == _said.Count)
            _said.Add((asked, false, true));
        return _said[_at++].Answer;
    }

    // Whether a place not seen yet holds this item: never what is all found, nor two things at once.
    private bool Believes(Location place, Item item)
    {
        string mark = "|" + item.Name, at = place.Name + "|";
        for (int i = 0; i < _at; i++)
            if (_said[i].Asked == place.Name + mark)
                return _said[i].Answer;
        int most = place.Spot == Spot.Medallion ? 1 : _left.GetValueOrDefault(item.Id);
        for (int i = 0; i < _at; i++)
            if (_said[i].Answer && _said[i].Asked.StartsWith(at) || most <= 0)
                return false;
            else if (_said[i].Answer && _said[i].Asked.EndsWith(mark) && place.Spot != Spot.Medallion)
                most--;
        return most > 0 && Answer(place.Name + mark);
    }
}
