using Randomizer.Gen;
using Randomizer.Options;

namespace Randomizer.Makers;

/// <summary>The mod's own generator: the codes made with it always give the same seed, to the last item. New seeds are made with
/// the two others.</summary>
internal sealed class TriforgeMaker : SeedMaker
{
    public override OptionList List => OptionLists.Triforge;
    public override bool Offered => false;

    public override MadeSeed Make(OptionSet settings, int[] code) => Written(Generator.Generate(TriforgeOptions.Back(settings), code));

    /// <summary>A seed of this generator as its file has it.</summary>
    public static MadeSeed Written(GeneratedSeed made) => new(made.Hash, made.Settings.Name, SpoilerWriter.Write(made, made.Settings.Name, DateTime.Now));
}
