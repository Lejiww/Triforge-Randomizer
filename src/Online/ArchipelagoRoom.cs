using System.Collections.Concurrent;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Randomizer.Online;

internal enum RoomState
{
    Off, Connecting, On,
    /// <summary>The connection dropped, or none could be made: tried again by itself.</summary>
    Lost,
    /// <summary>The server will not have this player: nothing is tried again.</summary>
    Refused,
}

/// <summary>
/// A game played with others on a server of Archipelago (its network protocol, version 0.6.8): what the server said, and what
/// it is told. The line works beside the game; what it brings is read by <see cref="Update"/>, in the game's own time.
/// </summary>
internal sealed class ArchipelagoRoom : IDisposable
{
    private static readonly (int Major, int Minor, int Build) s_version = (0, 6, 8);
    private const int GotOnlyFromOthers = 0b001;
    private const int FirstWait = 5, LongestWait = 120;   // seconds
    private const string DeathTag = "DeathLink";

    private readonly RoomAccount _account;
    private readonly string _seal;
    private readonly NamesKept _names;
    private readonly CancellationTokenSource _stop = new();
    private readonly ConcurrentQueue<Action> _toDo = new();
    private volatile ServerLine _line;
    private Task _running;

    /// <param name="account">Where, and who.</param>
    /// <param name="seal">The name of the player's ROM, which only a server that holds this very game knows; null: his own name says who he is.</param>
    public ArchipelagoRoom(RoomAccount account, string seal, NamesKept names) => (_account, _seal, _names) = (account, seal, names);

    // ---- what the server said -----------------------------------------------------------------------------------------
    public RoomState State { get; private set; }
    /// <summary>Why it is <see cref="RoomState.Lost"/> or <see cref="RoomState.Refused"/>.</summary>
    public string Why { get; private set; } = "";
    /// <summary>The password is what was refused.</summary>
    public bool WantsPassword { get; private set; }
    public DateTime NextTry { get; private set; }
    public bool Encrypted { get; private set; }

    /// <summary>The player the seed was made for, 0: not known. The server naming another one is refused.</summary>
    public int Expected { get; init; }

    /// <summary>The game of this world, as the network names it.</summary>
    public string Game { get; init; } = PlaceNumbers.Game;

    /// <summary>It has been on once: the players, the names and the lists below are known.</summary>
    public bool Known { get; private set; }
    public int Me { get; private set; }
    public int Team { get; private set; }
    public IReadOnlyDictionary<int, RoomPlayer> Players => _players;
    /// <summary>The numbers of this world's locations the server counts as opened, by whom or whatever they were.</summary>
    public IReadOnlySet<long> Opened => _opened;
    public int Places => _opened.Count + _closed.Count;
    /// <summary>The items that came from the others, in their order.</summary>
    public IReadOnlyList<RoomItem> Got => _got;
    public IReadOnlyList<RoomHint> Hints => _hints;
    public int Points { get; private set; }
    /// <summary>What a hint costs, in points.</summary>
    public int HintCost => _costPercent <= 0 ? 0 : Math.Max(1, _costPercent * Places / 100);
    public Allowed Release { get; private set; }
    public Allowed Collect { get; private set; }
    public Allowed Remaining { get; private set; }

    private readonly Dictionary<int, RoomPlayer> _players = new();
    private readonly HashSet<long> _opened = new(), _closed = new();
    private readonly List<RoomItem> _got = new();
    private readonly List<RoomHint> _hints = new();
    private readonly HashSet<long> _found = new(), _told = new();
    private int _costPercent;
    private bool _done, _deaths;
    private double _lastDeath;

    /// <summary>A line for the player.</summary>
    public event Action<RoomMessage> Said;
    /// <summary>The server said something that could not be read: why.</summary>
    public event Action<string> Odd;
    /// <summary>Another player died, and deaths are shared: who, and how when it is told.</summary>
    public event Action<string, string> Died;

    // ---- the line -------------------------------------------------------------------------------------------------------
    public void Start()
    {
        State = RoomState.Connecting;
        _running ??= Task.Run(Run);
    }

