using Triforge.Api;

namespace Randomizer;

/// <summary>
/// The mod tried without going through its screens: the launch settings it reads (<see cref="Game.Launch"/>).
/// <list type="bullet">
/// <item><c>--RANDO_TESTSEED=NAME</c>: a game file without a seed plays this one of the Seeds folder, by its name or its file's
/// ("mw": this player's world of the server's multiworld).</item>
/// <item><c>--RANDO_GENSCREEN=N</c>: a screen opens once Link walks: 1 a new seed, 2 the list of seeds, 3 the same during a game,
/// 4 the comfort's settings, 5 the characters, 6 the tracker, 7 a seed finished, 8 the player's trackers.</item>
/// <item><c>--RANDO_MWASK=1</c>, <c>--RANDO_COOPGIVE=1</c>: the host makes a multiworld as soon as another player is there, or gives
/// the seed it plays; <c>--RANDO_MWFIND=N</c>: N frames after its file started, a player opens the first place of its world that
/// holds another's item.</item>
/// <item><c>--RANDO_BOARDART=FOLDER</c>: the pictures the tracker's designs are drawn with, written there.</item>
/// <item><c>--RANDO_TRACKERS=around,column,triforge,cells=Glass;window,board,neon;pages</c>: trackers shown, by their place, their scene, their design
/// and what is changed in them; <c>--RANDO_FINDS=N</c>: every N frames, a place of the seed is opened.</item>
/// <item><c>--RANDO_POTRUN=PART/PARTS</c>: every room (of that part of them) whose pots are places of the seed is entered, each pot broken, what comes
/// out taken; what is not as the seed has it is logged.</item>
/// </list>
/// </summary>
internal static class Trials
{
    /// <summary>The seed asked for; null: none is, or it is not there.</summary>
    public static Seed Seed(RandomizerMod mod) => Game.Launch.Get("RANDO_TESTSEED") is not { Length: > 0 } name ? null
        : name == "mw" ? mod.Seeds.FirstOrDefault(s => s.Multiworld != null && s.Multiworld.Hash == mod.Multiworld.Current?.Hash)
        : mod.Seeds.FirstOrDefault(s => s.Name == name || Path.GetFileNameWithoutExtension(s.Path) == name);

    /// <summary>Opens the screen asked for, two seconds and a half after Link can walk.</summary>
    public static void OpenScreen(RandomizerMod mod)
    {
        string which = Game.Launch.Get("RANDO_GENSCREEN");
        if (which is not ("1" or "2" or "3" or "4" or "5" or "6" or "7" or "8"))
            return;
        int walking = 0;
        Game.Events.Frame.Ended.Subscribe(_ =>
        {
            if (walking >= 150 || !Game.World.IsPlaying || ++walking < 150)
                return;
            var list = which is "1" or "2" or "3" ? new SeedScreen(mod, which == "3" ? SeedListUse.InGame : SeedListUse.Options) : null;
            Game.Ui.Screens.Open(which switch
            {
                "4" => new ComfortScreen(mod),
                "5" => new CharactersScreen(mod),
                "6" => new TrackerScreen(mod),
                "7" => new FinishedScreen(mod),
                "8" => new BoardsScreen(mod),
                _ => list,
            });
            if (which == "1")
                list.New();
        });
    }

    /// <summary>Writes the pictures the tracker's designs are drawn with, for the gallery made out of the game.</summary>
    public static void WriteArt()
    {
        if (Game.Launch.Get("RANDO_BOARDART") is not { Length: > 0 } folder)
            return;
        bool done = false;
        Game.Events.Frame.Ended.Subscribe(_ =>
        {
            if (done || !Game.World.IsPlaying)
                return;
            done = true;
            Directory.CreateDirectory(folder);
            foreach (string item in Board.BoardArt.Items)
                Write(item, ItemPictures.OnScreens(item));
            foreach (var (boss, head) in BossPictures.Heads)
                Write(boss, head);
            Write("Skull", BossPictures.Skull);

            void Write(string name, ModImage picture)
            {
                if (picture == null)
                    return;
                using var file = File.Create(Path.Combine(folder, name + ".png"));
                picture.SavePng(file);
            }
        });
    }

