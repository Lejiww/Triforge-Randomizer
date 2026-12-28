using System.Text.Json;
using Randomizer.Makers;
using Triforge.Api;

namespace Randomizer;

/// <summary>Seeds for the players of a server: how each PC makes them - never the seeds themselves.</summary>
internal sealed class SharedSeed
{
    /// <summary>The randomizer whose rules make it.</summary>
    public string Randomizer { get; set; } = "";
    public List<int> Code { get; set; } = new();
    /// <summary>The settings, as a seed's file has them: one a world.</summary>
    public List<JsonElement> Settings { get; set; } = new();
    /// <summary>The multiworld's players, in their worlds' order, each name once; empty: the same seed for everybody.</summary>
    public List<string> Players { get; set; } = new();
    /// <summary>Whose world each is (<see cref="PlayerSettings.Key"/>): two players may have the same name.</summary>
    public List<string> Keys { get; set; } = new();
    /// <summary>The multiworld's name, as its seeds have it, or the seed's own.</summary>
    public string Hash { get; set; } = "";
}

/// <summary>What a player wants of their own world in the multiworlds to come.</summary>
internal sealed class PlayerSettings
{
    /// <summary>Drawn once on the player's device: who they are whatever their name, and when they come back.</summary>
    public string Key { get; set; } = "";
    public JsonElement Settings { get; set; }
}

/// <summary>An item that lies in one world and is another player's.</summary>
internal sealed class CrossedItem
{
    /// <summary>The world it was found in, from 0.</summary>
    public int From { get; set; }
    /// <summary>Whose it is, from 0.</summary>
    public int To { get; set; }
    public string Item { get; set; } = "";
    public string Location { get; set; } = "";
    /// <summary>One place gives its item once, however many times it is told.</summary>
    public string Key => $"{From}:{Location}";
}

/// <summary>What a player's game says of its multiworld: all it found for the others when it comes, then what it finds.</summary>
internal sealed class WorldNews
{
    public string Hash { get; set; } = "";
    public int World { get; set; }
    public string Name { get; set; } = "";
    public bool Comes { get; set; }
    public bool Finished { get; set; }
    public List<CrossedItem> Found { get; set; } = new();
}

/// <summary>What the server gives a player of a multiworld: items of theirs, who has finished.</summary>
internal sealed class WorldGifts
{
    public string Hash { get; set; } = "";
    public List<CrossedItem> Items { get; set; } = new();
    public List<int> Finished { get; set; } = new();
    /// <summary>The players' names the server knows, by their world.</summary>
    public Dictionary<int, string> Names { get; set; } = new();
}

/// <summary>Something that happened in a multiworld, for those who play it.</summary>
internal sealed class WorldEvent
{
    public string Hash { get; set; } = "";
    public string Kind { get; set; } = "";
    public int World { get; set; }
    public string Name { get; set; } = "";
    public List<CrossedItem> Items { get; set; } = new();
}

/// <summary>What the worlds a PC made hold, in a few letters: two players whose letters differ made other worlds.</summary>
internal sealed class WorldsMade
{
    public string Hash { get; set; } = "";
    public string Digest { get; set; } = "";
}

/// <summary>
/// The multiworlds on the server's side. It makes no seed: asked for one, it draws a code and gives it with the players and
/// the settings each has chosen; every PC makes the same worlds of them. It keeps what was found for whom in each multiworld
/// it hears of, with the host's settings: a player who was away gets theirs when they come back, a server started again goes on.
/// </summary>
internal sealed class MultiworldServer
{
    public const int MostPlayers = 8;
    private const int MostKept = 12;   // (multiworlds, the last ones played)

    // a multiworld as it is kept
    private sealed class Kept
    {
        public string Hash { get; set; } = "";
        public List<CrossedItem> Items { get; set; } = new();
        public List<int> Finished { get; set; } = new();
        public Dictionary<int, string> Names { get; set; } = new();
    }

    private readonly ModContext _ctx;
    private readonly ModServer _server;
    private readonly List<Kept> _kept;
    private SharedSeed _seed;
    private readonly Dictionary<Player, PlayerSettings> _settings = new();   // what each player here chose
    private readonly Dictionary<Player, (string Hash, int World)> _playing = new();
    private (string Hash, string Digest) _made;

    public MultiworldServer(ModContext ctx, ModServer server)
    {
        (_ctx, _server) = (ctx, server);
        _kept = ctx.Settings.Get("Multiworlds", new List<Kept>()) ?? new();
        _seed = ctx.Settings.Get<SharedSeed>("ServerSeed");
        server.Share("seeds", () => _seed);
        // the players say what they want of their own world, and again whenever they change it: asked for when they come
        server.Share("chosen", () => _settings.Values.Select(s => s.Key).Order(StringComparer.Ordinal).ToList());
        server.Share("playing", () => _playing.Values.Select(p => $"{p.Hash}/{p.World}").Distinct().Order(StringComparer.Ordinal).ToList());
        server.On<PlayerSettings>("settings", (from, settings) =>
        {
            if (from != null)
                _settings[from] = settings;
        });
        server.On<string>("multiworld", (from, _) =>
        {
            if (from == null || from.IsHost || from.IsOperator)
                Start();
        });
        server.On<SharedSeed>("same", (from, seed) =>
        {
            if (from == null || from.IsHost || from.IsOperator)
                Give(seed);
        });
        server.On<WorldsMade>("made", Compare);
        server.On<WorldNews>("news", Hear);
        server.On<WorldEvent>("death", (from, death) => ToWorlds(death.Hash, "event", new WorldEvent { Hash = death.Hash, Kind = "death", World = death.World, Name = death.Name ?? "" }, except: from));
        server.PlayerLeft.Subscribe(player =>
        {
            _playing.Remove(player);
            _settings.Remove(player);
        });
        server.Command("multiworld", "a multiworld for the players here, each with the settings they chose", _ => Start());
    }