    // (beside the game)
    private async Task Run()
    {
        var stop = _stop.Token;
        int wait = FirstWait;
        while (!stop.IsCancellationRequested)
        {
            string why;
            try
            {
                Do(() => State = RoomState.Connecting);
                var address = ServerAddress.Read(_account.Server) ?? throw new IOException("This is not the address of a server.");
                using var line = await ServerLine.Open(address, stop).ConfigureAwait(false);
                _line = line;
                using var pulse = new Timer(_ => { if (State == RoomState.On) line.Send(false, Packet("Bounce", ("slots", new JsonArray(Me)))); }, null, 100_000, 100_000);
                await line.Listen(packet =>
                {
                    // (thousands of names: read here, not in the game's time)
                    if (Word(packet, "cmd") == "DataPackage")
                        _names.Take(packet);
                    else
                        Do(() => Read(packet, line));
                    if (Word(packet, "cmd") == "Connected")
                        wait = FirstWait;
                }, stop).ConfigureAwait(false);
                return;
            }
            catch (OperationCanceledException) when (stop.IsCancellationRequested) { return; }
            catch (IOException ex) { why = ex.Message; }
            catch (Exception ex) when (ex is InvalidOperationException or KeyNotFoundException or FormatException or OverflowException) { why = "The server said something that is not known here."; }
            finally { _line = null; }
            int seconds = wait;
            wait = Math.Min(wait * 2, LongestWait);
            var next = DateTime.UtcNow.AddSeconds(seconds);
            Do(() =>
            {
                if (State == RoomState.Refused)
                    return;
                (State, Why, NextTry) = (RoomState.Lost, why, next);
                _told.Clear();
            });
            try { await Task.Delay(TimeSpan.FromSeconds(seconds), stop).ConfigureAwait(false); }
            catch (OperationCanceledException) { return; }
        }
    }

    private void Do(Action what) => _toDo.Enqueue(what);

    /// <summary>In the game's time: reads what came, tells what is to be told.</summary>
    public void Update()
    {
        while (State != RoomState.Refused && _toDo.TryDequeue(out var what))
            try
            {
                what();
            }
            catch (Exception ex) when (ex is InvalidOperationException or KeyNotFoundException or FormatException or OverflowException or ArgumentException or IndexOutOfRangeException)
            {
                Odd?.Invoke(ex.Message);   // (a message not as this mod knows it: left out, the line goes on)
            }
        if (State != RoomState.On)
            return;
        Tell();
        TellTexts();
    }

    public void Dispose()
    {
        var line = _line;
        State = RoomState.Off;
        _ = Task.Run(async () =>
        {
            if (line != null)
                await line.Close().ConfigureAwait(false);
            await _stop.CancelAsync().ConfigureAwait(false);
        });
    }

    // ---- what the server says -------------------------------------------------------------------------------------------
    private void Read(JsonElement packet, ServerLine line)
    {
        if (line != _line)
            return;   // (of a line that dropped since)
        switch (Word(packet, "cmd"))
        {
            case "RoomInfo": Enter(packet, line); break;
            case "ConnectionRefused": Refuse(packet); break;
            case "Connected": Welcome(packet, line); break;
            case "ReceivedItems": Take(packet, line); break;
            case "RoomUpdate": Change(packet); break;
            case "PrintJSON": Hear(packet); break;
            case "Bounced": Echo(packet); break;
            case "Retrieved" when packet.TryGetProperty("keys", out var keys) && keys.ValueKind == JsonValueKind.Object:
                foreach (var kept in keys.EnumerateObject())
                    ReadKept(kept.Name, kept.Value);
                break;
            case "SetReply" when packet.TryGetProperty("value", out var value): ReadKept(Word(packet, "key"), value); break;
        }
    }

    private void Enter(JsonElement packet, ServerLine line)
    {
        string room = Word(packet, "seed_name");
        if (_account.Room.Length > 0 && _account.Room != room)
        {
            Stop("This server now holds another game than the one this game file was played in.");
            return;
        }
        Encrypted = line.Encrypted;
        _costPercent = Number(packet, "hint_cost");
        ReadPermissions(packet);
        var sums = packet.TryGetProperty("datapackage_checksums", out var all) && all.ValueKind == JsonValueKind.Object ? all.EnumerateObject().ToDictionary(g => g.Name, g => g.Value.GetString() ?? "") : new();
        var asked = List(packet, "games").Select(g => g.GetString()).Where(g => !_names.Has(g, sums.GetValueOrDefault(g, ""))).ToList();
        _names.Expect(asked);
        if (asked.Count > 0)
            line.Send(false, asked.Select(g => Packet("GetDataPackage", ("games", new JsonArray(g)))).ToArray());
        _askedRoom = room;
        Connect(line, _seal ?? _account.Player);
    }

