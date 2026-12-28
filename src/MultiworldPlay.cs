using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Randomizer.Makers;
using Randomizer.Online;
using Randomizer.Options;
using Triforge.Api;
using Triforge.Presentation.Ui;

namespace Randomizer;

/// <summary>
/// A multiworld played on Triforge's own server, by Archipelago's rules: a world a player, each holding the others' items.
/// This PC makes the worlds the server asks for (<see cref="MultiworldServer"/>) and keeps its own in the Seeds folder. Playing it,
/// what is found for another is told to the server, what is the player's is held up as soon as Link is free. All of it is told
/// again each time the game comes to the server, and each place gives once: a line that drops, a server started again, an older
/// save loses nothing and gives nothing twice.
/// </summary>
internal sealed class MultiworldPlay
{
    private const int MostSaid = 60;

    private readonly RandomizerMod _mod;
    private readonly ModContext _ctx;
    private readonly SharedDeath _death;
    private ServerLink _server;

    private SharedSeed _seed;           // the server's
    private List<string> _present = new();   // the worlds played now, as the server knows them ("hash/world")
    private Task<(MadeSeed[] Worlds, string Digest)> _making;

    private string _playing = "";       // the file and its world
    private bool _here, _finished;      // all was told to the server; and that the game is beaten
    private readonly Dictionary<string, CrossedItem> _mine = new();   // what the server says is mine, in its order
    private readonly HashSet<int> _done = new();                       // the worlds whose player has finished
    private readonly Dictionary<int, string> _names = new();
    private int _collected;

    public MultiworldPlay(RandomizerMod mod, ModContext ctx)
    {
        (_mod, _ctx) = (mod, ctx);
        _death = new SharedDeath(() =>
        {
            if (Now is { } seed && Here && seed.Multiworld.Deaths)
                _server.Send("death", new WorldEvent { Hash = seed.Multiworld.Hash, Kind = "death", World = seed.Multiworld.Slot, Name = NameOf(seed.Multiworld.Slot) });
        });
    }

    /// <summary>The multiworld the server gives now, null: none.</summary>
    public SharedSeed Current => _seed is { Players.Count: > 0 } ? _seed : null;

    /// <summary>The worlds are being made.</summary>
    public bool IsMaking => _making != null;

    /// <summary>What happened in the multiworld played, the newest last.</summary>
    public List<RoomMessage> Said { get; } = new();

    /// <summary>The seed played when it is one of these.</summary>
    private SeedRecord Now => _mod.InGame && _mod.Playing is { Multiworld: not null, Online: null } seed ? seed : null;

    private static bool Here => Game.Net.Session.IsConnected;

    public bool HasFinished(int world) => _done.Contains(world);

    /// <summary>Whether that world of the server's multiworld is being played now.</summary>
    public bool IsPlayed(SharedSeed seed, int world) => _present.Contains($"{seed.Hash}/{world}");

    /// <summary>Who this player is for the servers' multiworlds, whatever their name: drawn the first time.</summary>
    private string Key
    {
        get
        {
            var key = _ctx.Settings.Get("PlayerKey", "");
            if (key.Length == 0)
                _ctx.Settings.Set("PlayerKey", key = MultiworldServer.NewKey());
            return key;
        }
    }

    // ---- the settings of my world -----------------------------------------------------------------------------------------
    /// <summary>What this player wants of their own world in the multiworlds to come: the last settings of Archipelago until they choose.</summary>
    public OptionSet Settings
    {
        get
        {
            var said = _ctx.Settings.Get("MultiworldSettings", "");
            if (said.Length > 0)
                try
                {
                    using var json = JsonDocument.Parse(said);
                    return OptionSet.FromJson(OptionLists.Archipelago, json.RootElement);
                }
                catch (JsonException) { }
            return _mod.LastSettings(OptionLists.Archipelago);
        }
        set
        {
            _ctx.Settings.Set("MultiworldSettings", value.ToJson().ToJsonString());
            TellSettings();
        }
    }

