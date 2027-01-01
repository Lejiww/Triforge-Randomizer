using Randomizer.Makers;
using Randomizer.Options;
using Triforge.Api;

namespace Randomizer;

/// <summary>
/// A randomizer for A Link to the Past, with the settings and the rules of the two there are: ALttPR (alttpr.com) and
/// Archipelago. When a new game file starts, the seed list (<see cref="SeedScreen"/>) asks which seed it plays (or the
/// original game) or makes a new one; the file keeps that choice for good. The mod's options show the same list: seeds
/// made, renamed, deleted; during a game, the seed played and its spoiler.
///
/// Options/ has the settings of each randomizer and their codes; Makers/ what makes a seed of them (the mod's first
/// generator, Gen/, keeps the codes already given); Seeds/ reads a seed's file, whoever made it, into one
/// <see cref="Seed"/> and its <see cref="GameRules"/>, all the game needs to play it; Screens/ the menus.
///
/// Items: each time the game is about to give one (Game.Events.Player.ItemGiving), the mod finds which location of the randomizer
/// it comes from (see <see cref="Locations"/>) and gives the seed's item there instead (see <see cref="Items"/>), once
/// per location and game file. The items that share a place of the item menu are all kept (<see cref="Slots"/>), and the
/// places that ask the inventory whether they were visited ask the seed instead (<see cref="Places"/>). Open mode
/// starts the file after Zelda's rescue, as the randomizer does.
/// </summary>
public sealed class RandomizerMod : Mod
{
    public override string Id => "Randomizer";
    public override string Name => "Randomizer";
    public override Version Version => new(3, 0, 0);
    public override string Author => "Lejiww";
    public override string Website => "https://github.com/Lejiww/Triforge-Randomizer";
    public override string Description =>
        "Beta. The randomizers of alttpr.com and Archipelago in Triforge: the game's items are shuffled, and each game file " +
        "keeps its own seed. Play alone or, with Archipelago, online with others.\n\n" +
        "NEW IN 3.0\n" +
        "- Your trackers: the items, the dungeons, the maps and your last finds, round the game while you play, in a window of their own, " +
        "or in your stream. Take one of the 16 ready made, then change what you like: each choice shows at once.\n" +
        "- Pots: a seed can shuffle what the pots of the whole world hide. Off until you choose it.\n" +
        "- Your own marks on the tracker's map: come back here, leave it aside, or the item you need there.\n\n" +
        "THIS IS A BETA\n" +
        "This version is large and still young. Whole games were played with it before its release, but few people have used it yet: " +
        "expect some faults, a wrong text or picture, sometimes a seed that has to be started again. Save often, and avoid it for " +
        "races that count. Please report what goes wrong, with the seed's code or file: " +
        "https://github.com/Lejiww/Triforge-Randomizer/issues\n\n" +
        "TO START\n" +
        "Start a new game file: the Randomizer asks for its seed. Make one, open one you were given, or play the original game. " +
        "A file already started keeps what it was started with.\n\n" +
        "MAKE A SEED\n" +
        "- ALttPR, with the settings of alttpr.com: its presets, its Customizer, a seed of the day.\n" +
        "- Archipelago (0.6.8), with all its options for A Link to the Past, for one or several players.\n" +
        "- World state (Standard, Open, Inverted, Retro), goals, swords, keys and dungeon items, entrances, bosses, enemies, " +
        "shops, pots, hints, glitched logics, timers.\n\n" +
        "OPEN AND SHARE\n" +
        "- Seeds, spoilers, patches and settings of both open here, and yours are saved in their formats. A seed of alttpr.com " +
        "opens by its link or its code too.\n" +
        "- The games of Archipelago's beta (A Link to the Past Beta, by Alchav) open as well, alone or online: the bosses' prizes " +
        "anywhere, key rings, weapons and enemies that change, rooms of puzzles mixed.\n" +
        "- Some patches need your own Japanese 1.0 copy of the game, added in the launcher's Game data. The mod holds no game " +
        "file and makes no ROM.\n\n" +
        "PLAY ONLINE\n" +
        "- Join a game of Archipelago, other games included. The mod asks before it goes on the Internet.\n" +
        "- A game between players of Triforge alone needs the Multiplayer mod, which is not out yet.\n\n" +
        "WHILE YOU PLAY\n" +
        "- A tracker with the map of what is left (Tab, or the controller's left trigger; on a phone, tap the counter), and your own marks on it.\n" +
        "- Your trackers: 34 scenes and 43 designs, with a place for your camera or the chat. For a stream, a page is open on your " +
        "computer only, and nothing is sent anywhere. In the options: Mods, Randomizer, My trackers.\n" +
        "- Hearts, menu speed, colors, sounds and Link's character (.zspr files) to choose.\n" +
        "- Everything is done with the controller, the keyboard, the mouse or the fingers.";

    /// <summary>What Triforge offers to open with it from outside (the game's own ROM stays with the launcher, as game data).</summary>
    public override string[] Opens => SeenFile.Kinds;

    /// <summary>The player's seeds, and the folder they are in.</summary>
    internal SeedFolder Folder { get; private set; }
    internal List<Seed> Seeds => Folder.Seeds;

    /// <summary>What the player sets once for all their seeds.</summary>
    internal PlayerComfort Comfort { get; private set; }

    /// <summary>The player allowed the mod to ask alttpr.com for the seeds they give the link of.</summary>
    internal bool MayAskTheSite { get => _ctx.Settings.Get("AskAlttpr", false); set => _ctx.Settings.Set("AskAlttpr", value); }

    /// <summary>The player allowed the mod to connect to the servers of the games they join.</summary>
    internal bool MayPlayOnline { get => _ctx.Settings.Get("PlayOnline", false); set => _ctx.Settings.Set("PlayOnline", value); }

    private ModContext _ctx;
    private SeedRecord _playing;          // the game file's seed, null: the original game
    private HashSet<string> _taken = new(); // its locations already given
    private readonly HashSet<string> _unknownLogged = new();

    // The game saves the file: what was found in it (kept at each find too).
    public override void OnSaving(ModFileData data)
    {
        data.Set("Taken", _taken.ToList());
        _run?.Save(data);
        Boards?.Save(data);
    }

    /// <summary>The seed the server plays (its name and hash): the players must play the same one.</summary>
    internal sealed class ServerSeed
    {
        public string Name { get; set; }
        public string Hash { get; set; }
    }

    /// <summary>
    /// Its part on the server: the seed the server's game file plays, given to every player. The seed itself is never
    /// sent (no file goes over the network): a player without it, or playing another, is told which to choose.
    /// </summary>
    public override void LoadServer(ModServer server)
    {
        server.Share("seed", () => PlayingSeed is { } s ? new ServerSeed { Name = s.Name, Hash = s.Hash } : null, perSecond: 1);
        _ = new MultiworldServer(_ctx, server);
    }

    /// <summary>The multiworlds of Triforge's server: each PC makes its own world, the items cross.</summary>
    internal MultiworldPlay Multiworld { get; private set; }

    /// <summary>The multiworld the game file plays (null: a seed alone, or the original game).</summary>
    internal MultiworldRecord PlayingMultiworld => _playing?.Multiworld;

    /// <summary>An item from another world of the server's multiworld, held up as soon as Link is free (the place it was found in, which gives once).</summary>
    internal void ReceiveFromWorld(string item, string key) => _queue.Enqueue(new(item) { From = Sender.Server, Key = key });

    /// <summary>What this game file found for the other players of its multiworld, or all that its world holds for them.</summary>
    internal IEnumerable<CrossedItem> FoundIn(bool everything)
    {
        if (_playing?.Multiworld is not { } world)
            yield break;
        foreach (var (location, owner) in world.Owners)
            if (owner != world.Slot && (everything || _taken.Contains(location)) && _playing.Items.TryGetValue(location, out var item))
                yield return new() { From = world.Slot, To = owner, Item = item, Location = location };
        foreach (var (place, owner, item) in _retro.ForOthers(everything))
            yield return new() { From = world.Slot, To = owner, Item = item, Location = ShopPlace + place };
    }

    /// <summary>What the name of a shop's place begins with, its number after.</summary>
    internal const string ShopPlace = "Shop ";

    internal void Log(string what) => _ctx.Log(what);

    /// <summary>A place of the seed still closed, null: none is (<see cref="Trials"/>).</summary>
    internal string NextPlace() => _playing?.Items.Keys.OrderBy(k => k.GetHashCode() & 0xff).FirstOrDefault(k => !_taken.Contains(k) && !k.Contains("Prize"));