    private string _askedRoom = "", _askedAs = "";

    private void Connect(ServerLine line, string name)
    {
        _askedAs = name;
        line.Send(true, Packet("Connect", ("password", _account.Password.Length > 0 ? _account.Password : null), ("game", Game), ("name", name), ("uuid", _account.Id),
            ("version", new JsonObject { ["class"] = "Version", ["major"] = s_version.Major, ["minor"] = s_version.Minor, ["build"] = s_version.Build }),
            ("items_handling", GotOnlyFromOthers), ("tags", Tags()), ("slot_data", Game != PlaceNumbers.Game)));   // (the beta's only: which places its hint texts speak of)
    }

    private JsonArray Tags() => _deaths ? ["AP", DeathTag] : ["AP"];

    private void Refuse(JsonElement packet)
    {
        var errors = List(packet, "errors").Select(e => e.GetString()).ToList();
        WantsPassword = errors.Contains("InvalidPassword");
        Stop(errors.Contains("InvalidSlot") ? _seal != null ? "This server does not hold the game of this seed. Check the address: a room's number changes when the site wakes it up." : $"Nobody is called {_account.Player} in this game."
            : errors.Contains("InvalidGame") ? "This player plays another game."
            : errors.Contains("IncompatibleVersion") ? "This server asks for a newer version of Archipelago than the one this mod knows (0.6.8)."
            : WantsPassword ? _account.Password.Length == 0 ? "This room has a password." : "This is not the room's password."
            : $"The server refused the connection ({string.Join(", ", errors.Select(e => Clean(e ?? "")))}).");
    }

    private void Stop(string why)
    {
        (State, Why) = (RoomState.Refused, why);
        _ = _stop.CancelAsync();
    }

    private void Welcome(JsonElement packet, ServerLine line)
    {
        if (Expected > 0 && Number(packet, "slot") != Expected)
        {
            Stop($"{_askedAs} is another player of this game: this seed is not theirs.");
            return;
        }
        (Me, Team) = (Number(packet, "slot"), Number(packet, "team"));
        _players.Clear();
        _players[0] = new(0, "Archipelago", "Archipelago", []);
        if (packet.TryGetProperty("slot_info", out var slots))
            foreach (var slot in slots.EnumerateObject())
                if (int.TryParse(slot.Name, out int number))
                    _players[number] = new(number, Clean(Word(slot.Value, "name")), Word(slot.Value, "game"),
                        List(slot.Value, "group_members").Select(m => m.GetInt32()).ToArray());
        ReadPlayers(packet);
        _opened.Clear();
        _closed.Clear();
        _opened.UnionWith(Numbers(packet, "checked_locations"));
        _closed.UnionWith(Numbers(packet, "missing_locations"));
        Points = Number(packet, "hint_points");
        ReadTexts(packet);
        _account.Room = _askedRoom;
        (State, Why, Known) = (RoomState.On, "", true);
        _told.Clear();
        var asked = _players.Values.Where(p => p.Slot > 0 && p.Group.Length == 0).Select(p => $"{StateKey}{Team}_{p.Slot}").Prepend(HintsKey).ToList();
        line.Send(false, Packet("Get", ("keys", Words(asked))), Packet("SetNotify", ("keys", Words(asked))));
        if (_done)
            SendDone();
    }

    // ---- the players --------------------------------------------------------------------------------------------------------
    private readonly Dictionary<int, PlayerState> _states = new();
    private const string StateKey = "_read_client_status_";

    /// <summary>What a player is doing, as the server knows it.</summary>
    public PlayerState StateOf(int slot) => _states.GetValueOrDefault(slot);

