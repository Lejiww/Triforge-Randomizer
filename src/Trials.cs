using Triforge.Api;

namespace Randomizer;

/// <summary>
/// The mod tried without going through its screens: the launch settings it reads (<see cref="Game.Launch"/>).
/// <list type="bullet">
/// <item><c>--RANDO_TESTSEED=NAME</c>: a game file without a seed plays this one of the Seeds folder, by its name or its file's
/// ("mw": this player's world of the server's multiworld).</item>
/// <item><c>--RANDO_GENSCREEN=N</c>: a screen opens once Link walks: 1 a new seed, 2 the list of seeds, 3 the same during a game,
/// 4 the comfort's settings, 5 the characters, 6 the tracker, 7 a seed finished.</item>
/// <item><c>--RANDO_MWASK=1</c>, <c>--RANDO_COOPGIVE=1</c>: the host makes a multiworld as soon as another player is there, or gives
/// the seed it plays; <c>--RANDO_MWFIND=N</c>: N frames after its file started, a player opens the first place of its world that
/// holds another's item.</item>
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
        if (which is not ("1" or "2" or "3" or "4" or "5" or "6" or "7"))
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
                _ => list,
            });
            if (which == "1")
                list.New();
        });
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
