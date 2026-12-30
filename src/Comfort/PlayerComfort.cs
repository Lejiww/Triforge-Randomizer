using Randomizer.Looks;
using Randomizer.Online;
using Randomizer.Options;
using Triforge.Api;

namespace Randomizer;

/// <summary>
/// The player's own settings of how a seed looks, sounds and handles (<see cref="ComfortOptions"/>): kept once for all the
/// seeds, put on when a game file plays one, taken off with it. No seed knows of them, and a race keeps what its ROM would.
/// </summary>
internal sealed class PlayerComfort
{
    private readonly ModContext _ctx;
    private readonly Func<SeedRecord> _seed;
    private readonly Slots _slots;

    public Characters Characters { get; }

    /// <summary>Told when the player changes which messages of the others are shown.</summary>
    public Action<MessagesShown> MessagesChanged { get; set; }

    // settings kept under a name of their own
    private static readonly Dictionary<string, (string Key, bool Default)> s_switches = new()
    {
        ["no_dialogues"] = ("NoDialogues", true), ["ask_alttpr"] = ("AskAlttpr", false), ["play_online"] = ("PlayOnline", false),
    };

    public PlayerComfort(ModContext ctx, Func<SeedRecord> seed, Slots slots)
    {
        (_ctx, _seed, _slots, Characters) = (ctx, seed, slots, new Characters(ctx));
        Read();
        Game.Events.Player.Damaged.Subscribe(_ => Happened("on_hit"));
        Game.Events.Player.ItemReceived.Subscribe(_ => Happened("on_item"));
        Game.Events.Player.Bonked.Subscribe(_ => Happened("on_bonk"));
        // the file select shows each file as it is played: a seed's hearts and character, the others as they were
        Game.Events.Game.ModuleChanged.Subscribe(e =>
        {
            if (e.Current != GameModule.FileSelect)
                return;
            for (int f = 1; f <= 3; f++)
                _files[f] = Game.File.HasSave(f) && ctx.FileData.GetOf<SeedRecord>(f, "Seed") is { } s ? s.Hash : null;
        });
        Game.Ui.Hud.FileHeartColor = file => _files[file] is { } hash ? Hearts(hash) : HeartColor.Red;
        var others = Game.Graphics.Link.FileLook;
        Game.Graphics.Link.FileLook = file => (_files[file] is { } hash ? Chosen(hash) : null) ?? others?.Invoke(file) ?? _before;
    }

    private readonly string[] _files = new string[4];

    // ---- the settings ------------------------------------------------------------------------------------------------
    /// <summary>The settings as they are kept.</summary>
    public OptionSet Settings { get; private set; }

    /// <summary>Reads them again (some are also set elsewhere: the messages, what may go on the Internet).</summary>
    public void Read()
    {
        try
        {
            using var said = System.Text.Json.JsonDocument.Parse(_ctx.Settings.Get("Comfort", "{}"));
            Settings = OptionSet.FromJson(ComfortOptions.List, said.RootElement);
        }
        catch (System.Text.Json.JsonException) { Settings = ComfortOptions.List.Default.Copy(); }
        foreach (var (key, kept) in s_switches)
            Settings[key] = _ctx.Settings.Get(kept.Key, kept.Default) ? "true" : "false";
        Settings["messages"] = _ctx.Settings.Get("OnlineMessages", MessagesShown.Mine).ToString();
    }

    public void Set(string key, string value)
    {
        Settings[key] = value;
        if (s_switches.TryGetValue(key, out var kept))
            _ctx.Settings.Set(kept.Key, value == "true");
        else if (key == "messages")
        {
            var shown = Enum.Parse<MessagesShown>(Settings[key]);
            _ctx.Settings.Set("OnlineMessages", shown);
            MessagesChanged?.Invoke(shown);
        }
        else
            _ctx.Settings.Set("Comfort", Settings.ToJson().ToJsonString());
        Apply();
    }

    /// <summary>What the race being played keeps for itself: why the setting does not count, null when it does.</summary>
    public string Forbidden(string key) => _seed()?.Rules is not { } rules ? null : key switch
    {
        "menuspeed" when rules.MenuSpeedKept => "This race keeps the game's own speed.",
        "fastfanfare" when rules.FanfaresKept => "This race plays them whole.",
        "quickswap" when rules.QuickSwapForbidden => "This race does without it.",
        "dungeon_counters" when rules.FanfaresKept => "This race says what is counted.",   // (only races keep their fanfares)
        _ => null,
    };

    private bool On(string key) => Settings.On(key) && Forbidden(key) == null;

    /// <summary>What counts for the seed played, "random" drawn by it.</summary>
    public string Of(string key) => Forbidden(key) != null ? Settings.Option(key).Default : Drawn(key, _seed()?.Hash ?? "");

    private string Drawn(string key, string hash)
    {
        if (Settings[key] != Option.Random)
            return Settings[key];
        var choices = Settings.Option(key).Choices;
        return choices[(int)new Prando(hash + " " + key).Next(0, choices.Length - 1)].Key;
    }