    private void ReadState(string key, JsonElement value)
    {
        if (value.ValueKind == JsonValueKind.Number && key.StartsWith(StateKey) && int.TryParse(key[(key.LastIndexOf('_') + 1)..], out int slot))
            _states[slot] = value.GetInt32() switch { >= GoalReached => PlayerState.Finished, > 0 => PlayerState.Playing, _ => PlayerState.Away };
    }

    private string HintsKey => $"_read_hints_{Team}_{Me}";

    // The names the players go by now.
    private void ReadPlayers(JsonElement packet)
    {
        foreach (var player in List(packet, "players"))
            if (Number(player, "team") == Team && _players.TryGetValue(Number(player, "slot"), out var known) && Clean(Word(player, "alias")) is { Length: > 0 } alias)
                _players[known.Slot] = known with { Name = alias };
    }

    private void Take(JsonElement packet, ServerLine line)
    {
        int first = Number(packet, "index");
        if (first == 0)
            _got.Clear();
        else if (first != _got.Count)
        {
            line.Send(false, Packet("Sync"));   // (something was missed: all of them again)
            return;
        }
        _got.AddRange(List(packet, "items").Select(ItemOf).ToList());   // (all of them or none: the next message then asks for them again)
    }

    private void Change(JsonElement packet)
    {
        if (packet.TryGetProperty("players", out _))
            ReadPlayers(packet);
        if (packet.TryGetProperty("hint_points", out _))
            Points = Number(packet, "hint_points");
        if (packet.TryGetProperty("hint_cost", out _))
            _costPercent = Number(packet, "hint_cost");
        if (packet.TryGetProperty("permissions", out _))
            ReadPermissions(packet);
        foreach (long number in Numbers(packet, "checked_locations"))
        {
            _opened.Add(number);
            _closed.Remove(number);
        }
    }

    private void ReadPermissions(JsonElement packet)
    {
        if (!packet.TryGetProperty("permissions", out var said))
            return;
        Release = (Allowed)Number(said, "release");
        Collect = (Allowed)Number(said, "collect");
        Remaining = (Allowed)Number(said, "remaining");
    }

    private void ReadKept(string key, JsonElement value)
    {
        if (key == HintsKey)
            ReadHints(value);
        else
            ReadState(key, value);
    }

    private void ReadHints(JsonElement said)
    {
        _hints.Clear();
        if (said.ValueKind != JsonValueKind.Array)
            return;
        foreach (var hint in said.EnumerateArray())
            _hints.Add(new(new(Long(hint, "item"), Long(hint, "location"), Number(hint, "finding_player"), Number(hint, "item_flags")),
                Number(hint, "receiving_player"), Number(hint, "finding_player"), hint.TryGetProperty("found", out var found) && found.ValueKind == JsonValueKind.True, Clean(Word(hint, "entrance"))));
    }

    // ---- what the game's texts tell (the beta's) --------------------------------------------------------------------------
    // By text: the places it speaks of, each in the world of a player. Once Link has read it, the server makes it a hint.
    private readonly Dictionary<int, List<(int Player, long Place)>> _tells = new();
    private readonly HashSet<int> _texts = new(), _hinted = new();

    private void ReadTexts(JsonElement packet)
    {
        _tells.Clear();
        if (packet.TryGetProperty("slot_data", out var own) && own.ValueKind == JsonValueKind.Object)
            foreach (var hint in List(own, "alttp_hint_texts"))
                _tells[Number(hint, "text_id")] = List(hint, "locations").Select(l => (Number(l, "player"), Long(l, "location"))).ToList();
    }

    /// <summary>Link read a text, by its number in the ROM.</summary>
    public void HasRead(int text) => _texts.Add(text);

    private void TellTexts()
    {
        foreach (int text in _texts.Where(t => _tells.ContainsKey(t) && _hinted.Add(t)).ToList())
            foreach (var places in _tells[text].GroupBy(p => p.Player))
                _line?.Send(false, Packet("CreateHints", ("locations", new JsonArray(places.Select(p => (JsonNode)p.Place).ToArray())), ("player", places.Key)));
    }