    /// <summary>A place opened without going there (<see cref="Trials"/>).</summary>
    internal void Open(string location) => Grant(location);
    internal bool HasOpened(string location) => _taken.Contains(location);

    /// <summary>The same seed played on a server of Archipelago.</summary>
    internal OnlineGame Online { get; private set; }

    /// <summary>The next item of the online game, held up as soon as Link is free.</summary>
    internal void ReceiveOnline(string item) => _queue.Enqueue(new(item) { From = Sender.Room });
    internal bool IsGiving => _queue.Count > 0;

    /// <summary>The numbers Archipelago's network gives the places opened in this game file, those of its shops with them.</summary>
    internal IEnumerable<long> PlacesOpened()
    {
        foreach (string location in _taken)
            if (Randomizer.Online.PlaceNumbers.Of(location, _playing.Rules.PrizesAnywhere) is int number)
                yield return number;
        foreach (var (place, times) in _ctx.FileData.Get("Sold", new Dictionary<int, int>()))
            if (times > 0)
                yield return Randomizer.Online.PlaceNumbers.OfSold(place);
    }

    /// <summary>What another player took of theirs in this world: nothing is left there. (Not at the bosses, nor what the
    /// story needs Link to take himself.)</summary>
    internal void TakeForAnother(int number)
    {
        if (Randomizer.Online.PlaceNumbers.Sold(number) is int place)
            _retro.TakeForAnother(place);
        else if (Randomizer.Online.PlaceNumbers.Name(number) is { } location)
            TakeForAnother(location);
    }

    /// <summary>The same by the location's name, as Triforge's server says it.</summary>
    internal void TakeForAnother(string location)
    {
        if (location.StartsWith(ShopPlace))
        {
            if (int.TryParse(location[ShopPlace.Length..], out int place))
                _retro.TakeForAnother(place);
            return;
        }
        if (_taken.Contains(location) || OwnerOf(location) == null || location.EndsWith(" - Boss") || location is "Sahasrahla" or "Master Sword Pedestal")
            return;
        _taken.Add(location);
        _ctx.FileData.Set("Taken", _taken.ToList());
        Locations.MarkTaken(location);
    }

    private string _toldSeed;

    // the player's part: the server's seed compared with the one played here
    private void FollowServerSeed(ModContext ctx) => ctx.Server.OnShared<ServerSeed>("seed", s =>
    {
        if (!ctx.Server.IsRemote || s == null || !Game.World.IsPlaying || PlayingSeed?.Hash == s.Hash || _toldSeed == s.Hash)
            return;
        _toldSeed = s.Hash;
        bool have = Seeds.Any(x => x.Hash == s.Hash);
        Game.Ui.Notifications.Show(null, 0, "THE SERVER'S SEED", have ? $"Play \"{s.Name}\"" : $"Not here: \"{s.Name}\"", 0xff4060e0);
    });

    public override void Load(ModContext ctx)
    {
        FollowServerSeed(ctx);
        Multiworld = new MultiworldPlay(this, ctx);
        _ctx = ctx;
        Online = new OnlineGame(this, ctx);
        Multiworld.LoadPlayer(ctx.Server);
        _slots = new Slots(ctx, () => _playing?.Rules.Powers);
        Comfort = new PlayerComfort(ctx, () => _playing, _slots) { MessagesChanged = m => Online?.ShowMessages(m) };
        _places = new Places(l => _taken.Contains(l), Grant, () => _slots.HasFlute);
        Game.Events.Frame.Ended.Subscribe(_ => _places.Frame());   // (first of all: the game's memory as Link has it)
        _own = new OwnItems(ctx, () => _playing, () => Found());
        _retro = new Retro(ctx, _own, Take, item =>
        {
            Game.Memory.link_player_handler_state = 0;   // (with the Pegasus Boots, the A pressed for it has just started a dash)
            _queue.Enqueue(new(item));
        }, (owner, item, place) => _queue.Enqueue(new(item) { Owner = owner, Shop = place }), () => _run.Bought());
        _romRules = new RomRules(() => _playing, l => _taken.Contains(l));
        _bees = new RoamingBees();
        _ = new SeedPots(() => _playing, l => _taken.Contains(l), l => OwnerOf(l) != null, () => Comfort.Of("pot_marks") != "false", (item, location) =>
        {
            GotItem(item);
            Take(location);
            Boards.Found(item, location);
        });
        Entrances.Log = ctx.Log;
        Entrances.Load();
        _goals = new Goals(ctx, () => _playing, l => _taken.Contains(l), Take);
        _run = new RunRecord(ctx, () => _playing);
        _clock = new RunClock(() => _playing, _run, _goals.Win);
        _ = new EndCredits(() => _playing, _run, () => Game.Ui.Screens.Open(new FinishedScreen(this, true)));
        _ = new DeepWater(() => _playing?.Rules);
        _words = new RomWords(() => _playing, l => _taken.Contains(l), _goals, _slots, ctx.Log);
        _goals.MurahdahlasWords = () => _words.OfMurahdahla;
        _seen = new Discoveries(ctx, () => _playing, () => _taken, Found);
        _retro.Visited = _seen.Shop;
        Tracker = new Tracker(ctx, () => _playing, () => PlayingSeed, _seen, () => (Changes, Found().Count(), Game.Story.Progress));
        Game.Items.Places.Tell(ctx, () => Tracks ? Tracker.Places() : null);
        Game.Events.Frame.Ended.Subscribe(_ => OpenTracker());
        Boards = new Boards.BoardPlayer(this, ctx, _goals, _run);
        Game.Events.Frame.Ended.Subscribe(_ => { Boards.Played(); Boards.Update(); });
        Game.Events.Program.WhilePaused.Subscribe(_ => Boards.Update());
        _map = new PrizeMap(_ctx, () => _playing, l => _taken.Contains(l), _seen);
        _hud = new RomHud(() => _playing, l => _taken.Contains(l), _goals, _clock, Comfort) { EndlessMagic = () => _romRules.EndlessMagic, HasSilvers = () => _slots.HasSilverArrows };
        Roms.RomEnemies.GameList = EnemyRooms.GameLists();
        Roms.RomEnemies.GameNumbers = EnemyRooms.GameNumbers();
        Folder = new SeedFolder(ctx.PathOf("Seeds"), text => ctx.Log(text), JapaneseGame);
        Folder.Load((name, at, count) => ctx.Progress($"Seeds: {name}", at, count));

        Game.Events.Program.FileGiven.Subscribe(FileGiven);
        ctx.AddMenu("Seeds", () => new SeedScreen(this, InGame ? SeedListUse.InGame : SeedListUse.Options));
        ctx.AddMenu("This game file", BuildInfo);
        ctx.AddMenu("Tracker", () => new TrackerScreen(this));
        ctx.AddMenu("My trackers", () => new BoardsScreen(this));
        ctx.AddMenu("Comfort", () => new ComfortScreen(this));
        ctx.AddMenu("Online game", OnlinePage);
        ctx.AddMenu("Multiworld", BuildMultiworld);
        _corner = new CornerHud(Corner);
        Game.Events.Game.FileStarted.Subscribe(_ => FileStarted());
        Game.Events.Game.StateLoaded.Subscribe(_ => ReadFile());
        Game.Events.Player.ItemGiving.Subscribe(Give);
        Game.Events.Sprites.PickingUp.Subscribe(PickingUp);
        Game.Items.Looks.StandingPicture = Shown;
        Game.Ui.Hud.AddFixed(DrawBlack);
        // the dungeons' items found anywhere: put in their own dungeon, named, all of them on a page of the inventory
        Game.Events.Frame.Ended.Subscribe(_ => _dungeonItems.AfterFrame());
        Game.Items.Inventory.AddPage(new DungeonItems.Page(() => _playing?.Rules.DungeonItemsShown ?? DungeonItemKinds.None));
        Trials.WriteArt();
        Trials.OpenScreen(this);
        Trials.Trackers(this);
        Trials.PotRun(this);
        Game.Events.Frame.Ended.Subscribe(_ => Online.Frame());
        Game.Events.Program.WhilePaused.Subscribe(_ => Online.Update());
        Game.Events.Frame.Ended.Subscribe(_ => AfterFrame());
        Game.Events.Frame.Ended.Subscribe(_ =>
        {
            _run.Frame();
            _clock.Frame();
            _hud.Frame();
            Comfort.Frame();
        });
        Game.Events.Text.Showing.Subscribe(FairyPonds);
        // Texts skipped (a setting, on by default, for the seeds without their own texts): a seeded file skips every
        // text that asks nothing, as the randomizers' quick text does; the questions (save, buy...) still show, but
        // the crystal maidens' "do you understand?" (0x13A, their text skipped; the first answer: on).
        Game.Events.Text.Showing.Subscribe(e =>
        {
            // (the seed's hints always show: the telepathic tiles, Sahasrahla, the bomb shop...; and Murahdahla)
            if (_playing != null && !_words.Speaks && (!e.HasChoice || e.Message.Id == MessageId.MaidenDoYouUnderstandChoice) && Comfort.Settings.On("no_dialogues") && !_playing.Hints.ContainsKey((int)e.Message.Id)
                && _goals?.Says(e.Message) != true)
                e.Skip = true;
        });
        Game.Events.Game.ModuleChanged.Subscribe(e =>
        {
            if (e.Current == GameModule.FileSelect)
                ReadFileSelect();   // also back from copying or erasing a file
            // Ganon beaten: the seed's spoiler may be read in the options from now on
            if (_playing != null && e.Current is GameModule.TriforceRoom or GameModule.Credits && !_ctx.FileData.Get("Beaten", false))
            {
                _ctx.FileData.Set("Beaten", true);
                _ctx.FileData.Save();
            }
        });
        Game.Events.Frame.Ended.Subscribe(_ => DrawFileSelect());
        Game.Ui.Hud.AddFixed(DrawFileSelectCodes);
    }