    /// <summary>The trackers asked for, and what is found while they show.</summary>
    public static void Trackers(RandomizerMod mod)
    {
        int place = 1000;
        foreach (string said in (Game.Launch.Get("RANDO_TRACKERS") ?? "").Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            string[] words = said.Split(',');
            var shelf = mod.Boards.Shelf;
            if (words[0] == "pages")
            {
                mod.Boards.Pages.Open();
                mod.Log($"the trackers' pages: {string.Join(' ', shelf.All.Select(mod.Boards.Pages.AddressOf))}");
                continue;
            }
            var made = shelf.Add(new() { Values = words.Skip(3).Select(w => w.Split('=', 2)).Prepend(["design", words[2]]).Prepend(["scene", words[1]]).ToDictionary(w => w[0], w => w[1].Replace('_', ' ')) }, $"Trial {++place}");
            if (words[0] == "around") shelf.Shown.Around = made.Number;
            else if (words[0] == "window") shelf.Shown.Window = made.Number;
        }
        if (Game.Launch.Get("RANDO_FINDS", 0) is not (> 0 and var every))
            return;
        int frame = 0;
        Game.Events.Frame.Ended.Subscribe(_ =>
        {
            if (Game.World.IsPlaying && ++frame % every == 0 && mod.NextPlace() is { } location)
                mod.Open(location);
        });
    }

    private static Buttons s_pressed;