    private void TellSettings()
    {
        if (Here)
            _server.Send("settings", new PlayerSettings { Key = Key, Settings = JsonSerializer.SerializeToElement(Settings.ToJson()) });
    }

    // ---- what the server says ---------------------------------------------------------------------------------------------
    public void LoadPlayer(ServerLink server)
    {
        _server = server;
        _mod.Online.Hud.Elsewhere = () => Now == null ? null : Here ? ("online", UiTheme.Ok) : ("offline", UiTheme.Bad);
        Game.Net.Session.Connected.Subscribe(() =>
        {
            TellSettings();
            if (_seed != null && Game.Net.Session.IsHost)
                Make(_seed);
        });
        server.OnShared<List<string>>("chosen", keys =>
        {
            if (keys != null && !keys.Contains(Key))
                TellSettings();
        });
        server.OnShared<List<string>>("playing", worlds => _present = worlds ?? new());
        server.On<string>("key", key =>
        {
            _ctx.Settings.Set("PlayerKey", key);
            TellSettings();
            if (_seed?.Keys.Contains(key) == true)
                Make(_seed);   // (it came first)
        });
        server.OnShared<SharedSeed>("seeds", seed =>
        {
            if (seed == null || seed.Hash == _seed?.Hash)
                return;
            _seed = seed;
            if (Here)
                Make(seed);
        });
        server.On<WorldGifts>("gifts", gifts =>
        {
            if (Now?.Multiworld.Hash != gifts.Hash)
                return;
            foreach (var item in gifts.Items)
                _mine.TryAdd(item.Key, item);
            _done.UnionWith(gifts.Finished);
            foreach (var (world, name) in gifts.Names)
                _names[world] = name;
        });
        server.On<WorldEvent>("event", Hear);

        Trials.Multiworld(_mod, this);
        Game.Events.Program.WhilePaused.Subscribe(_ => Update());   // (the worlds made are kept, a menu open or not)
        Game.Events.Frame.Ended.Subscribe(_ =>
        {
            Update();
            Frame();
        });
    }

    private static string Me => Game.Players.Me?.Name ?? "";

    /// <summary>The host asks the server for a multiworld of the players there now.</summary>
    public void Ask()
    {
        TellSettings();
        _server?.Send("multiworld", "");
    }

    /// <summary>
    /// The host gives the seed its file plays to every player: how it is made, each PC making it again. False: it is one
    /// that was not made here (alttpr.com's and Archipelago's are files, never sent: each player needs the same one).
    /// </summary>
    public bool GiveMySeed(Seed seed)
    {
        if (!CanBeGiven(seed))
            return false;
        _server?.Send("same", new SharedSeed { Randomizer = seed.OptionList.Id, Code = seed.Code.ToList(), Settings = [JsonSerializer.SerializeToElement(seed.Options.ToJson())], Hash = seed.Hash });
        return true;
    }

    public static bool CanBeGiven(Seed seed) => seed is { Code: not null, Options: not null, OptionList: not null, Multiworld: null };

    // ---- the worlds made here ---------------------------------------------------------------------------------------------
    // (beside the game, which goes on: several worlds take a while on a small device)
    private void Make(SharedSeed asked)
    {
        if (SeedMaker.All.FirstOrDefault(m => m.List.Id == asked.Randomizer) is not { } maker || asked.Settings.Count == 0)
            return;
        var settings = asked.Settings.Select(s => OptionSet.FromJson(maker.List, s)).ToArray();
        int[] code = asked.Code.ToArray();
        if (asked.Players.Count == 0)
        {
            if (_mod.Seeds.Any(s => s.Hash == asked.Hash))
                return;
            _mod.BeforeMaking();
            _making = Task.Run(() => (new[] { maker.Make(settings[0], code) }, ""));
            return;
        }
        int me = asked.Keys.IndexOf(Key);
        if (me < 0 || maker is not ArchipelagoMaker worlds || settings.Length != asked.Players.Count
            || _mod.Seeds.Any(s => s.Multiworld?.Hash == asked.Hash && s.Multiworld.Slot == me))
            return;
        foreach (var (name, i) in ArchipelagoMaker.Named(asked.Players).Select((n, i) => (n, i)))
            settings[i]["name"] = name;
        _mod.BeforeMaking();
        Game.Ui.Notifications.Show(null, 0, "MAKING THE WORLDS", $"For {asked.Players.Count} players", 0xff4ec8f0);
        _making = Task.Run(() =>
        {
            var made = worlds.MakeAll(settings, code);
            return (new[] { made[me] }, Digest(made));
        });
    }