    // The file select: the seed of the file under the fairy, its code in pictures, or "RND" and its name.
    private readonly ModImage[] _fileSeed = new ModImage[4];
    private ModImage _rnd, _codeTitle;

    private readonly List<int>[] _fileCode = new List<int>[4];
    private readonly bool[] _fileRom = new bool[4];   // the code is its ROM's five items

    // The code of the seed of the file under the fairy (the generator's 7 items, or the 5 its ROM shows there), in HD over the game's picture, in the empty corner
    // right of COPY / ERASE (under the names there is no room once a file has two rows of hearts): its title on the
    // ERASE line, the pictures under it, about 11 game pixels each, sharp.
    private void DrawFileSelectCodes(Triforge.Presentation.Ui.UiPainter p)
    {
        if (Game.World.Module != GameModule.FileSelect)
            return;
        int f = Game.Memory.g_ram[0xc8] + 1;   // (selectfile_R16: the fairy's line)
        if (f > 3 || _fileCode[f] is not { } code)
            return;
        int size = 16 * Math.Max(1, (int)(11.5f * p.GameScale / 16)), gap = (int)Math.Ceiling(p.GameScale);
        var at = p.GamePoint(kCodeX, 0xbf);
        for (int i = 0; i < code.Count; i++)
            p.Image(_fileRom[f] ? CodeIcons.OfRom(code[i]) : CodeIcons.Of(code[i]), 0, new Microsoft.Xna.Framework.Rectangle((int)at.X + i * (size + gap), (int)at.Y, size, size));
    }

    private const int kCodeX = 150;   // the corner's left (COPY PLAYER ends at 143)

    private void ReadFileSelect()
    {
        for (int f = 1; f <= 3; f++)
        {
            var s = Game.File.HasSave(f) ? _ctx.FileData.GetOf<SeedRecord>(f, "Seed") : null;
            _fileCode[f] = s?.ScreenCode ?? (s?.Code is { Count: Gen.SeedCode.Length } c ? c : null);
            _fileRom[f] = s?.ScreenCode != null;
            _fileSeed[f] = s != null && _fileCode[f] == null ? ModImage.Text(s.Hash.Length != 0 ? s.Hash : s.Name) : null;
        }
    }

    // The title of the seed shown in the corner (DrawFileSelectCodes draws a generator's code under it).
    private void DrawFileSelect()
    {
        if (Game.World.Module != GameModule.FileSelect)
            return;
        _rnd ??= ModImage.Text("RND", 0xff38c8f8);   // gold
        _codeTitle ??= ModImage.Text("SEED CODE", 0xff38c8f8);
        // the file under the fairy: its seed in the corner right of COPY / ERASE ("SEED CODE" over the generator's code,
        // "RND" over an alttpr.com seed's hash)
        int f = Game.Memory.g_ram[0xc8] + 1;
        if (f > 3)
            return;
        if (_fileCode[f] != null)
            Game.Graphics.DrawHud(_codeTitle, 0, kCodeX, 0xb0);
        else if (_fileSeed[f] is { } seed)
        {
            Game.Graphics.DrawHud(_rnd, 0, kCodeX, 0xb0);
            Game.Graphics.DrawHud(seed, 0, kCodeX, 0xc0);
        }
    }

    private Slots _slots;
    private Places _places;
    // Items waiting for Link to be free to hold them up.
    private readonly Queue<Waiting> _queue = new();

    private enum Sender { None, Server, Room }

    private sealed record Waiting(string Item)
    {
        /// <summary>The location it is given for, taken once Link has it; null for a starting item or one of another world.</summary>
        public string Location { get; init; }
        /// <summary>Whose it is when it is another player's: Link holds it up and gets nothing.</summary>
        public int? Owner { get; init; }
        /// <summary>Bought for another: the shop's place.</summary>
        public int? Shop { get; init; }
        /// <summary>It comes from another world: which way, and where it was found (Triforge's server).</summary>
        public Sender From { get; init; }
        public string Key { get; init; }
    }

    private bool _receiving;   // Game.Link.Receive of the mod's own: not a location
    private string _received;  // what it gave
    private int[] _levels;     // the levels Link had before the item being given (KeepLevels)

    // After each frame: the items that share a place, and the items waiting to be given.
    private void AfterFrame()
    {
        Inverted.Frame();   // (the inverted world's tiles that follow the story)
        if (_playing == null || (int)Game.World.Module < 7)
            return;
        NoSwordScene();
        KeepLevels();
        _slots.Frame();
        _own.Frame();
        SwordBack();
        if (_queue.Count == 0)
            return;
        var waiting = _queue.Peek();
        var (location, item) = (waiting.Location, waiting.Item);
        _levels = Levels();
        _receiving = true;   // (which item it is now is worked out once Link can have it: Give)
        _received = null;
        bool given = Game.Link.Receive(ReceiptId.OneRupee);
        _receiving = false;
        if (!given)
        {
            _levels = null;
            return;
        }
        _dungeonItems.AfterFrame();   // (a key of another dungeon is never in his hand, not even now)
        _queue.Dequeue();
        if (waiting.Owner is int owner)
        {
            TellOwner(owner, item, location, waiting.Shop);
            return;
        }
        item = _received ?? item;
        if (!_words.Found(item))
            DungeonItems.Tell(item);
        GotItem(item);
        if (waiting.From != Sender.None)
        {
            if (waiting.From == Sender.Room)
                Online.Got(item, _own.Look(item));
            else
                Multiworld.Got(waiting.Key, item, _own.Look(item));
            Boards.Found(item, "From another player");
            _ctx.FileData.Set("FromOthers", _ctx.FileData.Get("FromOthers", new List<string>()).Append(item).ToList());
        }
        else if (location != null)
        {
            Take(location);
            Boards.Found(item, location);
        }
    }

    /// <summary>
    /// Gives a location's item where the game has no item of its own to replace (the Mad Batter, the fairies' ponds):
    /// held up once Link is free, the location taken then.
    /// </summary>
    private void Grant(string location)
    {
        if (_playing == null || _taken.Contains(location) || _queue.Any(q => q.Location == location) || !_playing.Items.TryGetValue(location, out var item))
            return;
        if (OwnerOf(location) is not int owner)
        {
            _queue.Enqueue(new(item) { Location = location });
            return;
        }
        if (_playing.Rules.AsTheirRoms)
        {
            _queue.Enqueue(new(item) { Location = location, Owner = owner });
            return;
        }
        TellOwner(owner, item, location);
        _queue.Enqueue(new("OneRupee"));   // (as at the other places: another player's item shown as a rupee)
    }

    // The item of a location is another player's: they are told, it is theirs.
    private void TellOwner(int owner, string item, string location, int? shop = null)
    {
        if (location != null)
            Take(location);
        if (_playing.Online != null)
            Online.Found(owner, item);
        else
            Multiworld.Found(owner, item, location ?? ShopPlace + shop);
    }

    // Another player's item as the randomizers' ROMs show it: held up for what it is, with a sound of its own, and nothing given.
    private void HoldUpForAnother(ItemGivingArgs a, string item)
    {
        a.Item = (ReceiptId)0x34;
        (a.Picture, a.GivesNothing) = (_own.Look(item), true);
        Game.Memory.sound_effect_2 = SentAway;
    }