    // ---- deaths ---------------------------------------------------------------------------------------------------------
    /// <summary>Deaths are shared: those of the others come here, this player's go to them.</summary>
    public bool DeathsAreShared
    {
        get => _deaths;
        set
        {
            if (_deaths == value)
                return;
            _deaths = value;
            if (State == RoomState.On)
                _line?.Send(false, Packet("ConnectUpdate", ("tags", Tags())));
        }
    }

    /// <summary>This player died.</summary>
    public void Die()
    {
        if (!_deaths || State != RoomState.On)
            return;
        _lastDeath = (DateTime.UtcNow - DateTime.UnixEpoch).TotalSeconds;
        string me = Name(Me);
        _line?.Send(false, Packet("Bounce", ("tags", new JsonArray(DeathTag)),
            ("data", new JsonObject { ["time"] = _lastDeath, ["source"] = me, ["cause"] = me + " ran out of hearts." })));
    }

    private void Echo(JsonElement packet)
    {
        if (!List(packet, "tags").Any(t => t.ValueKind == JsonValueKind.String && t.GetString() == DeathTag) || !packet.TryGetProperty("data", out var data)
            || !data.TryGetProperty("time", out var time) || time.ValueKind != JsonValueKind.Number || time.GetDouble() is var at && at == _lastDeath)
            return;
        _lastDeath = Math.Max(_lastDeath, at);
        if (_deaths)
            Died?.Invoke(Clean(Word(data, "source")), Clean(Word(data, "cause")));
    }

    // ---- what the server is told ------------------------------------------------------------------------------------------
    /// <summary>These locations of this world are opened: told once, and again whenever the server does not have them.</summary>
    public void Open(IEnumerable<long> numbers) => _found.UnionWith(numbers);

    /// <summary>The locations opened that the server does not know yet.</summary>
    public int Untold => Known ? _found.Count(_closed.Contains) : _found.Count;

    private void Tell()
    {
        if (_found.Count == 0)
            return;
        var news = _found.Where(n => _closed.Contains(n) && !_told.Contains(n)).ToList();
        if (news.Count == 0)
            return;
        _told.UnionWith(news);
        _line?.Send(false, Packet("LocationChecks", ("locations", new JsonArray(news.Select(n => (JsonNode)n).ToArray()))));
    }

    /// <summary>This player's goal is reached.</summary>
    public void Finish()
    {
        if (_done)
            return;
        _done = true;
        if (State == RoomState.On)
            SendDone();
    }

    private const int GoalReached = 30;
    private void SendDone() => _line?.Send(false, Packet("StatusUpdate", ("status", GoalReached)));

    /// <summary>Something said to everybody, or asked of the server ("!hint Hookshot").</summary>
    public void Say(string text)
    {
        if (State == RoomState.On && Clean(text).Trim() is { Length: > 0 } clean)
            _line?.Send(false, Packet("Say", ("text", clean)));
    }

    // ---- names ------------------------------------------------------------------------------------------------------------
    public string Name(int slot) => _players.TryGetValue(slot, out var player) ? player.Name : $"Player {slot}";

    /// <summary>This player, or a group he is of.</summary>
    public bool IsMe(int slot) => slot == Me || _players.TryGetValue(slot, out var group) && group.Group.Contains(Me);

    /// <summary>What an item is called in the game of the player it is for, a location in the game of the player whose world it is.</summary>
    public string ItemName(long item, int player) => Named(item, player, n => n.Items) ?? "an item";
    public string PlaceName(long place, int player) => place == -1 ? "the console" : place == -2 ? "the server" : Named(place, player, n => n.Locations) ?? "somewhere";

    private string Named(long number, int player, Func<GameNames, Dictionary<long, string>> of)
    {
        if (_names.Of(_players.GetValueOrDefault(player)?.Game) is { } names && of(names).TryGetValue(number, out var name)
            || _names.Of("Archipelago") is { } common && of(common).TryGetValue(number, out name))
            return Clean(name);
        return null;
    }

    /// <summary>A hint in a sentence.</summary>
    public IReadOnlyList<MessagePart> Told(RoomHint hint) => _hintsTold.TryGetValue(hint, out var told) ? told : _hintsTold[hint] = Begun(HintParts(hint.Item, hint.For, false, hint.Entrance).Skip(1).ToList());