    /// <summary>Every pot of the seed opened in its room, where the game has it.</summary>
    public static void PotRun(RandomizerMod mod)
    {
        if (Game.Launch.Get("RANDO_POTRUN")?.Split('/') is not [var said, var among] || !int.TryParse(said, out int part) || !int.TryParse(among, out int parts))
            return;
        IEnumerator<int> run = null;
        Game.Events.Input.Player.Subscribe(i => i.Held |= s_pressed);
        int wait = 90;
        Game.Events.Frame.Ended.Subscribe(_ =>
        {
            if (!Game.World.IsPlaying && run == null || --wait > 0)
                return;
            run ??= Run(mod, part, parts).GetEnumerator();
            wait = run.MoveNext() ? run.Current : int.MaxValue;
        });

        static IEnumerable<int> Run(RandomizerMod mod, int part, int parts)
        {
            var items = mod.Playing.Items;
            var rooms = Alttpr.Doors.Pots.All.Where(p => items.ContainsKey(p.Name)).GroupBy(p => p.Room).OrderBy(g => g.Key).Where((_, i) => i % parts == part).ToList();
            int opened = 0, wrong = 0, held = 0;
            void Wrong(string what) { wrong++; mod.Log($"POTRUN wrong: {what}"); }
            foreach (var room in rooms)
            {
                var first = room.First();
                int fx = first.Place / 2 % 64, fy = (first.Place & 0x1fff) / 128;
                Game.World.Rooms.Enter((RoomId)room.Key, fx / 2, fy / 2);
                int came = 0;
                for (int i = 0; i < 400 && came < 20; i++)
                {
                    came = Game.World.IsPlaying && Game.World.Room == (RoomId)room.Key && Free() ? came + 1 : 0;
                    yield return 1;
                }
                if (came < 20) { Wrong($"room 0x{room.Key:x}: not entered"); continue; }
                var standing = Game.World.Rooms[(RoomId)room.Key].Pots.ToList();
                foreach (var pot in room.Where(p => !standing.Contains(RoomPot.Of(p.Room, p.Place)))) Wrong($"{pot.Name}: no pot there (0x{room.Key:x}, 0x{pot.Place:x})");
                foreach (var at in standing.Where(at => SeedPots.NameOf(at) == null)) mod.Log($"POTRUN a pot of no place: {at}");
                foreach (var pot in room.Where(p => standing.Contains(RoomPot.Of(p.Room, p.Place))))
                {
                    if (pot != first)   // (the picture follows him to each: what is out of it does not move)
                    {
                        Game.World.Rooms.Enter((RoomId)room.Key, pot.Place / 2 % 64 / 2, (pot.Place & 0x1fff) / 128 / 2);
                        yield return 4;
                        for (int i = 0; i < 400 && !Free(); i++)
                            yield return 1;
                    }
                    int x = (pot.Room % 16 * 64 + pot.Place / 2 % 64) * 8, y = (pot.Room / 16 * 64 + (pot.Place & 0x1fff) / 128) * 8, floor = pot.Place >> 13 & 1;
                    bool broken = false;
                    for (int k = 0; k < 16; k++)   // (its enemies leave him, and the pots, the room they need)
                        if (Game.Memory.sprite_type[k] is < 0xd8 or > 0xec)
                            Game.Memory.sprite_state[k] = 0;
                    var at = RoomPot.Of(pot.Room, pot.Place);
                    for (int i = 0; i < 120 && !broken; i++)
                    {
                        if (pot.IsBlock)   // (a big block: he lifts it himself, from one of its sides, and throws it)
                        {
                            Game.Memory.link_item_gloves = 2;
                            var (sx, sy, way) = (i / 30) switch { 0 => (8, 24, Buttons.Up), 1 => (8, -16, Buttons.Down), 2 => (-16, 4, Buttons.Right), _ => (32, 4, Buttons.Left) };
                            (Game.Link.X, Game.Link.Y) = (x + sx, y + sy);
                            Game.Memory.link_is_on_lower_level = (byte)floor;
                            s_pressed = i % 20 is >= 12 and < 16 ? way | Buttons.A : way;
                            broken = !Game.World.Rooms[(RoomId)room.Key].Pots.Contains(at);
                        }
                        else
                            broken = Game.World.Break(x + 8, y + 8, floor) != null;
                        yield return 1;
                    }
                    s_pressed = Buttons.None;
                    for (int i = 0; pot.IsBlock && i < 60; i++)
                    {
                        s_pressed = i is > 40 and < 44 ? Buttons.A : Buttons.None;
                        yield return 1;
                    }
                    s_pressed = Buttons.None;
                    if (!broken) { Wrong($"{pot.Name}: not opened"); continue; }
                    opened++;
                    string there = string.Join(", ", Enumerable.Range(0, 16).Where(k => Game.Memory.sprite_state[k] != 0).Select(k => $"{k}:{Game.Memory.sprite_type[k]:x}/{Game.Memory.sprite_state[k]}"));
                    bool stays = false;
                    for (int i = 0; i < 400 && !mod.HasOpened(pot.Name); i++)
                    {
                        stays = true;
                        Game.Link.Health = Game.Link.MaxHealth;
                        (Game.Link.X, Game.Link.Y) = (x, y - 4);
                        Game.Memory.link_is_on_lower_level = (byte)floor;
                        yield return 1;
                    }
                    if (stays) held++;
                    if (!mod.HasOpened(pot.Name)) Wrong($"{pot.Name}: {items[pot.Name]} not taken (just after: {there}; 0x{pot.Room:x} 0x{pot.Place:x}, Link {Game.Link.X:x} {Game.Link.Y:x} floor {Game.Memory.link_is_on_lower_level}; there: {string.Join(", ", Game.Actors.Sprites.Where(s => s.GameType == SpriteId.GreenRupee).Select(s => $"{s.X:x} {s.Y:x} z{s.Z} floor {s.Floor} {s.Subtype2}"))})");
                    for (int i = 0; i < 400 && !Free(); i++)
                        yield return 1;
                }
            }
            mod.Log($"POTRUN {part}/{parts}: {rooms.Count} rooms, {opened} pots opened, {held} things taken by Link, {wrong} wrong");
        }

        static bool Free() => Game.World.IsPlaying && Game.Memory.submodule_index == 0 && Game.Memory.link_player_handler_state == 0 && Game.Memory.flag_is_link_immobilized == 0;
    }

    /// <summary>What two players would do together.</summary>
    public static void Multiworld(RandomizerMod mod, MultiworldPlay play)
    {
        bool asks = Game.Launch.Has("RANDO_MWASK"), gives = Game.Launch.Has("RANDO_COOPGIVE");
        int frame = -1, findsAt = Game.Launch.Get("RANDO_MWFIND", -1);
        if (!asks && !gives && findsAt < 0)
            return;
        Game.Events.Game.FileStarted.Subscribe(_ => frame = 0);
        Game.Events.Frame.Ended.Subscribe(_ =>
        {
            if (asks && Game.Net.Session.IsHost && Game.Players.Count >= 2)
            {
                asks = false;
                play.Ask();
            }
            if (frame < 0)
                return;
            if (gives && frame == 60)
                play.GiveMySeed(mod.PlayingSeed);
            if (++frame == findsAt && mod.FoundIn(everything: true).FirstOrDefault() is { } other)
                mod.Open(other.Location);
        });
    }
}