    private const int SentAway = 0x33;

    // The player a location's item is for when it is another one of the multiworld, else null.
    private int? OwnerOf(string location) =>
        _playing?.Multiworld is { } mw && mw.Owners.TryGetValue(location, out int owner) && owner != mw.Slot ? owner : null;

    // The fairies' ponds (the Waterfall of Wishing, the Pyramid): each holds two of the seed's items, given as soon as
    // Link comes to her, nothing thrown in (alttpr's fairies are two chests); then she has nothing more.
    private void FairyPonds(MessageShowingArgs e)
    {
        if (_playing is not { Rules.AsTheirRoms: false } || !Game.World.IsIndoors || e.Message.Id is not (MessageId.MysteriousPondOffer or MessageId.MysteriousPondDontDoIt1))
            return;
        string pond = Game.World.Room == RoomId.WaterfallOfWishingAndStorytellerCave3 ? "Waterfall Fairy"
            : Game.World.Room == RoomId.PyramidFairy ? "Pyramid Fairy" : null;
        if (pond == null)
            return;
        e.Skip = true;
        e.Answer = 1;   // (nothing thrown)
        if (e.Message.Id == MessageId.MysteriousPondDontDoIt1)
            return;
        Grant(pond + " - Left");
        Grant(pond + " - Right");
    }

    // The Master Sword's own scene (Sahasrahla's words) is the pedestal's: the game has none in a room, where it would
    // wait for its end forever. The sword is held up as any other item, with the words of a stronger sword.
    private const int MasterSwordScene = 43, HeldUp = 0x22, SceneLight = 0x35;

    private static void NoSwordScene()
    {
        var m = Game.Memory;
        if (m.submodule_index != MasterSwordScene || Game.Rules.World.Corrected.HasFlag(GameFaults.CeremonyFollowsSword))
            return;   // (there, the scene is the pedestal's, whatever it gives)
        for (int k = 0; k < 10; k++)
        {
            if (m.ancilla_type[k] == SceneLight)
                m.ancilla_type[k] = 0;
            if (m.ancilla_type[k] != HeldUp || m.ancilla_item_to_link[k] != (int)ReceiptId.MasterSword)
                continue;
            m.ancilla_item_to_link[k] = (int)ReceiptId.TemperedSword;   // (the same picture)
            m.submodule_index = 0;
            m.sound_effect_1 = 0;
            m.sound_effect_2 = 15;
        }
    }

    // An item never makes Link weaker: a seed that names its swords, shields, mails or bows (alttpr's customizer) may give
    // the lesser one last.
    private static readonly Equipment[] kKept = { Equipment.Sword, Equipment.Shield, Equipment.Armor, Equipment.Gloves };

    private static int[] Levels() => kKept.Select(e => Game.Items[e].OwnedLevel).Append(Game.Items[ItemId.Bow].Level).ToArray();

    private void KeepLevels()
    {
        if (_levels is not { } before)
            return;
        _levels = null;
        var now = Levels();
        for (int i = 0; i < kKept.Length; i++)
            if (now[i] < before[i])
                Game.Items[kKept[i]].Level = before[i];
        if (now[^1] < before[^1])
            Game.Items[ItemId.Bow].Level = before[^1];
    }

    // A game file saved while the smiths had Link's sword: the sword its
    // items say, back in his hand; their work goes on.
    private void SwordBack()
    {
        if (!Game.Items[Equipment.Sword].IsAtSmiths)
            return;
        int level = _playing.Rules.FirstSave?.GetValueOrDefault(0x359) is int first and < 0xff ? first : 0, next = level;   // (the one he started with)
        foreach (var item in Found())
        {
            if (item == "ProgressiveSword")
                next++;
            level = Math.Max(level, item switch { "L1Sword" or "L1SwordAndShield" => 1, "L2Sword" or "MasterSword" => 2, "L3Sword" => 3, "L4Sword" => 4, _ => 0 });
        }
        Game.Items[Equipment.Sword].Level = Math.Max(level, Math.Min(next, _playing.Rules.Swords.Count));
        _ctx.Log($"file {_ctx.FileData.File}: the sword back from the smiths");
    }

    // The items of the seed Link found in this game file: those of the locations taken (his own), those he started with,
    // those the other players of a multiworld sent.
    private IEnumerable<string> Found() =>
        _taken.Where(l => OwnerOf(l) == null && _playing.Items.ContainsKey(l)).Select(l => _playing.Items[l])
            .Concat(_playing.Rules.FirstSave == null && _ctx.FileData.Get("Started", true) ? _playing.Equipped : new List<string>())   // (else in the save itself)
            .Concat(_ctx.FileData.Get("FromOthers", new List<string>()))
            .Concat(_ctx.FileData.Get("Bought", new List<string>()));

    // The top right corner: the places opened, which a finger opens as the tracker, the connection.
    private IEnumerable<Pills.Pill> Corner()
    {
        bool finger = Tracks && Game.Controls.ByTouch;
        if (_playing != null && Comfort.Settings.On("item_counter"))
        {
            if (_counted.Of != _playing || _counted.Changes != Changes)
            {
                var (taken, all) = Places();
                _counted = (_playing, Changes, Pills.Items(taken, all));
            }
            yield return _counted.Shown with { Opens = finger };
        }
        else if (finger)
            yield return new Pills.Pill("Tracker", Triforge.Presentation.Ui.UiTheme.Text, Opens: true);
        if (Online.Hud.Connection is { } connection)
            yield return connection;
    }

    private (SeedRecord Of, (int, int) Changes, Pills.Pill Shown) _counted;

    /// <summary>Changes with each place emptied.</summary>
    private (int, int) Changes => (_taken.Count, _retro.Sales);

    private (SeedRecord Of, ILookup<string, string> Places) _byArea;

    /// <summary>The seed's places that count in a dungeon, by the name they begin with.</summary>
    internal IEnumerable<string> PlacesOf(string dungeon)
    {
        if (_byArea.Of != _playing)
            _byArea = (_playing, Tracking.Checks.Of(_playing).ToLookup(place => place.IndexOf(" - ") is > 0 and var cut ? place[..cut] : place));
        return _byArea.Places[dungeon];
    }

    /// <summary>The seed's places that count: how many are emptied, of how many.</summary>
    internal (int Taken, int All) Places()
    {
        var sold = _ctx.FileData.Get("Sold", new Dictionary<int, int>());
        var emptied = Tracking.Checks.Sold(_playing).Where(s => sold.GetValueOrDefault(s.Place) > 0).Select(s => s.Name).ToHashSet();
        var all = Tracking.Checks.Of(_playing);
        return (all.Count(place => _taken.Contains(place) || emptied.Contains(place)), all.Count);
    }

    private void Take(string location)
    {
        if (_taken.Add(location))
            _run.Taken(location);
        _ctx.FileData.Set("Taken", _taken.ToList());   // written when the game saves the file, with what was found
    }

    /// <summary>
    /// The seed screen's choice for the new game file (null: the original game): written to the file at once, and
    /// the file plays it from now on.
    /// </summary>
    internal void Choose(Seed seed)
    {
        _ctx.Settings.Set("Last", seed?.Hash ?? "");
        _ctx.Log(seed == null ? $"file {_ctx.FileData.File}: the original game" : $"file {_ctx.FileData.File}: seed {seed.Name} ({seed.Hash})");
        var data = _ctx.FileData;
        if (seed != null && seed.Problem.Length == 0)
        {
            data.Set("Seed", SeedRecord.Of(seed));
            data.Set("Taken", new List<string>());
            data.Remove("Seen");
            data.Set("Started", false);   // the seed is the file's at once, its start (below) only once the game saves
        }
        else
            data.Remove("Seed");
        data.Save();
        ReadFile();
        Start();
        Entrances.FileLoaded();   // (its world is known only now: FileStarted came before the choice)
    }

    // The seed's start (open mode's story, the starting items): in the game file once the game saves it. A file left
    // without saving after its seed was chosen gets it again when it is loaded.
    private void Start()
    {
        if (_playing == null || _ctx.FileData.Get("Started", true))
            return;
        if (_playing.Rules.FirstSave != null)
        {
            FirstSave.Put(_playing.Rules, _slots, _own);
            _ctx.FileData.Set("Started", true);
            return;
        }
        if (_playing.Rules.Start != StoryStart.Rain)
            StartOpen();
        if (_playing.Rules.PyramidOpen)
            Game.World.Areas[AreaId.Pyramid].Flags |= 0x20;   // save_ow_event_info[0x5B]: the hole
        // (a file whose record does not hold them: the seed's own)
        var equipped = _playing.Equipped.Count > 0 ? _playing.Equipped
            : Seeds.FirstOrDefault(s => s.Hash == _playing.Hash)?.Equipped ?? new List<string>();
        foreach (var item in equipped.Where(e => e != "BossHeartContainer"))
            _queue.Enqueue(new(item));   // held up one after the other
        _ctx.FileData.Set("Started", true);
    }

