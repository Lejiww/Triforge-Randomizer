using Randomizer.Online;
using Triforge.Api;

namespace Randomizer;

/// <summary>
/// The game file's seed played with others on a server of Archipelago: the places opened are told, the items of the others
/// given one at a time as soon as Link is free, deaths shared when the seed or the player wants it, and what the others took
/// of theirs in this world taken here too. The connection is the seed's: every game file that plays it joins the same game
/// again by itself, and one that drops changes nothing to playing: what was missed on either side is made up once it is back.
/// </summary>
internal sealed class OnlineGame
{
    private readonly RandomizerMod _mod;
    private readonly ModContext _ctx;
    private readonly NamesKept _names;
    private string _hash = "";
    private OnlineRecord _of;

    public OnlineGame(RandomizerMod mod, ModContext ctx)
    {
        (_mod, _ctx) = (mod, ctx);
        _names = new NamesKept(ctx.PathOf("Names"));
        Hud = new OnlineHud(this);
        _death = new SharedDeath(() =>
        {
            if (_mod.InGame)
                Room?.Die();
        });
        Game.Events.Text.Showing.Subscribe(e =>
        {
            if (!e.Skip && e.Message.IsGame)
                Room?.HasRead(Roms.RomTexts.NumberThere((int)e.Message.Id));
        });
    }

    /// <summary>The game joined, null when there is none.</summary>
    public ArchipelagoRoom Room { get; private set; }
    public OnlineHud Hud { get; }

    /// <summary>What was said since the game was joined, the newest last.</summary>
    public List<RoomMessage> Said { get; } = new();
    private const int MostSaid = 300;

    // ---- the account: how a seed is played online ---------------------------------------------------------------------
    /// <summary>What was typed for this seed, else what its file says.</summary>
    public RoomAccount AccountOf(string hash, OnlineRecord online) =>
        _ctx.Settings.Get<RoomAccount>("Online." + hash) ?? new RoomAccount { Server = online.Server, Player = online.Player, Messages = _ctx.Settings.Get("OnlineMessages", MessagesShown.Mine) };

    // what the player has written for a seed since the game started, kept while it does not work yet
    private readonly Dictionary<string, RoomAccount> _drafts = new();

    /// <summary>The account to write in: nothing of it counts before <see cref="Join"/>.</summary>
    public RoomAccount Draft(string hash, OnlineRecord online) => _drafts.TryGetValue(hash, out var draft) ? draft : _drafts[hash] = AccountOf(hash, online).Copy();

    public bool IsJoined(string hash) => _ctx.Settings.Get<RoomAccount>("Online." + hash) is { Joined: true };

    /// <summary>Tries to join the seed's game with this account; once the server has said yes, it is joined again by itself
    /// whenever a game file plays the seed.</summary>
    /// <param name="slot">The seed's player among the room's, 0: not known.</param>
    public void Join(string hash, OnlineRecord online, int slot, RoomAccount account)
    {
        account = account.Copy();
        account.Joined = false;
        if (AccountOf(hash, online).Server != account.Server)
            account.Room = "";   // (a room the site makes again of the same game goes on under another address)
        Open(hash, online, slot, account);
    }

    /// <summary>The player goes away from a connection that never worked: the one there was before is taken again.</summary>
    public void GiveUp(string hash)
    {
        if (Room != null && hash == _hash && !Account.Joined)
            Close();
    }

    /// <summary>Leaves the game: nothing goes on the Internet any more until it is joined again.</summary>
    public void Leave(string hash, OnlineRecord online)
    {
        var account = AccountOf(hash, online);
        account.Joined = false;
        _drafts.Remove(hash);
        _ctx.Settings.Set("Online." + hash, account);
        if (hash == _hash)
            Close();
    }

    public RoomAccount Account { get; private set; }

    /// <summary>The account as it is now, kept.</summary>
    public void Keep()
    {
        if (Account != null)
            _ctx.Settings.Set("Online." + _hash, Account);
    }

    /// <summary>The player changed which messages are shown: in this game too.</summary>
    public void ShowMessages(MessagesShown shown)
    {
        if (Account == null)
            return;
        Account.Messages = shown;
        Keep();
    }

    private void Open(string hash, OnlineRecord online, int slot, RoomAccount account)
    {
        Close();
        (_hash, _of, Account) = (hash, online, account);
        Said.Clear();
        // (another name than the seed's is the player's word against the file's: the server says whether it knows it)
        bool asTheFile = account.Player.Trim().Length == 0 || account.Player == online.Player;
        Room = new ArchipelagoRoom(account, asTheFile ? online.Seal : null, _names)
        {
            DeathsAreShared = SharesDeaths, Expected = slot, Game = online.Game ?? PlaceNumbers.Game,
        };
        Room.Said += Hear;
        Room.Died += Kill;
        Room.Odd += why => _ctx.Log($"online: a message left out ({why})");
        _before = RoomState.Off;
        Room.Start();
        _ctx.Log($"online: {account.Server}, {(asTheFile ? online.Player : account.Player)}");
    }

    private void Close()
    {
        Room?.Dispose();
        Room = null;
        (_hash, _of, Account) = ("", null, null);
        _death.Forget();
    }

