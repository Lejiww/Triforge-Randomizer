using Triforge.Api;

namespace Randomizer;

/// <summary>
/// The clock of some seeds, as their ROMs keep it: the time gone by, or the time left; the clocks found give or take
/// some; what happens at zero is the seed's.
/// </summary>
internal sealed class RunClock
{
    private readonly Func<SeedRecord> _seed;
    private readonly RunRecord _run;
    private readonly Action _end;

    /// <param name="end">The time is out and ends the game.</param>
    public RunClock(Func<SeedRecord> seed, RunRecord run, Action end)
    {
        (_seed, _run, _end) = (seed, run, end);
        Game.Events.Player.Damaging.Subscribe(hurt => { if (OneHit && hurt.Amount > 0 && !hurt.Cancel) hurt.Amount = AllHealth; });
        Game.Events.Player.FallHurting.Subscribe(fall => { if (OneHit) fall.Amount = AllHealth; });
    }

    private const int AllHealth = 0xa0;

    private SeedClock Rules => _seed()?.Rules is { AsTheirRoms: true } rules ? rules.Clock : null;

    /// <summary>The time shown, in frames (below zero: how much below).</summary>
    public long Shown { get; private set; }
    public ClockState State => _run.Counts.Clock;
    public bool Runs => Rules != null;
    /// <summary>The time is out: any hit is the last.</summary>
    public bool OneHit => Rules is { At0: TimeOut.OneHit } && State == ClockState.Over;

    /// <summary>A clock found.</summary>
    public void Got(string item)
    {
        if (Rules is { } r)
            _run.Counts.ClockTime += item switch { "RedClock" => r.Red, "BlueClock" => r.Blue, "GreenClock" => r.Green, _ => 0 };
    }

    /// <summary>A game file is loaded.</summary>
    public void Read()
    {
        if (Rules != null)
            Work();
    }

    // (the ROM works it out every 32 frames)
    public void Frame()
    {
        if (Rules != null && !_run.Over && Game.World.Module > GameModule.LoadingFile && (Game.Memory.frame_counter & 31) == 0)
            Work();
    }

    private void Work()
    {
        var (r, c) = (Rules, _run.Counts);
        if (c.Clock == ClockState.Over && !r.StartsAgain)
            return;
        long time = r.CountsDown ? c.ClockTime - c.Frames : c.Frames - c.ClockTime;
        if (time >= 0)
        {
            if (r.StartsAgain)
                c.Clock = ClockState.Runs;
            Shown = time;
            return;
        }
        switch (r.At0)
        {
            case TimeOut.GoesOn:
                (c.Clock, Shown) = (ClockState.Below, -time);
                break;
            case TimeOut.EndsGame:
                _end();
                break;
            default:
                (c.Clock, c.ClockTime) = (ClockState.Over, c.Frames);
                break;
        }
    }
}