    /// <summary>The seed chosen last time (its hash), to start the list on it.</summary>
    internal string LastHash => _ctx.Settings.Get("Last", "");

    /// <summary>The game file's Ganon is beaten (or its goal reached).</summary>
    internal bool IsBeaten => _ctx.FileData.Get("Beaten", false);

    /// <summary>What the game file's game counted until then.</summary>
    internal RunCounts Run => _run.Counts;

    /// <summary>The spoiler of the file's seed may be shown: Ganon beaten, or the player asked for it already.</summary>
    internal bool SpoilerAllowed => _ctx.FileData.Get("Beaten", false) || _ctx.FileData.Get("SpoilerShown", false);

    /// <summary>The player asks for the spoiler before Ganon: the file keeps it shown for good.</summary>
    internal void RevealSpoiler()
    {
        _ctx.FileData.Set("SpoilerShown", true);
        _ctx.Log($"file {_ctx.FileData.File}: the spoiler shown before Ganon");
    }

    /// <summary>
    /// The game file's seed as the list shows it: the one of the Seeds folder, else the copy the game file keeps
    /// (the seed deleted there since), null for the original game or a file that keeps no copy.
    /// </summary>
    internal Seed PlayingSeed
    {
        get
        {
            if (_playing == null)
                return null;
            if (Seeds.FirstOrDefault(s => s.Hash == _playing.Hash) is { } inFolder)
                return inFolder;
            if (_playing.File.Length == 0)
                return null;
            if (_playingCopy?.Hash != _playing.Hash)
            {
                try { _playingCopy = Seed.Parse(_playing.File, "", _playing.Made); }
                catch (System.Text.Json.JsonException) { _playingCopy = null; }
            }
            return _playingCopy;
        }
    }

    private Seed _playingCopy;

    /// <summary>The game file's seed, null for the original game (or no file played).</summary>
    internal SeedRecord Playing => _playing;

    /// <summary>A game file is being played (the options opened from the pause menu, not from the title).</summary>
    internal bool InGame => _ctx.FileData.File != 0 && Game.World.Module is >= GameModule.LoadingFile and not GameModule.Attract;

    /// <summary>The game files (1-3) that play a seed.</summary>
    internal List<int> FilesPlaying(Seed seed)
    {
        // (read again twice a second at most: the lists ask it for each seed they draw)
        if (_filesSeeds == null || Environment.TickCount64 - _filesReadAt >= 500)
        {
            _filesSeeds = new string[4];
            for (int f = 1; f <= 3; f++)
                _filesSeeds[f] = Game.File.HasSave(f) ? _ctx.FileData.GetOf<SeedRecord>(f, "Seed")?.Hash : null;
            _filesReadAt = Environment.TickCount64;
        }
        var files = new List<int>();
        for (int f = 1; f <= 3; f++)
            if (_filesSeeds[f] == seed.Hash && seed.Hash != null)
                files.Add(f);
        if (_ctx.FileData.File != 0 && _playing?.Hash == seed.Hash && !files.Contains(_ctx.FileData.File))
            files.Add(_ctx.FileData.File);   // a new file not saved yet
        files.Sort();
        return files;
    }

    private string[] _filesSeeds;   // the seed each game file plays, as it was saved
    private long _filesReadAt;

    /// <summary>The seeds as the list shows them: those a game file plays first, then the newest first.</summary>
    internal List<Seed> SortedSeeds() =>
        Seeds.OrderByDescending(s => FilesPlaying(s).Count > 0).ThenByDescending(s => s.Made)
             .ThenBy(s => s.Name, StringComparer.OrdinalIgnoreCase).ToList();

    /// <summary>The generators a new seed can be made with.</summary>
    internal SeedMaker[] Makers => SeedMaker.ForNewSeeds;

    /// <summary>The randomizer the last seed was made with ("" the first time).</summary>
    internal string LastRandomizer => _ctx.Settings.Get("LastRandomizer", "");

    /// <summary>A randomizer's settings as they were last used (its defaults the first time).</summary>
    internal OptionSet LastSettings(OptionList list)
    {
        if (list == OptionLists.Triforge)
            return TriforgeOptions.Of(LastSettings()) ?? list.Default.Copy();
        try
        {
            using var said = System.Text.Json.JsonDocument.Parse(_ctx.Settings.Get("LastSettings." + list.Id, "{}"));
            return OptionSet.FromJson(list, said.RootElement);
        }
        catch (System.Text.Json.JsonException) { return list.Default.Copy(); }
    }

    /// <summary>What the generators need of the game, read before one works beside it: its rooms (enemy shuffle starts from them).</summary>
    internal void BeforeMaking()
    {
        Gen.EnemyShuffle.Game ??= EnemyRooms.GameData();
        if (Alttpr.GameRom.Of == null && EnemyRooms.SiteGame() is var game)
            Alttpr.GameRom.Of = () => game;
    }

    internal void Warn(string what) => _ctx.LogWarning(what);

    /// <summary>The settings of the mod's own generator last used (its Open preset the first time).</summary>
    internal Gen.Settings LastSettings()
    {
        var code = _ctx.Settings.Get("LastSettings", "");
        var s = code.Length != 0 ? Gen.Settings.FromCode(code.Split(',').Select(x => int.TryParse(x, out int v) ? v : 0).ToArray()) : null;
        return s ?? Gen.Settings.Presets[1].Settings.Copy();
    }

    /// <summary>The next new seed starts from these settings.</summary>
    internal void Remember(OptionList list, OptionSet settings)
    {
        _ctx.Settings.Set("LastRandomizer", list.Id);
        if (list == OptionLists.Triforge)
            _ctx.Settings.Set("LastSettings", string.Join(",", TriforgeOptions.Back(settings).Code));
        else
            _ctx.Settings.Set("LastSettings." + list.Id, settings.ToJson().ToJsonString());
    }

    // A file dropped on the window or opened with Triforge: shown in the import screen, which says what it holds.
    private void FileGiven(FileGivenArgs e)
    {
        if (e.Handled || !SeenFile.Kinds.Contains(e.Kind))
            return;
        var seen = SeenFile.Of(e.Name, e.Bytes, JapaneseGame);
        if (seen.All(s => !s.Ours))
            return;
        e.Handled = true;
        if (ImportScreen.Shown is { } open)
        {
            open.Bring(seen);
            return;
        }
        var use = SeedScreen.Shown?.Use ?? (InGame ? SeedListUse.InGame : SeedListUse.Options);
        SeedScreen List()
        {
            if (SeedScreen.Shown is not { } list)
                Game.Ui.Screens.Open(list = new SeedScreen(this, use));
            return list;
        }
        Game.Ui.Screens.Open(new ImportScreen(this, use, seed => List().Imported(seed), seed => List().Made(seed), seen));
    }

    // The player's own Japanese 1.0 game, from the launcher: what Archipelago's files and the .bps patches change.
    internal static byte[] JapaneseGame() => Game.Data.RomFile(Roms.RomPatches.Japanese10) is { } file ? Roms.RomPatches.WithoutHeader(File.ReadAllBytes(file)) : null;

    // A game file starts: a new one opens the seed screen (the game waits under it; the choice is bound to the file
    // when made), the others play their own seed.
    private void FileStarted()
    {
        ReadFile();
        Entrances.FileLoaded();   // (from the file select: the world Link starts in, DoWorldFix)
        if (_playing == null && Trials.Seed(this) is { } asked)
        {
            Choose(asked);
            return;
        }
        if (!_ctx.FileData.IsNewFile)
        {
            Start();   // its seed chosen, but the file never saved since
            return;
        }
        Game.Ui.Screens.Open(new SeedScreen(this, SeedListUse.NewGame));
        _black = true;
    }

    // A new game's choice made: the screen stays black (the file select's last frames under the seed screen not shown
    // again) until the game plays, which fades in from black itself. The question of where to start is asked before:
    // it is on black already.
    private bool _black;

