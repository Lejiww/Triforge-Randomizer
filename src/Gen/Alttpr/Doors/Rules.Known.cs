// From the entrance randomizer of A Link to the Past, MIT License, Copyright (c) 2017 LLCoolDave.
namespace Randomizer.Alttpr.Doors;

internal sealed partial class Rules
{
    // What each way asks, whatever Link is.
    private Dictionary<Entrance, Func<State, bool>> _before;

    /// <summary>The pearl, or any way there from the safe world: the original looks at one way only, and which one depends on the order its world was made in.</summary>
    private Func<State, bool> EveryWay(Region region, Func<Region, bool> safe, Func<Region, bool> changing)
    {
        bool best = world.Guess == Archipelago.Guess.Best;
        var ways = new List<(Region From, List<Func<State, bool>> Path)>();
        Back(region, [], [region]);
        return state => state.HasPearl() || ways.Exists(w => w.From.CanReach(state) && w.Path.TrueForAll(rule => rule(state)));

        void Back(Region at, List<Func<State, bool>> path, List<Region> been)
        {
            foreach (var way in at.Entrances)
            {
                var from = way.ParentRegion;
                bool unseen = from.Name == World.Unseen;
                if (been.Contains(from) || unseen && !best)
                    continue;
                List<Func<State, bool>> asked = [.. path, _before[way]];
                if (!unseen && (best ? safe(from) || !changing(from) : safe(from) && !changing(from)))
                    ways.Add((from, asked));
                if ((unseen || changing(from)) && from.Type is RegionType.Cave or RegionType.Dungeon)
                    Back(from, asked, [.. been, from]);
            }
        }
    }

    /// <summary>
    /// Turtle Rock's doors, when it is not known where one can come in from: the parts one is sure to come to, and those one may.
    /// When they are not the same, what the most careful of the rules asks at worst, what the least careful does at best.
    /// </summary>
    private void SetKnownTrockKeyRules()
    {
        world.OpenUnseen(false);
        var sure = Come();
        world.OpenUnseen(true);
        var perhaps = Come();
        bool best = world.Guess == Archipelago.Guess.Best;
        world.OpenUnseen(best);

        const string key = "Small Key (Turtle Rock)", chest = "Turtle Rock - Big Key Chest";
        if (sure == perhaps || (best ? sure : perhaps).Back)
        {
            SetTrockKeyRules(perhaps.Back, perhaps.Front, perhaps.BigChest, perhaps.Middle);
            return;
        }
        bool InFront(State state) => ItemInLocations(state, "Big Key (Turtle Rock)",
            ["Turtle Rock - Compass Chest", "Turtle Rock - Roller Room - Left", "Turtle Rock - Roller Room - Right"]);
        SetRule(world.Entrance("Turtle Rock Dark Room Staircase"), state => state.HasKey(key, 3));
        SetRule(world.Entrance("Turtle Rock (Chain Chomp Room) (South)"), state => state.HasKey(key, best && InFront(state) ? 2 : 4));
        SetRule(world.Entrance("Turtle Rock (Chain Chomp Room) (North)"), state => state.HasKey(key, best ? 2 : 4));
        SetRule(world.Entrance("Turtle Rock Pokey Room"), state => state.HasKey(key, best ? 1 : 4));
        SetRule(world.Location(chest), state => best ? state.HasKey(key, TrBigKeyChestKeysNeeded(state)) : state.HasKey(key, 4) || Holds(chest, key));

        (bool Back, bool Front, bool BigChest, bool Middle) Come()
        {
            var all = world.GetAllState(true);
            return (all.ReachesRegion("Turtle Rock (Eye Bridge)"), all.ReachesRegion("Turtle Rock (Entrance)"), all.ReachesRegion("Turtle Rock (Big Chest)"),
                all.ReachesRegion("Turtle Rock (Second Section)"));
        }
    }
}