    private HeartColor Hearts(string hash) => Drawn("heartcolor", hash) switch { "blue" => HeartColor.Blue, "green" => HeartColor.Green, "yellow" => HeartColor.Yellow, _ => HeartColor.Red };

    // ---- on the seed played ------------------------------------------------------------------------------------------
    /// <summary>A game file is read, a setting changed: everything as it is asked, or the game's own without a seed.</summary>
    public void Apply()
    {
        var seed = _seed();
        bool on = seed != null;
        var menu = Game.Items.Inventory;
        menu.PrizesTogether = on;
        menu.HeartBeep = !on ? null : Of("heartbeep") switch { "off" => 0, "quarter" => 0x80, "half" => 0x40, "double" => 0x10, _ => null };
        menu.MenuSpeed = !on ? 0 : Of("menuspeed") switch { "half" => 4, "double" => 16, "triple" => 24, "quadruple" => 32, "instant" => 232, _ => 0 };
        // (On, it is the ROMs' own way: Slots.QuickSwap)
        menu.SwapWithShoulders = !on || Of("quickswap") == "default" && !seed.Rules.QuickSwapForbidden ? null : false;
        Game.Ui.Hud.HeartColor = on ? Hearts(seed.Hash) : HeartColor.Red;
        Game.Rules.World.NoFlashes = on && On("reduceflashing");
        Game.Sound.ShortFanfares = on && On("fastfanfare");
        Game.Sound.MusicOff = on && !On("music");
        ApplySounds(on ? seed.Hash : null);
        ApplyColors(on ? seed.Hash : null);
        ApplyCharacter(on ? seed.Hash : null);
    }

    private static readonly SoundEffect s_cry = SoundEffect.LinkHurt;
    private string _soundsOf = "";
    private SoundEffect? _cryAt;

    private void ApplySounds(string hash)
    {
        bool shuffled = hash != null && On("shufflesfx");
        string cry = hash != null ? Settings["oof"] : "", all = shuffled + hash + cry;
        if (all == _soundsOf)
            return;
        _soundsOf = all;
        var order = shuffled ? EffectShuffle.Of(hash) : null;
        Game.Sound.SetEffectOrder(order?.ToDictionary(e => (SoundEffect)e.Key, e => ((SoundEffect)e.Value.Plays, e.Value.With == 0 ? (SoundEffect?)null : (SoundEffect)e.Value.With)));
        if (_cryAt is { } was)
            Game.Sound.ResetEffect(was);
        _cryAt = null;
        if (cry.Length == 0)
            return;
        // (shuffled, it is heard where the cry went)
        var at = order == null ? s_cry : (SoundEffect)order.First(e => e.Value.Plays == (int)s_cry).Key;
        if (Game.Sound.ReplaceEffect(at, _ctx.PathOf(Path.Combine(CryFolder, cry))))
            _cryAt = at;
        else
            _ctx.LogWarning($"{CryFolder}/{cry}: not a sound the game can play");
    }

    private const string CryFolder = "Sounds";

    /// <summary>The player's own cry for Link; false: no sound the game knows.</summary>
    public bool TakeCry(string name, byte[] bytes)
    {
        if (Path.GetExtension(name).ToLowerInvariant() == ".brr")
        {
            if (BrrSound.ToWav(bytes) is not { } wav)
                return false;
            (name, bytes) = (Path.ChangeExtension(name, ".wav"), wav);
        }
        Directory.CreateDirectory(_ctx.PathOf(CryFolder));
        File.WriteAllBytes(_ctx.PathOf(Path.Combine(CryFolder, Path.GetFileName(name))), bytes);
        _soundsOf = "";
        Set("oof", Path.GetFileName(name));
        return _seed() == null || _cryAt != null;
    }

    public static readonly string[] CryKinds = { ".wav", ".ogg", ".mp3", ".brr" };

    // ---- the colors
    private static readonly (string Key, PaletteId[] Palettes)[] s_colors =
    {
        ("ow_palettes", new[] { PaletteId.OverworldBackgroundMain, PaletteId.OverworldBackgroundAux12, PaletteId.OverworldBackgroundAux3 }),
        ("uw_palettes", new[] { PaletteId.DungeonBackground }), ("hud_palettes", new[] { PaletteId.Hud }),
        ("sword_palettes", new[] { PaletteId.Sword }), ("shield_palettes", new[] { PaletteId.Shield }),
    };
    private const int DungeonColors = 90;   // (of one of the dungeons' twenty palettes)

    private readonly Dictionary<string, string> _colorsOf = new();

    /// <summary>The colors of what a setting is about, those of the seed played or, without one, of an example; null: the game's own.</summary>
    public ColorShuffle ColorsOf(string key, string what = null)
    {
        string hash = _seed()?.Hash ?? "Triforge";
        return Enum.TryParse<ColorMode>(Drawn(key, hash), true, out var mode) && mode != ColorMode.Default ? new ColorShuffle(mode, hash, what ?? key) : null;
    }