    private void DrawBlack(Triforge.Presentation.Ui.UiPainter p)
    {
        if (!_black)
            return;
        if (Game.World.Module is GameModule.Dungeon or GameModule.Overworld)
            _black = false;
        if (!_black || Game.World.Module == GameModule.SpawnSelect)
            return;
        p.Fill(new Microsoft.Xna.Framework.Rectangle(0, 0, p.Width, p.Height), Microsoft.Xna.Framework.Color.Black);
    }

    private void ReadFile()
    {
        _playing = _ctx.FileData.Get<SeedRecord>("Seed")?.Upgrade();
        _taken = new HashSet<string>(_ctx.FileData.Get("Taken", new List<string>()));
        FindTaken();
        _levels = null;
        _queue.Clear();
        _places.Play(_playing != null);
        _places.AsTheirRoms = _playing?.Rules.AsTheirRoms == true;
        _slots.Read(_playing == null ? null : Found().ToList());
        _own.Read();
        _seen.Load();
        _run.Read();
        _clock.Read();
        Boards?.Read();
        // (a seed that starts after the first night never has it: a file where it came back all the same)
        if (_playing != null && _playing.Rules.Start != StoryStart.Rain && Game.Story.Progress < StoryProgress.ZeldaRescued)
            Game.Story.Progress = StoryProgress.ZeldaRescued;
        ApplyWorld();
    }

    // What the game itself marks (a chest open, a thing gone, a boss beaten, a pendant or a crystal owned) is put back in the list
    // of the places taken when it is missing there.
    private void FindTaken()
    {
        if (_playing == null || _ctx.FileData.IsNewFile)
            return;
        int known = _taken.Count;
        _taken.UnionWith(_playing.Items.Where(at => Locations.IsMarkedTaken(at.Key)
            || !_playing.Rules.PrizesAnywhere && Locations.kPrizes.ContainsValue(at.Key) && DungeonPrizes.Of(at.Value) is { Has: true }).Select(at => at.Key));
        if (_taken.Count == known)
            return;
        _ctx.FileData.Set("Taken", _taken.ToList());
        _ctx.Log($"file {_ctx.FileData.File}: {_taken.Count - known} places emptied that its list had lost");
    }

    // The item functionality (Rom.py's item_functionality): Easy gives the hammer and the medallions more, Hard and
    // Expert make the potions, cape, Byrna, fairies, silver arrows, stuns and prizes weaker.
    private static void ApplyStrength(GameRules rules)
    {
        Game.Items.Functions.Reset();
        if (rules.Powers != null)
            return;   // (its ROM's own: RomRules)
        var strength = rules.Strength;
        if (strength == ItemStrength.Easy)
        {
            Game.Rules.NoSword.MedallionsWork = true;          // anywhere without a sword
            Game.Rules.NoSword.TabletsWithHammer = true;
            Game.Rules.NoSword.HammerHurtsGanon = true;
        }
        if (strength is not (ItemStrength.Hard or ItemStrength.Expert))
            return;
        bool expert = strength == ItemStrength.Expert;
        Game.Items.Functions.PotionHealth = expert ? 0x20 : 0x38;   // 4 / 7 hearts
        Game.Items.Functions.PotionMagic = expert ? 0x20 : 0x40;    // a quarter / half of the bar
        Game.Items.Functions.CapeDepletion = new byte[] { 2, 4, 4 };  // twice the game's drain
        Game.Items.Functions.ByrnaProtects = false;
        Game.Items.Functions.CatchFairies = false;
        Game.Items.Functions.PowderedBubble = SpriteId.Heart;                 // a heart, not a fairy
        Game.Items.Functions.SilverArrowsOnlyOnGanon = true;
        Game.Items.Functions.BoomerangStuns = false;
        Game.Items.Functions.HookshotStuns = !expert;
        Game.Items.Functions.Prizes = p => p switch { 0xe0 => 0xdf, 0xe3 => 0xd8, _ => p };   // full magic -> small, fairy -> heart
    }

    // a sprite type the seed gives no number keeps the game's; one the game never hurts (0xFF) stays so
    private static void ApplyEnemyStats(SeedRecord seed)
    {
        Game.Rules.Enemies.Reset();
        // (a ROM changes the types' table only: the numbers the game gives as they appear stay)
        bool rom = Game.Rules.Enemies.SetUpNumbersStay = seed?.Rules.AsTheirRoms == true;
        var hp = seed?.EnemyHealth is { } h && h.Count == Game.Sprites.Count ? h : null;
        var dg = seed?.EnemyDamageGroup is { } d && d.Count == Game.Sprites.Count ? d : null;
        foreach (var type in Game.Sprites)
        {
            type.Reset();
            int t = (int)type.Id;
            if (seed?.EnemyWorld?.Mimics == true && type.Id == SpriteId.DialogueTester)
                continue;   // (a mimic: the green eyegore's numbers)
            if (hp != null && hp[t] >= 0 && type.OriginalHealth != 0xff) type.Health = hp[t];
            if (dg != null && dg[t] >= 0) type.ContactDamage = dg[t] & 0x0f;
            if (rom && dg != null && dg[t] >= 0) type.ContactTraits = (ContactTraits)(dg[t] & 0xf0);
        }
        if (seed?.EnemyGroupDamage is { Count: 30 } gd)
            for (int i = 0; i < 30; i++)
                if (gd[i] >= 0)
                    Game.Rules.Enemies[i / 3, (MailColor)(i % 3)] = gd[i];
    }

    // Pot shuffle: in each room, the secrets at its pots' places replaced by the seed's (the others, under blocks...,
    // kept); the rooms of the seed before put back as they were.
    private readonly Dictionary<int, RoomDefinition> _potRooms = new();

    private void ApplyPots(SeedRecord seed)
    {
        foreach (var (room, before) in _potRooms)
            Game.World.Rooms[(RoomId)room].Set(before);
        _potRooms.Clear();
        foreach (var (room, pots) in seed?.Pots ?? new())
        {
            var before = Game.World.Rooms[(RoomId)room].Definition;
            var def = Game.World.Rooms[(RoomId)room].Definition;
            var places = Gen.PotData.Rooms.FirstOrDefault(r => r.Room == room).Pots?.Select(q => q.X | q.Y << 8).ToHashSet() ?? new();
            def.Secrets.RemoveAll(x => places.Contains(x.Position));
            def.Secrets.InsertRange(0, pots.Select(q => RoomSecret.FromStored((ushort)(q[0] | q[1] << 8), (byte)q[2])));
            Game.World.Rooms[(RoomId)room].Set(def);
            _potRooms[room] = before;
        }
    }

    // What the seed changes in the world besides the items: the dungeons' prizes and the medallions opening Misery
    // Mire and Turtle Rock (the game's own for a file without a seed).
    private void ApplyWorld()
    {
        Do("goal", _goals.Apply);
        Do("items", () =>
        {
            // swordless: the medallions, tablets, curtains, barrier and Ganon without a sword
            Game.Rules.NoSword.Set(_playing?.Rules.Swordless == true);
            // how many of the progressive items count
            Items.Rules = _playing?.Rules ?? new();
            Items.ShieldsHad = _playing?.Rules.AsTheirRoms == true ? () => _own.Shields : null;
            ApplyStrength(_playing?.Rules ?? new());
            _own.Apply();
        });
        // the enemies' health and damage (Enemizer): the seed's over the game's
        Do("enemies' numbers", () => ApplyEnemyStats(_playing));
        // the rooms: the layers of the seed before taken off from the top (each puts back the rooms as it found them),
        // then the seed's put on: pots, enemies, bosses
        Do("rooms before", () => SeedRooms.Apply(null));
        Do("bosses before", () => BossRooms.Apply(null));
        Do("enemies before", () => EnemyRooms.Apply(null));
        Do("pots before", () => ApplyPots(null));
        Do("pots", () => ApplyPots(_playing));
        Do("enemies", () => EnemyRooms.Apply(_playing));
        Do("bosses", () => BossRooms.Apply(_playing?.Bosses, _playing?.EnemyWorld));
        Do("rooms", () => SeedRooms.Apply(_playing, IsKeyOf(HerasCage, 10)));
        Do("prizes", ApplyPrizes);
        // the entrance shuffle's doors, holes and exits, under Retro's take-any doors: Retro's undone first
        Do("caves before", () => _retro.Apply(null));
        Do("words before", _words.Undo);
        Do("world before", () => Inverted.Apply(null));   // (on top of the entrance shuffle's tables: undone first)
        Do("entrances", () => Entrances.Apply(_playing?.Entrances, _playing?.Rules.Start == StoryStart.Inverted, _playing?.Rules));
        Do("world", () => Inverted.Apply(_playing));
        Do("caves", () => _retro.Apply(_playing));   // after: it adds its own prizes to the functionality's
        Do("ROM's rules", _romRules.Apply);
        Do("bees", () => _bees.Apply(_playing?.Prizes));
        Do("map", _map.Apply);
        Do("words", _words.Apply);   // (over Inverted's few)
        Do("hints", ApplyHints);
        Do("medallions", ApplyMedallions);
        Do("comfort", Comfort.Apply);
        Do("dungeons' prizes", () => DungeonPrizes.Apply(_playing, _taken.Contains, _own.Look));
    }