    // (a sentence begins with a capital)
    private static List<MessagePart> Begun(List<MessagePart> parts)
    {
        parts[0] = parts[0] with { Text = char.ToUpperInvariant(parts[0].Text[0]) + parts[0].Text[1..] };
        return parts;
    }

    private readonly Dictionary<RoomHint, IReadOnlyList<MessagePart>> _hintsTold = new();

    /// <summary>The names of the items of this game worth a hint: not what only fills the chests, and a single name for what
    /// comes in several forms (the server knows it: "Swords" is any sword, one that grows too).</summary>
    public IEnumerable<string> ItemsToAsk() => _names.Of(Game)?.Items.Where(i => PlaceNumbers.IsLookedFor(i.Key)).Select(i => PlaceNumbers.Family(i.Key) ?? Clean(i.Value)).Distinct() ?? [];

    /// <summary>The places of this world not opened yet, by their names.</summary>
    public List<string> PlacesToAsk() => _names.Of(Game) is not { } names ? [] : _closed.Where(n => !_found.Contains(n) && names.Locations.ContainsKey(n)).Select(n => Clean(names.Locations[n])).Order(StringComparer.Ordinal).ToList();

    // ---- messages -----------------------------------------------------------------------------------------------------------
    private void Hear(JsonElement packet)
    {
        string type = Word(packet, "type");
        bool ofItem = type is "ItemSend" or "ItemCheat" or "Hint" && packet.TryGetProperty("item", out _);
        if (ofItem)
        {
            var item = ItemOf(packet.GetProperty("item"));
            int to = Number(packet, "receiving");
            bool mine = IsMe(to) || IsMe(item.Player);
            if (type == "Hint")
                Said?.Invoke(new(MessageKind.Hint, mine, HintParts(item, to, packet.TryGetProperty("found", out var found) && found.ValueKind == JsonValueKind.True,
                    List(packet, "data").Where(d => Word(d, "type") == "entrance_name").Select(d => Clean(Word(d, "text"))).FirstOrDefault() ?? "")));
            else if (item.Location != -1)
                Said?.Invoke(new(item.Player == to ? MessageKind.Own : MessageKind.Item, mine, FoundParts(item, to)));
            else
                Said?.Invoke(new(MessageKind.Item, mine, [Player(to), new(" asked the console for "), new(ItemName(item.Item, to), PartInk.Item)]));
            return;
        }
        var kind = type switch
        {
            // (what a player asks the server is his own business)
            "Chat" when Word(packet, "message").StartsWith('!') => MessageKind.Coming,
            "Chat" or "ServerChat" => MessageKind.Talk,
            "CommandResult" or "AdminCommandResult" => MessageKind.Answer,
            "Goal" or "Release" or "Collect" or "Countdown" => MessageKind.News,
            "Join" or "Part" => MessageKind.Coming,
            _ => MessageKind.Notice,
        };
        int slot = Number(packet, "slot");
        bool mineToo = kind is not (MessageKind.Coming or MessageKind.Notice);
        List<MessagePart> parts = type switch
        {
            "Chat" when packet.TryGetProperty("message", out _) => [Player(slot), new(": " + Clean(Word(packet, "message")))],
            "Join" when !List(packet, "tags").Any(t => t.ValueKind == JsonValueKind.String && t.GetString() is "Tracker" or "TextOnly" or "HintGame") => [Player(slot), new(IsMe(slot) ? " are here" : " is here")],
            "Part" => [Player(slot), new(" left")],
            "Goal" => [Player(slot), new(IsMe(slot) ? " reached your goal!" : " reached the goal!")],
            "Release" => [Player(slot), new(" let the others have what was left in " + (IsMe(slot) ? "your" : "this") + " world")],
            "Collect" => [Player(slot), new(IsMe(slot) ? " got what was left of yours in the other worlds" : " got the rest of the items from the other worlds")],
            _ => List(packet, "data").Select(PartOf).Where(p => p.Text.Length > 0).ToList(),
        };
        if (parts.Count > 0 && type != "Tutorial")   // (how to use their own program)
            Said?.Invoke(new(kind, mineToo, parts));
    }

    private MessagePart Player(int slot, bool begins = true) => new(slot == Me ? begins ? "You" : "you" : Name(slot), PartInk.Player);