    /// <summary>A game file plays a seed now.</summary>
    public bool Plays => _seed() != null;

    private void ApplyColors(string hash)
    {
        foreach (var (key, palettes) in s_colors)
        {
            string asked = hash == null || Of(key) == "default" ? null : hash + " " + Of(key);
            if (_colorsOf.GetValueOrDefault(key) == asked)
                continue;
            _colorsOf[key] = asked;
            if (key == "ow_palettes")
                Game.Graphics.Palettes.GroundColor = null;
            foreach (var id in palettes)
            {
                var palette = Game.Graphics.Palettes[id];
                palette.Reset();
                if (asked == null)
                    continue;
                var colors = palette.All;
                ColorShuffle shuffle = null;
                for (int i = 0; i < colors.Length; i++)
                {
                    if (i == 0 || id == PaletteId.DungeonBackground && i % DungeonColors == 0)
                        shuffle = ColorsOf(key, id == PaletteId.DungeonBackground ? $"dungeon {i / DungeonColors}" : null);
                    colors[i] = shuffle.Of(colors[i]);
                }
                palette.Set(0, colors);
                if (key == "ow_palettes")
                    Game.Graphics.Palettes.GroundColor = shuffle.Of;
            }
        }
    }

    /// <summary>Something drawn from the game's data with its own colors, those of the seed put aside meanwhile.</summary>
    public T WithGameColors<T>(Func<T> draw)
    {
        var changed = s_colors.SelectMany(c => c.Palettes).Select(id => Game.Graphics.Palettes[id]).Where(p => p.IsChanged).Select(p => (Palette: p, Colors: p.All)).ToArray();
        foreach (var (palette, _) in changed)
            palette.Reset();
        try { return draw(); }
        finally
        {
            foreach (var (palette, colors) in changed)
                palette.Set(0, colors);
        }
    }

    // ---- the character
    private LinkSprite _before, _worn;   // what Link wore before a seed's character, and that character

    private LinkSprite Chosen(string hash) => Settings["sprite"] switch
    {
        "" => null,
        Option.Random => Characters.Files.Count == 0 ? null : Characters.Of(Characters.Files[(int)new Prando(hash + " character").Next(0, Characters.Files.Count - 1)]),
        var file => Characters.Of(file),
    };

    /// <summary>The character the settings give (that of the seed played, when it draws one); null: Link's own look.</summary>
    public LinkSprite Character => Chosen(_seed()?.Hash ?? "Triforge");

    private string _wornFor;

    private void ApplyCharacter(string hash)
    {
        string asked = hash == null ? null : hash + " " + Settings["sprite"];
        if (asked == _wornFor)
            return;
        _wornFor = asked;
        Wear(hash == null ? null : Chosen(hash));
    }

    private void Wear(LinkSprite look)
    {
        var link = Game.Graphics.Link;
        if (_worn == null && look != null)
            _before = link.Current ?? link.Original;
        if ((look ?? _before) is not { } next)
            return;
        if (_worn != look)
            link.Apply(next);
        _worn = look;
        if (look == null)
            _before = null;
    }

    private readonly Random _random = new();

    // another of the player's characters, when what they chose for it happens
    private void Happened(string what)
    {
        if (_seed() == null || !Game.World.IsPlaying || !On("random_sprite_on_event") || !On(what) || Characters.Files.Count == 0)
            return;
        if (Characters.Of(Characters.Files[_random.Next(Characters.Files.Count)]) is { } other)
            Wear(other);
    }

    private bool _inside, _slashing;
    private string _toldNoSwap;   // the race that said it

    // L or R pressed in a race that keeps them from changing the item in hand: said once, or they would look broken.
    private void TellNoSwap()
    {
        if ((Game.Memory.filtered_joypad_L & 0x30) == 0 || Settings["quickswap"] == "false" || _toldNoSwap == _seed().Hash)
            return;
        _toldNoSwap = _seed().Hash;
        Game.Ui.Notifications.Show(null, 0, "No quick swap", "This race does without it");
    }

    /// <summary>After each frame of a seed.</summary>
    public void Frame()
    {
        if (_seed() == null)
            return;
        if (!Game.World.IsPlaying)
            return;
        if (Of("quickswap") == "true")
            _slots.QuickSwap();
        else if (_seed().Rules.QuickSwapForbidden)
            TellNoSwap();
        bool inside = Game.World.IsIndoors, slashing = (Game.Memory.button_mask_b_y & 0x80) != 0 && Game.Items[Equipment.Sword].Level > 0;
        if (inside != _inside)
            Happened(inside ? "on_enter" : "on_exit");
        if (slashing && !_slashing)
            Happened("on_slash");
        (_inside, _slashing) = (inside, slashing);
    }
}