    // One of the things a seed changes. One that fails is said in the log and stops none of the others: a seed whose bosses
    // could not be put back would lose its entrances, its medallions and all the rest with them.
    private void Do(string what, Action change)
    {
        try
        {
            change();
        }
        catch (Exception ex)
        {
            _ctx.LogError($"file {_ctx.FileData.File}: the seed's {what} not in place", ex);
        }
    }

    // shuffle prizes: the seed's tables (the functionality's and Retro's replacements still on top)
    private void ApplyPrizes()
    {
        if (_playing?.Prizes is not { Packs.Count: 56, TreePulls.Count: 3 } prizes)
            return;
        var items = Game.Items.Functions;
        items.PrizePacks = prizes.Packs.Select(RoamingBees.Told).ToArray();
        items.TreePullPrizes = prizes.TreePulls.Select(b => (byte)b).ToArray();
        items.CrabPrize = prizes.Crab < 0 ? null : (SpriteId)prizes.Crab;
        items.CrabLastPrize = prizes.CrabLast < 0 ? null : (SpriteId)prizes.CrabLast;
        items.StunPrize = prizes.Stun < 0 ? null : (SpriteId)RoamingBees.Told(prizes.Stun);
        items.FishPrize = prizes.Fish < 0 ? null : (SpriteId)prizes.Fish;
    }

    // the hints: the seed's texts in the game's place, the game's own back for the others
    private void ApplyHints()
    {
        foreach (int message in _hinted)
            Game.Texts[(MessageId)message].Reset();
        _hinted.Clear();
        foreach (var (message, text) in _playing?.Hints ?? new())
            try
            {
                if (Game.Texts.Find((MessageId)message) is not { } said)
                    continue;   // (not in this version of the game)
                said.Text = text;
                _hinted.Add(message);
            }
            catch (FormatException ex) { _ctx.LogWarning($"hint {message}: {ex.Message}"); }
    }

    private readonly MedallionSigns _signs = new();

    // what opens Misery Mire and Turtle Rock; the seeds of the ROMs show it on their signs too
    private void ApplyMedallions()
    {
        Game.Rules.World.ResetMedallions();
        Medallion? Of(string place) => _playing?.Items.TryGetValue(place, out var name) == true && Enum.TryParse<Medallion>(name, out var medallion) ? medallion : null;
        var (mire, turtle) = (Of("Misery Mire Medallion"), Of("Turtle Rock Medallion"));
        if (mire is { } m)
            Game.Rules.World.MiseryMireMedallion = m;
        if (turtle is { } t)
            Game.Rules.World.TurtleRockMedallion = t;
        bool shown = _playing?.Rules.AsTheirRoms == true;
        _signs.Apply(shown ? mire : null, shown ? turtle : null);
    }

    // Open mode, as the randomizers' ROMs start it: the story after Zelda's rescue (no rain, the castle open), Zelda at the
    // sanctuary, the uncle gone from the house but still waiting in the secret passage with his item, the castle's door open.
    private static void StartOpen()
    {
        Game.Story.Progress = StoryProgress.ZeldaRescued;
        Game.Story.Flags |= StoryFlags.UncleLeftHouse | StoryFlags.ZeldaAtSanctuary;
        Game.Story.MapMarker = MapMarker.Kakariko;
        Game.Story.StartingPoint = 1;
        Game.World.Areas[AreaId.HyruleCastle].Flags |= 0x20;
    }

    private readonly DungeonItems _dungeonItems = new();
    private readonly List<int> _hinted = new();
    private Retro _retro;
    private RomRules _romRules;
    private RoamingBees _bees;
    private OwnItems _own;
    private Goals _goals;
    private RunRecord _run;
    private RunClock _clock;
    private RomHud _hud;
    private PrizeMap _map;
    private Discoveries _seen;

    /// <summary>The map of what is left of the seed played.</summary>
    internal Tracker Tracker { get; private set; }

    /// <summary>The player's trackers, round the game, in a window or on a page.</summary>
    internal Boards.BoardPlayer Boards { get; private set; }

    internal bool Tracks => _playing != null && InGame && Comfort.Settings.On("tracker");

    private CornerHud _corner;

    private void OpenTracker()
    {
        if ((Tracker.Control.IsPressed | _corner.Tapped()) && Tracks && Game.World.IsPlaying && !Game.Ui.Screens.IsOpen)
            Game.Ui.Screens.Open(new TrackerScreen(this));
    }
    private RomWords _words;

    private void GotItem(string item)
    {
        if (_playing == null)
            return;
        _own.Got(item);
        _clock.Got(item);
        _run.Got(item);
        _slots.Got(item);
        _goals.Got(item);
    }

    // The receipt of an item (a rupee for one unknown), held up as a picture when the game has none like it.
    private int HoldUp(ItemGivingArgs a, string item)
    {
        int receipt = Items.Receipt(item);
        bool pictured = Items.IsPictured(item);
        a.Item = (ReceiptId)(receipt < 0 || pictured ? 0x34 : receipt);
        if (pictured)
            (a.Picture, a.GivesNothing) = (_own.Look(item), true);
        return receipt;
    }

    // The page of the multiworlds on Triforge's server (Options, MODS, Randomizer): each player chooses their own world's
    // settings, the host has the worlds made for the players there.
    private ModMenu BuildMultiworld()
    {
        var menu = new ModMenu("Multiworld", "A world each, your items in the others' worlds");
        menu.Text("Played with the others on Triforge's own server, by Archipelago's rules. To join a game of Archipelago: Online game.");
        menu.Screen("My world's settings", () => Game.Ui.Screens.Open(new SettingsScreen(this, Multiworld.Settings, chosen => Multiworld.Settings = chosen)),
            "What you want of your own world: everyone chooses theirs, before the worlds are made. The spoiler and the race are as the first player wants them.");
        if (!Game.Net.Session.IsConnected)
            return menu.Text("Play together first (Multiplayer on the title screen): the host then has the worlds made for the players there.");
        if (Game.Net.Session.IsHost || Game.Players.Me?.IsOperator == true)
        {
            menu.Button("Make a multiworld", Multiworld.Ask,
                $"For everyone here, 2 to {MultiworldServer.MostPlayers} players: each device makes the same worlds from the settings each has chosen, and keeps its own among the seeds.",
                enabled: () => Game.Players.Count is >= 2 and <= MultiworldServer.MostPlayers && !Multiworld.IsMaking);
            menu.Button("Give my seed to the players", () => Multiworld.GiveMySeed(PlayingSeed),
                "The same world for everybody: the seed your game file plays, made again on each device. With SHARE ITEMS in the lobby, what one finds, all get. " +
                "A seed of alttpr.com or of an Archipelago site is a file, never sent: each player needs the same one.", enabled: () => MultiworldPlay.CanBeGiven(PlayingSeed));
        }
        // (read again each time: who comes, the worlds ready)
        menu.Text(() => "Here: " + string.Join(", ", Game.Players.All.Select(p => p.IsMe ? p.Name + " (you)" : p.Name)));
        menu.Header("The multiworld");
        menu.Text(() => Multiworld.Current is not { } seed ? "None yet: the host makes it."
            : Multiworld.IsMaking ? "The worlds are being made on this device."
            : Seeds.FirstOrDefault(s => s.Multiworld?.Hash == seed.Hash) is not { } made ? "You are not one of its players: it was made before you came."
            : PlayingMultiworld?.Hash == seed.Hash ? "This game file plays your world." : $"Your world: \"{made.Name}\". Start a new game file with it.");
        for (int i = 0; i < MultiworldServer.MostPlayers; i++)
        {
            int world = i;
            menu.Text(() => Multiworld.Current is { } seed && world < seed.Players.Count ? seed.Players[world]
                + (PlayingMultiworld?.Hash == seed.Hash && Multiworld.HasFinished(world) ? ": has finished" : Multiworld.IsPlayed(seed, world) ? ": playing now" : ": not playing now") : "");
        }
        for (int i = 1; i <= 12; i++)
        {
            int ago = i;
            menu.Text(() => Multiworld.Said.Count >= ago ? Multiworld.Said[^ago].Text : "");
        }
        return menu;
    }

