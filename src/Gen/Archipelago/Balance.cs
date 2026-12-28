// From Archipelago (BaseClasses.py, Fill.py, Main.py), MIT License, Copyright (c) 2017 LLCoolDave, 2025 Berserker66, 2022 CaitSith2, 2021 LegendaryLinux.
namespace Randomizer.Archipelago;

/// <summary>So that nobody waits long for the others: what a player needs from another's world comes earlier.</summary>
internal sealed partial class Multiworld
{
    private static List<Location> InOrder(IEnumerable<Location> places) =>
        places.OrderBy(l => l.Player).ThenBy(l => l.Name, StringComparer.Ordinal).ToList();

    public void Balance()
    {
        var wanted = PlayerWorlds.Where(w => w.Options.ProgressionBalancing > 0).ToDictionary(w => w.Player, w => w.Options.ProgressionBalancing / 100.0);
        if (wanted.Count == 0)
            return;
        var state = new State(this);
        var unchecked_ = Locations().ToHashSet();
        var done = new HashSet<Location>();
        var total = new int[Worlds.Length];
        foreach (var place in Locations().Where(l => !l.Locked))
            total[place.Player]++;
        if (total.All(t => t == 0))
            return;
        var reached = PlayerWorlds.Where(w => total[w.Player] > 0 && w.Locations.Any(l => l.Item != null)).ToDictionary(w => w.Player, _ => 0);
        foreach (int player in wanted.Keys.Where(p => total[p] == 0).ToList())
            wanted.Remove(player);
        double Share(int player, int count) => (double)count / total[player];
        List<Location> Open(State from, IEnumerable<Location> places) => places.Where(l => l.CanReach(from)).ToList();

        while (true)
        {
            var sphere = Open(state, unchecked_).ToHashSet();
            void Take(IEnumerable<Location> places)
            {
                foreach (var place in places)
                {
                    unchecked_.Remove(place);
                    if (!place.Locked)
                        reached[place.Player]++;
                }
            }
            Take(sphere);
            if (done.Count > 0)
            {
                double most = reached.Max(r => Share(r.Key, r.Value));
                var least = wanted.ToDictionary(w => w.Key, w => most * w.Value);
                var late = reached.Where(r => least.TryGetValue(r.Key, out double t) && Share(r.Key, r.Value) < t).Select(r => r.Key).Order().ToList();
                if (late.Count > 0)
                    Help(late, least);
            }

            void Help(List<int> late, Dictionary<int, double> least)
            {
                // what the coming spheres hold for those who wait
                var (coming, left, then, now) = (state.Copy(), unchecked_.ToHashSet(), new Dictionary<int, int>(reached), sphere.ToList());
                var candidates = late.ToDictionary(p => p, _ => new HashSet<Location>());
                while (true)
                {
                    foreach (var place in now.Where(l => l.Advancement))
                    {
                        coming.Collect(place.Item, place);
                        int player = place.Item.Player;
                        if (!place.Locked && !place.Item.SkipsBalancing && candidates.TryGetValue(player, out var theirs) && place.Player != player
                            && place.Progress != Progress.Priority)
                            theirs.Add(place);
                    }
                    now = Open(coming, left);
                    foreach (var place in now)
                    {
                        left.Remove(place);
                        if (!place.Locked)
                            then[place.Player]++;
                    }
                    if (Won(coming) || then.All(r => !least.TryGetValue(r.Key, out double t) || Share(r.Key, r.Value) >= t))
                        break;
                    if (now.Count == 0)
                        throw new Gen.FillException("what is needed to win cannot all be reached");
                }
                var unlocked = unchecked_.Where(l => !left.Contains(l)).ToList();

                // of these, the ones they cannot do without
                var toReplace = new List<Location>();
                foreach (int player in late)
                {
                    var own = unlocked.FindAll(l => l.Player == player);
                    var test = InOrder(candidates[player]);
                    Random.Shuffle(test);
                    while (test.Count > 0)
                    {
                        var testing = test[^1];
                        test.RemoveAt(test.Count - 1);
                        var without = state.Copy();
                        foreach (var place in toReplace.Where(l => l.Item.Player == player).Concat(test))
                            without.Collect(place.Item, place);
                        without.Sweep(own);
                        if (Won(coming) ? !Won(without) : Share(player, reached[player] + Open(without, own).Count) < least[player])
                            toReplace.Add(testing);
                    }
                }

                var free = InOrder(done.Where(l => !l.Advancement && !l.Locked));
                Random.Shuffle(free);
                toReplace = InOrder(toReplace);
                Random.Shuffle(toReplace);
                bool moved = false;
                while (free.Count > 0 && toReplace.Count > 0)
                {
                    var from = toReplace[^1];
                    toReplace.RemoveAt(toReplace.Count - 1);
                    int at = free.FindIndex(l => l.CanFill(state, from.Item, false) && from.CanFill(state, l.Item, false));
                    if (at < 0)
                        continue;
                    var to = free[at];
                    free.RemoveAt(at);
                    (to.Item, from.Item) = (from.Item, to.Item);
                    (to.Item.Location, from.Item.Location) = (to, from);
                    moved = true;
                    state.Collect(to.Item, to);
                }
                if (!moved)
                    return;
                var fresh = Open(state, unlocked.Where(l => late.Contains(l.Player)));
                Take(fresh);
                sphere.UnionWith(fresh);
            }

            foreach (var place in sphere.Where(l => l.Advancement))
                state.Collect(place.Item, place);
            done.UnionWith(sphere);
            if (Won(state) || sphere.Count == 0)
                return;
        }
    }
}