    /// <summary>"You found Mantis Claw for Mia", "Sam found your Bow · Desert Palace - Torch".</summary>
    private MessagePart[] FoundParts(RoomItem item, int to)
    {
        var name = new MessagePart(ItemName(item.Item, to), PartInk.Item);
        return item.Player == to ? [Player(item.Player), new(" found " + (to == Me ? "your " : "")), name]
            : to == Me ? [Player(item.Player), new(" found your "), name, new(" · "), new(PlaceName(item.Location, item.Player), PartInk.Place)]
            : [Player(item.Player), new(" found "), name, new(" for "), Player(to, false)];
    }

    private MessagePart[] HintParts(RoomItem item, int to, bool found, string entrance) =>
    [
        new("Hint: "), new(to == Me ? "your " : Name(to) + "'s ", to == Me ? PartInk.Plain : PartInk.Player), new(ItemName(item.Item, to), PartInk.Item), new(" is at "),
        new(PlaceName(item.Location, item.Player), PartInk.Place), new(item.Player == Me ? " in your world" : " in "), .. item.Player == Me ? Array.Empty<MessagePart>() : [new(Name(item.Player) + "'s", PartInk.Player), new(" world")],
        .. entrance is not ("" or "Vanilla") ? [new(" (behind "), new(entrance, PartInk.Place), new(")")] : Array.Empty<MessagePart>(),
        .. found ? [new(" (found)")] : Array.Empty<MessagePart>(),
    ];

    private MessagePart PartOf(JsonElement part)
    {
        string text = Word(part, "text");
        int player = Number(part, "player");
        return Word(part, "type") switch
        {
            "player_id" when int.TryParse(text, out int slot) => new(Name(slot), PartInk.Player),
            "player_name" => new(Clean(text), PartInk.Player),
            "item_id" when long.TryParse(text, out long item) => new(ItemName(item, player), PartInk.Item),
            "item_name" => new(Clean(text), PartInk.Item),
            "location_id" when long.TryParse(text, out long place) => new(PlaceName(place, player), PartInk.Place),
            "location_name" or "entrance_name" => new(Clean(text), PartInk.Place),
            _ => new(Clean(text)),
        };
    }

    // ---- reading ------------------------------------------------------------------------------------------------------------
    private static JsonObject Packet(string cmd, params (string Key, JsonNode Value)[] said)
    {
        var packet = new JsonObject { ["cmd"] = cmd };
        foreach (var (key, value) in said)
            packet[key] = value;
        return packet;
    }

    private static JsonArray Words(IEnumerable<string> words) => new(words.Select(w => (JsonNode)w).ToArray());

    private static RoomItem ItemOf(JsonElement said) => said.ValueKind == JsonValueKind.Array
        ? new(said[0].GetInt64(), said[1].GetInt64(), said[2].GetInt32(), said[3].GetInt32()) : new(Long(said, "item"), Long(said, "location"), Number(said, "player"), Number(said, "flags"));

    private static string Word(JsonElement said, string key) => said.ValueKind == JsonValueKind.Object && said.TryGetProperty(key, out var value) && value.ValueKind == JsonValueKind.String ? value.GetString() : "";
    private static int Number(JsonElement said, string key) => (int)Math.Clamp(Long(said, key), int.MinValue, int.MaxValue);
    private static long Long(JsonElement said, string key) =>
        said.ValueKind == JsonValueKind.Object && said.TryGetProperty(key, out var value) && value.ValueKind == JsonValueKind.Number ? value.TryGetInt64(out long n) ? n : (long)value.GetDouble() : 0;
    private static IEnumerable<JsonElement> List(JsonElement said, string key) =>
        said.ValueKind == JsonValueKind.Object && said.TryGetProperty(key, out var value) && value.ValueKind == JsonValueKind.Array ? value.EnumerateArray() : [];
    private static IEnumerable<long> Numbers(JsonElement said, string key) => List(said, key).Where(n => n.ValueKind == JsonValueKind.Number).Select(n => n.GetInt64());

    // What others wrote, on one line and not too long.
    private static string Clean(string text) => string.Concat(text.Take(400).Select(c => char.IsControl(c) ? ' ' : c));
}