    private void Give(ItemGivingArgs a)
    {
        _places.Unmask();   // (what Link really has, before the item is worked out and given)
        if (_playing == null)
            return;
        if (_receiving)
        {
            var waiting = _queue.Peek();
            if (waiting.Owner != null)
            {
                HoldUpForAnother(a, waiting.Item);
                return;
            }
            _received = _own.Now(waiting.Item);
            _dungeonItems.Giving(_received);
            HoldUp(a, _received);
            return;
        }
        if (_romRules.PondBottle(a.Source) is { } bottle)
        {
            a.Item = (ReceiptId)Items.Bottle(bottle);
            return;
        }
        string location = Locations.Of(a, l => _taken.Contains(l) ? 1 : 0);
        if (location == "Chest Game" && _playing.Rules.AsTheirRoms && a.Original != ReceiptId.PieceOfHeart)
        {
            // (its great prize only is the seed's; the others: no arrows where they are rupees)
            if (_playing.Rules.RupeeBow && a.Original is ReceiptId.Arrow or ReceiptId.TenArrows)
                a.Item = a.Original == ReceiptId.Arrow ? ReceiptId.FiveRupees : ReceiptId.FiftyRupees;
            return;
        }
        if (a.Source.SpriteType == SpriteId.HeartPiece)
            a.Item = ReceiptId.PieceOfHeart;   // (a piece, if it is none of the seed's: see Places)
        if (location == null)
        {
            if (a.Source.Kind != ItemSourceKind.Other && _unknownLogged.Add($"{a.Source}/{a.Original}"))
                _ctx.Log($"item 0x{(int)a.Original:x2} from {a.Source}: not a randomizer location");
            return;
        }
        // (what falls from the sky ends a dungeon, but for the medallions: whoever the tablet's item is for)
        if (location is "Ether Tablet" or "Bombos Tablet")
            Game.Memory.item_receipt_method = 0;
        if (_taken.Contains(location))
        {
            // nothing of the game's own in a place already taken: a rupee (the chest game's other prizes stay)
            if (!Roms.RomLocations.IsOwnPrize(location, _playing.Rules) && !(a.Source.Kind == ItemSourceKind.GameChest && a.Original != ReceiptId.PieceOfHeart))
                a.Item = (ReceiptId)0x34;
            return;
        }
        if (!_playing.Items.TryGetValue(location, out var item))
        {
            if (!Locations.HiddenKeys.Values.Contains(location))   // (the game's own keys in most seeds)
                _ctx.LogWarning($"{location}: not in the seed");
            return;
        }
        // a multiworld: the item there is another player's - told to the server, which gives it to them
        if (OwnerOf(location) is int owner)
        {
            if (_playing.Rules.AsTheirRoms)
                HoldUpForAnother(a, item);
            else
                a.Item = (ReceiptId)0x34;
            TellOwner(owner, item, location);
            return;
        }
        // A dungeon's pendant or crystal already falls as the seed has it (DungeonPrizes.Apply).
        if (!Roms.RomLocations.IsOwnPrize(location, _playing.Rules))
        {
            item = _own.Now(item);
            if (HoldUp(a, item) < 0)
                _ctx.LogWarning($"{location}: unknown item '{item}', a rupee instead");
        }
        _levels = Levels();
        _dungeonItems.Giving(item);
        if (!_words.Found(item))
            DungeonItems.Tell(item);
        GotItem(item);
        Take(location);
        Boards.Found(item, location);
        if (location == "Link's Uncle")
            _romRules.UncleGave();
    }

    // Heart pieces and bosses' heart containers shown as the seed's item there, as the randomizers show them.
    private ModImage Shown(ItemSource s, ReceiptId original)
    {
        if (_playing == null)
            return null;
        string location = Locations.Of(s, original, l => _taken.Contains(l) ? 1 : 0);
        if (location == null || _taken.Contains(location) || !_playing.Items.TryGetValue(location, out var item))
            return null;
        if (s.Sprite is { } lying && Game.World.IsPlaying && Game.World.IsOnScreen(lying.X, lying.Y, 16, 16))
            _seen.Item(location, _own.LooksLike(item));
        return !Items.IsPictured(item) && Items.Receipt(item) == (int)original ? null : _own.Look(item);   // (null: the game's own there)
    }

    private const string HerasCage = "Tower of Hera - Basement Cage";

    /// <summary>The item there is this player's, a small key of that dungeon (or of any, when they all open every door).</summary>
    private bool IsKeyOf(string location, int dungeon) => _playing != null && _playing.Items.TryGetValue(location, out var item)
        && OwnerOf(location) == null && DungeonItems.IsKeyOf(item, dungeon, _playing.Rules.UniversalKeys);

    // The key lying in Hera's basement cage, the ones dashed out of a torch (Desert Palace, Ganon's Tower) and, when the
    // seed shuffles them, those of the pots and the enemies are locations too: shown as an item received, then given by
    // Give.
    private void PickingUp(PickingUpArgs p)
    {
        if (p.Pot is { } pot)
        {
            TakeFromPot(p, SeedPots.NameOf(pot));
            return;
        }
        if (_playing == null || p.Type is not (SpriteId.SmallKey or SpriteId.DashItem) || p.Room == null)   // (a big key is always an item received)
            return;
        string location = p.Room.Id switch
        {
            RoomId.DesertPalaceB1BigChest => "Desert Palace - Torch",
            RoomId.TowerOfHera1FBigKey => HerasCage,
            RoomId.GanonsTower1FBigChest => "Ganon's Tower - Bob's Torch",
            var id => Locations.HiddenKeys.GetValueOrDefault((int)id),
        };
        if (location == null || _taken.Contains(location) || !_playing.Items.TryGetValue(location, out var item))
            return;
        // a key of the dungeon it lies in: picked up as the game does, Link does not stop
        if ((Locations.HiddenKeys.ContainsKey((int)p.Room.Id) || location == HerasCage && _playing.Rules.AsTheirRoms) && IsKeyOf(location, Game.World.CurrentDungeon is { } here ? (int)here.Id : -1))
        {
            GotItem(item);
            Take(location);
            Boards.Found(item, location);
            return;
        }
        p.GiveItem = ReceiptId.SmallKey;
    }

    // What a pot held, taken: a key of the dungeon Link is in and a few bombs or arrows without stopping, the rest over his head.
    private void TakeFromPot(PickingUpArgs p, string location)
    {
        if (_playing == null || location == null || _taken.Contains(location) || !_playing.Items.TryGetValue(location, out var item))
            return;
        bool key = Game.World.CurrentDungeon is { } here && IsKeyOf(location, (int)here.Id);
        if (key)
            Game.Memory.link_num_keys++;
        if (!key && (OwnerOf(location) != null || !SeedPots.Fills(item)))
        {
            p.GiveItem = ReceiptId.SmallKey;   // (what it is in truth: Give)
            return;
        }
        GotItem(item);
        Take(location);
        Boards.Found(item, location);
    }

    // The online game: the one this game file is in, or how to join its own, or any.
    private ModHdScreen OnlinePage()
    {
        if (InGame && _playing?.Online is { } online)
            return Online.Room != null && Online.Account.Joined ? new RoomScreen(this)
                : new OnlineScreen(this, _playing.Hash, online, _playing.Multiworld, false, () => Game.Ui.Screens.Open(new RoomScreen(this)));
        return new WorldsScreen(this, false, _ => { });
    }

    internal void OpenOnlinePage() => Game.Ui.Screens.Open(OnlinePage());

    private ModMenu BuildInfo()
    {
        var menu = new ModMenu("Randomizer");
        menu.Text("A new game file asks for its seed when it starts (or the original game); it keeps it for good.");
        menu.Header("This game file");
        menu.Text(() => _ctx.FileData.File == 0 ? "No game file is played yet."
                      : _playing == null ? "The original game (started without a seed)."
                      : $"Seed {_playing.Name} ({_playing.Hash}): {Places().Taken} of {Places().All} places opened.");
        menu.Header("Seeds");
        menu.Text(() => $"{Seeds.Count} in {(OperatingSystem.IsAndroid() ? "the mod's Seeds folder" : Folder.Path)}" + (Folder.Broken.Count > 0 ? $" ({Folder.Broken.Count} unreadable)" : ""));
        foreach (var (file, why) in Folder.Broken.Take(5))
            menu.Text($"{file}: {why}.");
        return menu;
    }
}
