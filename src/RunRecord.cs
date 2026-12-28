using Triforge.Api;

namespace Randomizer;

/// <summary>What is counted while a seed is played, kept with its game file, for the clock and the end's statistics.</summary>
public sealed class RunCounts
{
    /// <summary>The frames since the start (60 a second), those spent in the items' menu.</summary>
    public long Frames { get; set; }
    public long InMenu { get; set; }
    /// <summary>What the clocks found add to the clock's time, in frames, and what became of it.</summary>
    public long ClockTime { get; set; }
    public ClockState Clock { get; set; }
    /// <summary>When the first of each was found, in frames since the start (0: never).</summary>
    public long Sword { get; set; }
    public long Boots { get; set; }
    public long Flute { get; set; }
    public long Mirror { get; set; }
    /// <summary>The bosses beaten without a sword, then with each of the four.</summary>
    public int[] Bosses { get; set; } = new int[5];
    /// <summary>The damage taken and the magic used, in the game's units.</summary>
    public int Damage { get; set; }
    public int Magic { get; set; }
    public int Bonks { get; set; }
    public int SavesAndQuits { get; set; }
    public int Deaths { get; set; }
    public int Revivals { get; set; }
    /// <summary>The items collected; those of Ganon's Tower until its big key, the key with them.</summary>
    public int Items { get; set; }
    public int TowerItems { get; set; }
    public bool HasTowerKey { get; set; }
}

/// <summary>The clock's time: going on, past its end and counted below zero, or over.</summary>
public enum ClockState { Runs, Below, Over }

/// <summary>
/// Counts what happens in the game file played, as the randomizers' ROMs do, until its goal is reached.
/// </summary>
internal sealed class RunRecord
{
    private readonly ModContext _ctx;
    private readonly Func<SeedRecord> _seed;

    public RunRecord(ModContext ctx, Func<SeedRecord> seed)
    {
        (_ctx, _seed) = (ctx, seed);
        Game.Events.Player.Damaging.Subscribe(hurt => { if (!hurt.Cancel) Hurt(hurt.Amount); });
        Game.Events.Player.FallHurting.Subscribe(fall => Hurt(fall.Amount));
        Game.Events.Player.MagicChanged.Subscribe(magic =>
        {
            if (Counting && Game.World.IsPlaying && magic.Previous > magic.Current)
                Counts.Magic = Math.Min(Counts.Magic + magic.Previous - magic.Current, 0xffff);
        });
        Game.Events.Player.Bonked.Subscribe(_ => { if (Counting) Counts.Bonks = Math.Min(Counts.Bonks + 1, 99); });
        Game.Events.Game.ModuleChanged.Subscribe(e =>
        {
            if (!Counting)
                return;
            if (e.Current == GameModule.SaveAndQuit)
                Counts.SavesAndQuits = Math.Min(Counts.SavesAndQuits + 1, 99);
            // (Agahnim's last words over, his fall from the tower, Ganon in his own room: the other bosses leave a heart)
            else if (e.Current is GameModule.MirrorWarp or GameModule.GanonEmerges || e.Current == GameModule.TriforceRoom && Game.World.IsIndoors && Game.Memory.dungeon_room_index == 0)
                BossBeaten();
        });
    }

    private bool Counting => _seed() != null && !Over;

    private void Hurt(int amount)
    {
        if (Counting && amount > 0)
            Counts.Damage = Math.Min(Counts.Damage + amount, 0xffff);
    }

    private void BossBeaten() => Counts.Bosses[Game.Memory.link_sword_type is >= 1 and <= 4 and var sword ? sword : 0]++;

    /// <summary>An item given to Link.</summary>
    public void Got(string item)
    {
        if (!Counting)
            return;
        if (item.Contains("Sword") && Counts.Sword == 0) Counts.Sword = Counts.Frames;
        if (item == "PegasusBoots" && Counts.Boots == 0) Counts.Boots = Counts.Frames;
        if (item.StartsWith("Ocarina") && Counts.Flute == 0) Counts.Flute = Counts.Frames;
        if (item == "MagicMirror" && Counts.Mirror == 0) Counts.Mirror = Counts.Frames;
        _towerKey |= DungeonItems.Of(item) is { Kind: "BigKey", Dungeon: GanonsTower };
    }

    private const int GanonsTower = 13;
    private bool _towerKey;

    /// <summary>A location's item was taken (after <see cref="Got"/>).</summary>
    public void Taken(string location)
    {
        if (!Counting || Roms.RomLocations.IsOwnPrize(location, _seed().Rules) || !Locations.All.Contains(location))
            return;
        Counts.Items++;
        if (location.EndsWith(" - Boss"))
            BossBeaten();
        if (!Counts.HasTowerKey && DungeonItems.Of("Key" + Roms.RomLocations.Dungeon(location)) is { Dungeon: GanonsTower })
            Counts.TowerItems++;
    }

    /// <summary>A place of a shop, or a cave of choice, the seed counts among its items: bought there for the first time.</summary>
    public void Bought()
    {
        if (Counting)
            Counts.Items++;
    }

    public RunCounts Counts { get; private set; } = new();

    /// <summary>The goal reached, nothing is counted any more.</summary>
    public bool Over => _ctx.FileData.Get("Beaten", false);

    /// <summary>A game file is loaded: its counts; a seed begun now starts with its clock's time.</summary>
    public void Read() => Counts = _ctx.FileData.Get<RunCounts>("Run")
        ?? new() { ClockTime = _seed()?.Rules is { AsTheirRoms: true, Clock: { } clock } ? clock.Start : 0 };

    public void Save(ModFileData data)
    {
        if (_seed() != null)
            data.Set("Run", Counts);
    }

    private int _death = -1;   // the step of the death's scene

    public void Frame()
    {
        if (_towerKey)
            (Counts.HasTowerKey, _towerKey) = (true, false);
        if (_seed() == null || Over || Game.World.Module is < GameModule.LoadingFile or GameModule.Attract)
            return;
        Counts.Frames++;
        if (Game.World.Module == GameModule.Interface && Game.Memory.submodule_index == ItemMenu)
            Counts.InMenu++;
        int death = Game.World.Module == GameModule.GameOver ? Game.Memory.submodule_index : -1;
        if (death != _death && death == DeathsChoice)
            Counts.Deaths++;
        if (death != _death && death == DeathsFairy)
            Counts.Revivals++;
        _death = death;
    }

    private const int ItemMenu = 1, DeathsChoice = 9, DeathsFairy = 10;
}
