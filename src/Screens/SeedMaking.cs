using Microsoft.Xna.Framework;
using Randomizer.Gen;
using Randomizer.Makers;
using Triforge.Presentation.Ui;

namespace Randomizer;

/// <summary>
/// A seed being made behind a screen, then written in the seeds' folder. The screen calls <see cref="Update"/> first, does
/// nothing else while it is true, and draws it last. Back stops waiting for it.
/// </summary>
internal sealed class SeedMaking
{
    private readonly RandomizerMod _mod;
    private Task<MadeSeed> _making;
    private Action<Seed> _done;

    public SeedMaking(RandomizerMod mod) => _mod = mod;

    /// <summary>Why the last one was not made, null when it was.</summary>
    public string Error { get; set; }

    /// <param name="done">Given the seed once it is written, and its spoiler read when it is shown only then.</param>
    public void Start(Func<MadeSeed> make, Action<Seed> done)
    {
        _mod.BeforeMaking();
        (Error, _done) = (null, done);
        _making = Task.Run(make);
    }

    /// <summary>What a player is told when no seed could be made.</summary>
    public static string Said(Exception why) => why switch
    {
        NotSupportedException => "No seed with these settings: " + why.Message.TrimEnd('.') + ".",
        FillException => "No seed could be made with these settings. Try again, or change a setting.",
        _ => "The seed could not be made.",
    };

    /// <summary>True while it is being made.</summary>
    public bool Update(UiInput input)
    {
        if (_making == null)
            return false;
        if (!_making.IsCompleted)
        {
            // (it ends by itself, and nothing is kept of it)
            if (input.Back)
            {
                _making = null;
                Look.Refused();
            }
            return true;
        }
        var making = _making;
        _making = null;
        if (making.IsFaulted)
        {
            var why = making.Exception.GetBaseException();
            Error = Said(why);
            _mod.Warn($"seed not made: {why}");
            Look.Refused();
        }
        else if (_mod.Folder.Add(making.Result) is not { } seed)
        {
            Error = "The seed could not be saved in the Seeds folder.";
            Look.Refused();
        }
        else
        {
            Look.Chosen();
            // (its spoiler, asked for once: before it is played, and never again)
            if (making.Result.Once is { } once)
                Game.Ui.Screens.Open(new SpoilerScreen(seed.Name, Seed.Parse(once, "", default).Spoiler, "Shown only this once", () => _done(seed)));
            else
                _done(seed);
        }
        return true;
    }

    public void Draw(UiPainter p, double age)
    {
        if (_making == null)
            return;
        p.Fill(new Rectangle(0, 0, p.Width, p.Height), new Color(0x15, 0x10, 0x0A) * 0.72f);
        p.TextCentered("Making the seed" + new string('.', 1 + (int)(age * 2) % 3), p.Width / 2f, p.Height / 2f - p.LineHeight(UiTextSize.Title) / 2, UiTheme.Text, UiTextSize.Title);
        float w = p.Glyph("Back", 0, 0, false) + 8 * p.S + p.Measure("Stop", UiTextSize.Small).X;
        Look.KeysAt(p, (p.Width - w) / 2, p.Height / 2f + p.LineHeight(UiTextSize.Title), w, (new[] { "Back" }, "Stop"));
    }
}