    // ---- seeds ------------------------------------------------------------------------------------------------------------
    private string Start()
    {
        var players = Game.Players.All.ToList();
        if (players.Count is < 2 or > MostPlayers)
            return $"a multiworld needs 2 to {MostPlayers} players (there are {players.Count})";
        // (a profile copied to a second device has the same key: the second one takes another)
        var keys = new List<string>();
        foreach (var player in players)
        {
            string key = _settings.GetValueOrDefault(player)?.Key ?? "";
            if (key.Length == 0 || keys.Contains(key))
                _server.Send(player, "key", key = NewKey());
            keys.Add(key);
        }
        var names = ArchipelagoMaker.Named(players.Select(p => p.Name).ToList());
        var list = Options.OptionLists.Archipelago;
        var settings = players.Select(p => _settings.GetValueOrDefault(p) is { Settings.ValueKind: JsonValueKind.Object } chosen ? Options.OptionSet.FromJson(list, chosen.Settings) : list.Default.Copy()).ToList();
        var code = Gen.SeedCode.Random(new Random());
        Give(new SharedSeed
        {
            Randomizer = list.Id, Code = code.ToList(), Players = names.ToList(), Keys = keys, Hash = ArchipelagoMaker.HashOf(settings, code),
            Settings = settings.Select(s => JsonSerializer.SerializeToElement(s.ToJson())).ToList(),
        });
        return $"multiworld {_seed.Hash} for {string.Join(", ", names)}";
    }

    /// <summary>A player's key, never seen before.</summary>
    public static string NewKey() => Guid.NewGuid().ToString("N");

    private void Give(SharedSeed seed)
    {
        (_seed, _made) = (seed, default);
        _ctx.Settings.Set("ServerSeed", seed);
        _ctx.Log(seed.Players.Count > 0 ? $"multiworld {seed.Hash} for {string.Join(", ", seed.Players)}" : $"the seed {seed.Hash} for everybody");
    }

    // Every PC must have made the same worlds.
    private void Compare(Player from, WorldsMade made)
    {
        if (made.Hash != _seed?.Hash)
            return;
        if (_made.Hash != made.Hash)
            _made = (made.Hash, made.Digest);
        else if (_made.Digest != made.Digest)
        {
            _ctx.LogWarning($"multiworld {made.Hash}: {from?.Name}'s worlds are not the others' ({made.Digest}, not {_made.Digest})");
            _server.Send("event", new WorldEvent { Hash = made.Hash, Kind = "differ", Name = from?.Name ?? "" });
        }
    }

    // ---- items ------------------------------------------------------------------------------------------------------------
    private Kept Of(string hash)
    {
        if (_kept.Find(k => k.Hash == hash) is { } kept)
            return kept;
        if (_kept.Count >= MostKept)
            _kept.RemoveAt(0);
        _kept.Add(kept = new Kept { Hash = hash });
        return kept;
    }

    private void Hear(Player from, WorldNews news)
    {
        if (news.Hash.Length == 0 || news.World < 0)
            return;
        var kept = Of(news.Hash);
        bool named = kept.Names.GetValueOrDefault(news.World) != news.Name;
        kept.Names[news.World] = news.Name;
        var known = kept.Items.Select(i => i.Key).ToHashSet();
        foreach (var item in news.Found)
            item.From = news.World;
        var found = news.Found.Where(i => i.To != news.World && known.Add(i.Key)).ToList();
        kept.Items.AddRange(found);
        bool finishes = news.Finished && !kept.Finished.Contains(news.World);
        if (finishes)
            kept.Finished.Add(news.World);
        if (found.Count > 0 || finishes || named)
        {
            // (the one played last is the last to be dropped)
            _kept.Remove(kept);
            _kept.Add(kept);
            _ctx.Settings.Set("Multiworlds", _kept);
        }
        if (from != null && news.Comes)
        {
            _playing[from] = (news.Hash, news.World);
            _server.Send(from, "gifts", Gifts(kept, kept.Items.Where(i => i.To == news.World)));
        }
        if (found.Count == 0 && !finishes && !named)
            return;
        foreach (var (player, (hash, world)) in _playing.ToList())
            if (hash == news.Hash && player != from)
                _server.Send(player, "gifts", Gifts(kept, found.Where(i => i.To == world)));
        if (found.Count > 0 || finishes)
            ToWorlds(news.Hash, "event", new WorldEvent { Hash = news.Hash, Kind = finishes ? "finished" : "found", World = news.World, Name = news.Name, Items = found });
    }

    private static WorldGifts Gifts(Kept kept, IEnumerable<CrossedItem> items) => new() { Hash = kept.Hash, Items = items.ToList(), Finished = kept.Finished, Names = kept.Names };

    private void ToWorlds<T>(string hash, string key, T message, Player except = null)
    {
        foreach (var (player, playing) in _playing.ToList())
            if (playing.Hash == hash && player != except)
                _server.Send(player, key, message);
    }
}
