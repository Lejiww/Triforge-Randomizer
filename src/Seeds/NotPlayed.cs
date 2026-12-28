namespace Randomizer;

/// <summary>What a seed asks of the game that the mod does not do yet: it is told, and the seed refused, rather than
/// played otherwise than its randomizer's.</summary>
internal static class NotPlayed
{
    public static IEnumerable<string> Of(Seed seed)
    {
        if (seed.Origin == SeedOrigin.Triforge)
            yield break;
        if (seed.Multiworld != null && seed.Online == null && seed.Code == null)
            yield return "a world played with others, by its spoiler alone (its .aplttp is needed)";
    }
}