    // ---- the game's time -------------------------------------------------------------------------------------------------
    /// <summary>After each frame of the game.</summary>
    public void Frame()
    {
        var seed = _mod.InGame ? _mod.Playing : null;
        if (Room != null && (seed?.Hash != _hash || !_mod.MayPlayOnline))
            Close();
        if (seed?.Online is not { } online)
            return;
        if (Room == null)
        {
            if (!_mod.MayPlayOnline || !IsJoined(seed.Hash))
                return;
            Open(seed.Hash, online, seed.Multiworld is { } worlds ? worlds.Slot + 1 : 0, AccountOf(seed.Hash, online));
        }
        Update();
        if (!Room.Known)
            return;
        if (_ctx.FileData.Get("Beaten", false))
            Room.Finish();
        if (_mod.InGame && Game.World.Module >= GameModule.Dungeon)
        {
            Room.Open(_mod.PlacesOpened());
            Collect();
            Receive();
            _death.Frame();
        }
    }

    private RoomState _before;

    /// <summary>What the server said is read, a screen open or not.</summary>
    public void Update()
    {
        if (Room == null)
            return;
        Room.Update();
        if (Room.State == _before)
            return;
        _ctx.Log($"online: {Room.State} {Room.Why}");
        if (Room.State == RoomState.On)
        {
            Account.Joined = true;   // (and which game the server holds)
            Keep();
            _ctx.Settings.Set("OnlineMessages", Account.Messages);
            _drafts.Remove(_hash);
        }
        else if (Room.State == RoomState.Lost && _before == RoomState.On)
            Hear(new RoomMessage(MessageKind.Notice, "The connection dropped. What you find is sent once it is back."));
        else if (Room.State == RoomState.Refused)
            Hear(new RoomMessage(MessageKind.Notice, "Not connected: " + Room.Why));
        _before = Room.State;
    }

    private void Hear(RoomMessage message)
    {
        Said.Add(message);
        if (Said.Count > MostSaid)
            Said.RemoveAt(0);
        Hud.Show(message, Account?.Messages ?? MessagesShown.Mine);
        if (message.Kind != MessageKind.Talk)
            _ctx.Log("online: " + message.Text);
    }

    // ---- items -----------------------------------------------------------------------------------------------------------
    /// <summary>How many of the others' items this game file was given.</summary>
    public int Given { get => _ctx.FileData.Get("OnlineGot", 0); private set => _ctx.FileData.Set("OnlineGot", value); }

    private void Receive()
    {
        if (_mod.IsGiving || Given >= Room.Got.Count)
            return;
        _mod.ReceiveOnline(PlaceNumbers.Item(Room.Got[Given].Item));
    }

    /// <summary>Link was given the next one: it is told on the screen.</summary>
    public void Got(string item, ModImage picture)
    {
        if (Room == null || Given >= Room.Got.Count)
        {
            Given++;   // (the line dropped, or was left, while he held it up)
            return;
        }
        var got = Room.Got[Given];
        Given++;
        string from = Room.IsMe(got.Player) ? "your own world" : got.Player == 0 ? "the server" : Room.Players.GetValueOrDefault(got.Player) is { } player ? $"{player.Name} · {player.Game}" : "another world";
        Hud.Held(Room.ItemName(got.Item, Room.Me), "from " + from, picture);
        _ctx.Log($"online: {item} from {from}, {Given} of {Room.Got.Count}");
    }

    /// <summary>Link opened a place whose item is another player's: said here when the server cannot say it now.</summary>
    public void Found(int owner, string item)
    {
        if (Room is { State: RoomState.On } || _mod.Playing is not { Online: not null } seed)
            return;
        string who = seed.Multiworld.Names?.ElementAtOrDefault(owner) is { Length: > 0 } name ? name : $"player {owner + 1}";
        string what = item is "PowerStar" or "Nothing" or "BeeTrap" ? "an item" : Seed.Pretty(item);
        Hud.Show(new RoomMessage(MessageKind.Item, true, [new("You", PartInk.Player), new(" found "), new(what, PartInk.Item), new(" for "), new(who, PartInk.Player),
            new(Room == null ? " · join the online game to send it" : " · sent once the connection is back")]), Account?.Messages ?? MessagesShown.Mine);
    }

    // What the others took of theirs in this world is taken here (when the seed says so).
    private int _opened = -1;
    private string _file = "";

    private void Collect()
    {
        string file = $"{_ctx.FileData.File}/{_hash}";
        if (!_of.Collects || Room.State != RoomState.On || Room.Opened.Count == _opened && file == _file)
            return;
        (_opened, _file) = (Room.Opened.Count, file);
        foreach (long number in Room.Opened)
            _mod.TakeForAnother((int)number);
    }

    // ---- deaths ------------------------------------------------------------------------------------------------------------
    private bool SharesDeaths => Account.Deaths == DeathsShared.Always || Account.Deaths == DeathsShared.AsTheSeed && _of.Deaths;

    private readonly SharedDeath _death;

    private void Kill(string who, string how)
    {
        Hear(new RoomMessage(MessageKind.News, how.Length > 0 ? how : $"{who} died."));
        if (_mod.InGame)
            _death.Come();
    }
}