    // What lies where in all the worlds, and whose it is.
    private static string Digest(IEnumerable<MadeSeed> worlds)
    {
        var said = new StringBuilder();
        foreach (var world in worlds)
        {
            var seed = Seed.Parse(world.Text, "", default);
            foreach (var (place, item) in seed.Items.OrderBy(i => i.Key, StringComparer.Ordinal))
                said.Append(place).Append('=').Append(item).Append(':').Append(seed.Multiworld?.Owners.GetValueOrDefault(place, -1)).Append('\n');
        }
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(said.ToString())))[..16];
    }

    // The worlds just made: mine kept, the others only compared.
    private void Update()
    {
        if (_making is not { IsCompleted: true } making)
            return;
        _making = null;
        if (making.IsFaulted)
        {
            var why = making.Exception.GetBaseException();
            _ctx.LogWarning($"the server's seed {_seed?.Hash}: {why}");
            Game.Ui.Notifications.Show(null, 0, "NO SEED MADE", SeedMaking.Said(why), 0xff4060e0);
            return;
        }
        var (made, digest) = making.Result;
        bool worlds = digest.Length > 0;
        if (_mod.Folder.Add(made[0]) is { } seed)
            Game.Ui.Notifications.Show(null, 0, worlds ? "MULTIWORLD READY" : "THE HOST'S SEED", $"New game file: \"{seed.Name}\"", 0xff4ec8f0, big: true);
        if (worlds && Here)
            _server.Send("made", new WorldsMade { Hash = _seed.Hash, Digest = digest });
    }

    // ---- playing ----------------------------------------------------------------------------------------------------------
    private HashSet<string> Given => _ctx.FileData.Get("WorldsGave", new List<string>()).ToHashSet();

    private void Frame()
    {
        if (Now is not { } seed)
        {
            (_playing, _here) = ("", false);
            return;
        }
        var world = seed.Multiworld;
        string playing = $"{world.Hash}/{world.Slot}/{_ctx.FileData.File}";
        if (playing != _playing)   // (what the server said was for another file)
        {
            _mine.Clear();
            _done.Clear();
            _names.Clear();
            Said.Clear();
            (_playing, _here, _collected) = (playing, false, 0);
        }
        if (Here)
        {
            bool comes = !_here, finished = _mod.IsBeaten;
            // (once the game is beaten, all this world still holds for the others is theirs)
            if (comes || finished && !_finished)
                Tell(world, _mod.FoundIn(everything: finished).ToList(), comes, finished);
            _finished = finished;
        }
        _here = Here;
        if (Game.World.Module < GameModule.Dungeon)
            return;
        Receive();
        Collect(world);
        _death.Frame();
    }

    private void Tell(MultiworldRecord world, List<CrossedItem> found, bool comes, bool finished) =>
        _server.Send("news", new WorldNews { Hash = world.Hash, World = world.Slot, Name = Me, Comes = comes, Finished = finished, Found = found });

    private void Receive()
    {
        if (_mod.IsGiving || _mine.Count == 0)
            return;
        var given = Given;
        if (_mine.Values.FirstOrDefault(i => !given.Contains(i.Key)) is { } next)
            _mod.ReceiveFromWorld(next.Item, next.Key);
    }

    /// <summary>Link was given one: this file has it, and it is told on the screen.</summary>
    public void Got(string key, string item, ModImage picture)
    {
        _ctx.FileData.Set("WorldsGave", Given.Append(key).ToList());
        string from = _mine.GetValueOrDefault(key) is { } gift ? NameOf(gift.From) : "another world";
        _mod.Online.Hud.Held(Seed.Pretty(item), "from " + from, picture);
        _ctx.Log($"multiworld: {item} from {from} ({key})");
    }

    /// <summary>An item of this world is another player's: told to the server, now or when the game is back there.</summary>
    public void Found(int owner, string item, string location)
    {
        if (Now is not { } seed)
            return;
        var found = new CrossedItem { From = seed.Multiworld.Slot, To = owner, Item = item, Location = location };
        if (Here)
            Tell(seed.Multiworld, [found], false, _mod.IsBeaten);
        else
            Say(new RoomMessage(MessageKind.Item, true, [.. Sentence(found, seed.Multiworld.Slot), new(" · sent once you are back with them")]));
    }

    // What the others need no more, their game beaten, is not left to be found here.
    private void Collect(MultiworldRecord world)
    {
        if (!world.Collects || _done.Count == _collected)
            return;
        _collected = _done.Count;
        foreach (var left in _mod.FoundIn(everything: true).Where(i => _done.Contains(i.To)).ToList())
            _mod.TakeForAnother(left.Location);
    }

    // ---- what is told -----------------------------------------------------------------------------------------------------
    private void Hear(WorldEvent told)
    {
        if (told.Kind == "differ")
        {
            Game.Ui.Notifications.Show(null, 0, "THE WORLDS DIFFER", $"{told.Name}'s device made others: its items would be lost", 0xff4060e0);
            return;
        }
        if (Now is not { } seed || seed.Multiworld.Hash != told.Hash)
            return;
        int me = seed.Multiworld.Slot;
        if (told.Name.Length > 0)
            _names[told.World] = told.Name;
        string who = NameOf(told.World);
        if (told.Kind == "death")
        {
            if (!seed.Multiworld.Deaths)
                return;
            Say(new RoomMessage(MessageKind.News, $"{who} died."));
            _death.Come();
            return;
        }
        if (told.Kind == "finished")
        {
            _done.Add(told.World);
            Say(new RoomMessage(MessageKind.News, true, [new(told.World == me ? "You" : who, PartInk.Player), new(told.World == me ? " have finished! The others have what was left in your world." : " has finished, and gives the others what was left there.")]));
            return;
        }
        foreach (var item in told.Items)
            Say(new RoomMessage(MessageKind.Item, item.From == me || item.To == me, Sentence(item, me)));
    }

    private List<MessagePart> Sentence(CrossedItem item, int me)
    {
        var parts = new List<MessagePart> { new(item.From == me ? "You" : NameOf(item.From), PartInk.Player), new(item.To == me ? " found your " : " found "), new(Seed.Pretty(item.Item), PartInk.Item) };
        if (item.To != me)
            parts.AddRange([new(" for "), new(NameOf(item.To), PartInk.Player)]);
        else
            parts.AddRange([new(" · "), new(item.Location.StartsWith(RandomizerMod.ShopPlace) ? "a shop" : item.Location, PartInk.Place)]);
        return parts;
    }

    /// <summary>A world's player: the name it was made for (each has one of their own), or the one they have now.</summary>
    public string NameOf(int world) => Now?.Multiworld.Names?.ElementAtOrDefault(world) is { Length: > 0 } called ? called : _names.GetValueOrDefault(world) is { Length: > 0 } name ? name : $"player {world + 1}";

    private void Say(RoomMessage message)
    {
        Said.Add(message);
        if (Said.Count > MostSaid)
            Said.RemoveAt(0);
        _mod.Online.Hud.Show(message, _ctx.Settings.Get("OnlineMessages", MessagesShown.Mine));
        _ctx.Log("multiworld: " + message.Text);
    }
}
