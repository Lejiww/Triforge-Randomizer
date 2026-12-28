namespace Randomizer.Gen;

/// <summary>
/// Proves a seed: plays it sphere by sphere from what Link starts with (each sphere = every location reachable with
/// the items of the spheres before), and checks that the game can be beaten and that the accessibility asked holds.
/// Its spheres are the spoiler's playthrough.
/// </summary>
internal static class Solver
{
    internal sealed class Report
    {
        /// <summary>The spheres: the locations whose items are taken at each step.</summary>
        public readonly List<List<Location>> Spheres = new();
        public readonly List<string> Problems = new();
        public bool Beatable;
        /// <summary>Locations never reached.</summary>
        public readonly List<Location> Unreached = new();
    }

    public static Report Check(World world)
    {
        var report = new Report();
        var state = new State(world);
        var taken = new HashSet<Location>();
        while (true)
        {
            var sphere = world.Locations.Where(l => !taken.Contains(l) && l.Item != null && l.CanReach(state)).ToList();
            if (sphere.Count == 0)
                break;
            foreach (var l in sphere)
                taken.Add(l);
            foreach (var l in sphere)
                state.Collect(l.Item);
            report.Spheres.Add(sphere.Where(l => !l.Fixed || l.Item.Kind == ItemKind.Event).ToList());
        }
        report.Beatable = state.Has("Triforce");
        foreach (var l in world.Locations)
        {
            if (l.Item == null)
                report.Problems.Add($"{l} has no item");
            else if (!taken.Contains(l))
                report.Unreached.Add(l);
        }
        if (!report.Beatable)
            report.Problems.Add("Ganon cannot be beaten");
        // the accessibility asked: 100% Inventory, every item but filler; 100% Locations, every place; Beatable, Ganon only
        int access = world.Settings["access"];
        foreach (var l in report.Unreached)
            if (access == 1 || (access == 0 && !l.Item.IsFiller))
                report.Problems.Add($"{l} ({l.Item}) cannot be reached");
        // every item where its rules allow it
        foreach (var l in world.Locations)
            if (l.Item != null && !l.Locked && !l.ItemRule(l.Item))
                report.Problems.Add($"{l.Item} is not allowed at {l}");
        return report;
    }
}
