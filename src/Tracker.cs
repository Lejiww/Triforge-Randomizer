using Microsoft.Xna.Framework.Input;
using Randomizer.Tracking;
using Triforge.Api;

namespace Randomizer;

/// <summary>Where Link can go, worked out from what he has seen: every place left on the map, every door not tried, every other way in.</summary>
internal sealed record Answers(IReadOnlyDictionary<string, Reach> Places, IReadOnlyDictionary<string, Reach> Doors)
{
    public Reach Of(string place) => Places.GetValueOrDefault(place, Reach.Maybe);
    public Reach OfDoor(string door) => Doors.GetValueOrDefault(door, Reach.Maybe);
}

/// <summary>
/// The automatic tracker of the seed played: what is left of it on the map, from what the player saw and nothing else
/// (<see cref="Discoveries"/>). What takes time is worked out beside the game.
/// </summary>
internal sealed class Tracker
{
    private readonly ModContext _ctx;
    private readonly Func<SeedRecord> _seed;
    private readonly Func<Seed> _file;
    private readonly Discoveries _seen;
    private readonly Func<object> _changes;

    private SeedRecord _of;
    private object _asOf;
    private Task<Spots> _spots;
    private Task<Answers> _answers;

    /// <summary>What opens it, and closes it: a key and a button of its own, the player's to change (options, Change buttons).</summary>
    public ModControl Control { get; }

    /// <param name="file">The file of the seed played.</param>
    /// <param name="changes">Another value each time Link has something more.</param>
    public Tracker(ModContext ctx, Func<SeedRecord> seed, Func<Seed> file, Discoveries seen, Func<object> changes)
    {
        (_ctx, _seed, _file, _seen, _changes) = (ctx, seed, file, seen, changes);
        Light = new(false);
        Dark = new(true);
        Control = ctx.AddControl("tracker", "Open the tracker", "The map of what is left of the seed you play.",
            ControlInput.OfKey(Keys.Tab), ControlInput.OfController("L2"));
    }

    /// <summary>The seed it is of.</summary>
    public SeedRecord Seed => _of;

    public WorldPicture Light { get; private set; }
    public WorldPicture Dark { get; private set; }

    /// <summary>What the player has and saw.</summary>
    public Sight Sight { get; private set; }

    /// <summary>The squares of the map, null while they are being placed.</summary>
    public List<MapSpot> Squares { get; private set; }

    /// <summary>The places behind a door not found yet.</summary>
    public int Hidden { get; private set; }

    /// <summary>Another number each time what is on the map changed.</summary>
    public int Version { get; private set; }

    /// <summary>The world's pictures are to be made again (their colors, another seed).</summary>
    public void Repaint() => (Light, Dark) = (new(false), new(true));

    /// <summary>What the player wrote on a square, null for nothing; and writes it.</summary>
    public string MarkOn(MapSpot spot) => _seen.MarkOn(spot.Key);
    public void Mark(MapSpot spot, string mark) => _seen.Mark(spot.Key, mark);

    /// <summary>Brings it up to date.</summary>
    public void Refresh()
    {
        if (_seed() is not { } seed)
            return;
        if (_of != seed)
        {
            (_of, _asOf, Squares) = (seed, null, null);
            var logic = SeedLogic.Of(seed, _file());
            _spots = Task.Run(() => new Spots(seed, seed.Entrances == null ? null : Logic.Make(seed, logic, new()).Ways, Checks.Of(seed)));
            Repaint();
        }
        var now = (_seen.Version, _changes());
        if (!_spots.IsCompleted || now.Equals(_asOf))
            return;
        if (_spots.IsFaulted)
        {
            if (_asOf == null)
                _ctx.Log($"the tracker's map: {_spots.Exception.InnerException}");
            (_asOf, Squares) = (now, []);
            Sight = _seen.Now();
            return;
        }
        (_asOf, _answers) = (now, null);
        Sight = _seen.Now();
        (Squares, var hidden) = _spots.Result.See(Sight);
        Hidden = hidden.Count(place => !Sight.Taken.Contains(place));
        Version++;
    }

    /// <summary>Where Link can go; null while it is being worked out (it begins when it is asked).</summary>
    public Answers Ask()
    {
        if (Squares == null)
            return null;
        if (_answers == null)
        {
            var (seed, sight, squares, logic) = (_of, Sight, Squares, SeedLogic.Of(_of, _file()));
            _answers = Task.Run(() =>
            {
                var rules = Logic.Make(seed, logic, sight);
                return new Answers(squares.SelectMany(s => s.Places).Where(p => !sight.Taken.Contains(p)).Distinct().ToDictionary(p => p, rules.Of),
                    squares.Select(s => s.Door ?? s.Way).Where(d => d != null).Distinct().ToDictionary(d => d, rules.OfDoor));
            });
            _answers.ContinueWith(t => _ctx.Log($"the tracker's \"Where can I go?\": {t.Exception.InnerException}"), TaskContinuationOptions.OnlyOnFaulted);
        }
        return !_answers.IsCompleted ? null : _answers.IsFaulted ? s_unknown : _answers.Result;
    }

    private IReadOnlyList<ItemPlace> _told;
    private (int Version, Answers Answers) _toldOf;

    /// <summary>The places of the map with what is known of each, for the other mods (Game.Items.Places); null while they are being placed.</summary>
    public IReadOnlyList<ItemPlace> Places()
    {
        Refresh();
        if (Squares == null)
            return null;
        var now = (Version, Ask());
        if (_told != null && now.Equals(_toldOf))
            return _told;
        _toldOf = now;
        // (a door found that leads to places of another square has none of its own)
        return _told = Squares.SelectMany(s => s.Places.Select(p => new ItemPlace
        {
            Name = p, Spot = s.Name, IsDarkWorld = s.Dark, X = s.X, Y = s.Y, IsTaken = Sight.Taken.Contains(p), SeenItem = Sight.Seen.TryGetValue(p, out string item) && item != "" ? item : null,
            Reach = now.Item2 == null || Sight.Taken.Contains(p) ? PlaceReach.Unknown : now.Item2.Of(p) switch { Reach.Yes => PlaceReach.Yes, Reach.No => PlaceReach.No, _ => PlaceReach.Maybe },
        })).DistinctBy(p => p.Name).ToList();
    }

    private static readonly Answers s_unknown = new(new Dictionary<string, Reach>(), new Dictionary<string, Reach>());
}
