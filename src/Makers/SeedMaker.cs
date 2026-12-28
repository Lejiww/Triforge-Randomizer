using Randomizer.Options;

namespace Randomizer.Makers;

/// <summary>A seed just made: what identifies it, its name (its file's too) and its file's text.</summary>
/// <param name="Named">The player gave it its name or its notes.</param>
/// <param name="Once">The same with its spoiler, to be shown now and never again; null: nothing is.</param>
internal sealed record MadeSeed(string Hash, string Name, string Text, bool Named = false, string Once = null);

/// <summary>
/// A generator of seeds: its settings and what it makes of them and of a seed code (7 items). The same settings and the
/// same code make the same seed on every device. Each randomizer has its own, with its own rules.
/// </summary>
internal abstract class SeedMaker
{
    public abstract OptionList List { get; }

    /// <summary>Offered for a new seed (else only its older codes are played).</summary>
    public virtual bool Offered => true;

    /// <exception cref="Gen.FillException">No seed comes out of this code.</exception>
    /// <exception cref="NotSupportedException">No seed can be made with these settings: why.</exception>
    public abstract MadeSeed Make(OptionSet settings, int[] code);

    /// <summary>Ten letters that tell a seed from another.</summary>
    protected static string Letters(ulong number)
    {
        const string letters = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
        var name = new char[10];
        for (int i = 0; i < name.Length; i++, number /= (ulong)letters.Length)
            name[i] = letters[(int)(number % (ulong)letters.Length)];
        return new string(name);
    }

    public static readonly SeedMaker[] All = { new AlttprMaker(), new ArchipelagoMaker(), new TriforgeMaker() };

    public static SeedMaker Of(OptionList list) => Array.Find(All, m => m.List == list);

    /// <summary>Those a new seed can be made with.</summary>
    public static readonly SeedMaker[] ForNewSeeds = Array.FindAll(All, m => m.Offered);
}
