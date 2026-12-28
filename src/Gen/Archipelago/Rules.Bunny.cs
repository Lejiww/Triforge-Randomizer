// From Archipelago (worlds/alttp), MIT License, Copyright (c) 2017 LLCoolDave, 2025 Berserker66, 2022 CaitSith2, 2021 LegendaryLinux.
namespace Randomizer.Archipelago;

internal sealed partial class Rules
{
    private static bool IsRevivalDungeon(string name) => s_invalidBunnyRevivalDungeons.Contains(name);

    // What each way asked before the bunny's rules were added.
    private Dictionary<Entrance, Func<State, bool>> _before = new();

    /// <summary>Where Link is a bunny, what asks for the pearl, or for a way to come in from the other world.</summary>
    private void SetBunnyRules(bool inverted)
    {
        if (world.Guess != Guess.None)
            _before = world.Entrances.Where(e => e.AccessRule != null).ToDictionary(e => e, e => e.AccessRule);
        bool glitched = Options.GlitchesRequired != "no_glitches";
        bool IsBunny(Region region) => region != null && (inverted ? region.IsLightWorld : region.IsDarkWorld);

        foreach (string name in s_bunnyImpassableCaves)
        {
            var region = world.Region(name);
            if (!IsBunny(region))
                continue;
            var rule = BunnyRule(region, inverted);
            foreach (var way in region.Exits)
                AddRule(way, rule);
        }
        var paradox = world.Region("Light World Death Mountain Shop");
        if (IsBunny(paradox))
            AddRule(paradox.Entrances[0], BunnyRule(paradox, inverted));

        foreach (var way in world.Entrances)
        {
            var region = way.ConnectedRegion;
            if (!IsBunny(region))
                continue;
            if (glitched)
            {
                if (region.Type == RegionType.Dungeon)
                {
                    if (way.ParentRegion.Type != RegionType.Dungeon && IsRevivalDungeon(region.Name))
                        AddRule(way, BunnyRule(region, inverted, null, way));
                    continue;
                }
            }
            foreach (var location in region.Locations)
                if (!(glitched && s_invalidMirrorBunnyEntrances.Contains(way.Name)) && !s_bunnyAccessibleLocations.Contains(location.Name))
                    AddRule(location, BunnyRule(region, inverted, location));
        }
    }

    private Func<State, bool> BunnyRule(Region region, bool inverted, Location location = null, Entrance through = null)
    {
        bool IsLink(Region r) => r != null && (inverted ? r.IsDarkWorld : r.IsLightWorld);
        bool IsBunny(Region r) => r != null && (inverted ? r.IsLightWorld : r.IsDarkWorld);
        bool HasPearl(State state) => state.Has(player, Thing.MoonPearl);
        bool HasMirror(State state) => state.Has(player, Thing.MagicMirror);

        bool glitched = Options.GlitchesRequired != "no_glitches";
        bool superbunny = location != null && Glitches.SuperbunnyLocations.Contains(location.Name);
        if (glitched)
        {
            if (region.Name == "Swamp Palace (Entrance)")
                return HasPearl;
            if (region.Name == "Tower of Hera (Bottom)")   // (the crystal has to be hit)
                return state => HasMirror(state) && HasSword(state) || HasPearl(state);
            if (IsRevivalDungeon(region.Name))
                return state => HasMirror(state) || HasPearl(state);
            if (region.Type == RegionType.Dungeon)
                return _ => true;
            if ((!superbunny || through != null && IsRevivalDungeon(through.Name)) && !IsLink(region))
                return HasPearl;
        }
        else if (!IsLink(region))
            return HasPearl;

        // of both worlds: with the pearl, or by a way that comes from where Link is himself
        var options = new List<Func<State, bool>> { HasPearl };
        if (world.Guess != Guess.None)
        {
            // (here every way is tried, where the seeds' rules take the first one found to each cave; at best the region may not be
            // of both worlds, and any door not gone through yet may lead there)
            bool best = world.Guess == Guess.Best;
            void Back(Region at, List<Func<State, bool>> path, List<Region> been)
            {
                foreach (var way in at.Entrances.Where(w => !been.Contains(w.ParentRegion)))
                {
                    var from = way.ParentRegion;
                    List<Func<State, bool>> asked = _before.GetValueOrDefault(way) is { } rule ? [.. path, rule] : path;
                    if (from.Name != World.Unseen && (best ? IsLink(from) || !IsBunny(from) : IsLink(from) && !IsBunny(from)))
                        options.Add(state => from.CanReach(state) && asked.TrueForAll(need => need(state)));
                    if ((IsBunny(from) || from.Name == World.Unseen) && from.Type is RegionType.Cave or RegionType.Dungeon)
                        Back(from, asked, [.. been, from]);
                }
            }
            Back(region, [], [region]);
        }
        var seen = new HashSet<Region> { region };
        var queue = new Queue<(Region At, List<Func<State, bool>> Path)>([(region, [])]);
        while (queue.TryDequeue(out var step))
            foreach (var way in step.At.Entrances)
            {
                var from = way.ParentRegion;
                if (!seen.Add(from))
                    continue;
                List<Func<State, bool>> path = way.AccessRule == null ? step.Path : [.. step.Path, way.AccessRule];
                if (!IsLink(from))
                {
                    if (!glitched || IsRevivalDungeon(way.Name) || world.Guess == Guess.Worst && from.Name == World.Unseen)
                        continue;
                    // (the way itself is not asked here, as in the original: only what the trick needs)
                    if (s_swordRequiredSuperbunnyMirrorRegions.Contains(region.Name))
                        options.Add(state => HasMirror(state) && HasSword(state));
                    else if (s_bootsRequiredSuperbunnyMirrorRegions.Contains(region.Name) || location != null && s_bootsRequiredSuperbunnyMirrorLocations.Contains(location.Name))
                        options.Add(state => HasMirror(state) && state.Has(player, Thing.PegasusBoots));
                    else if (superbunny)
                        options.Add(from.Name == "Superbunny Cave (Bottom)" || region.Name == "Kakariko Well (top)" ? _ => true : HasMirror);
                    if (from.Type != RegionType.Cave)
                        continue;
                }
                if (IsBunny(from))
                    queue.Enqueue((from, path));
                else
                    options.Add(state => way.CanReach(state) && path.TrueForAll(rule => rule(state)));
            }
        if (world.Guess == Guess.None)
            return state => options.Exists(option => option(state));
        // (a way may ask for the very place this is asked for: then it is no way there)
        bool asking = false;
        return state =>
        {
            if (asking)
                return false;
            asking = true;
            bool some = options.Exists(option => option(state));
            asking = false;
            return some;
        };
    }

    // ---- the glitches of the overworld ----

    private void OverworldGlitchesRules()
    {
        bool inverted = Options.Mode == "inverted";
        void Open(IEnumerable<GlitchWay> ways, Func<State, bool> rule)
        {
            foreach (var way in ways)
                world.Entrance(way.Name).AccessRule = rule;
        }
        bool HasMirror(State state) => state.Has(player, Thing.MagicMirror);

        Open(Glitches.BootsClipsLight(inverted), CanBootsClipLw);
        Open(Glitches.BootsClipsDark(inverted), CanBootsClipDw);
        Open(Glitches.SpeedDrops(inverted), CanGetGlitchedSpeedDw);
        if (!inverted)
        {
            world.Entrance("Ice Palace Clip").AccessRule = state => CanBootsClipDw(state) && state.Has(player, Thing.Flippers);
            Alternate(world.Entrance("Dark Death Mountain Ledge Clip Spot"), HasMirror);
            Open(Glitches.MirrorClips, HasMirror);
            Open(Glitches.MirrorOffsetsDark, state => HasMirror(state) && CanBootsClipLw(state));
            world.Entrance("Turtle Rock Teleporter").AccessRule = state => (CanBootsClipLw(state) || CanLiftHeavyRocks(state)) && state.Has(player, Thing.Hammer);
            Alternate(world.Entrance("Waterfall of Wishing"), state => state.Has(player, Thing.MoonPearl) || state.Has(player, Thing.PegasusBoots));
        }
        else
        {
            Open(Glitches.MirrorOffsetsLight, state => HasMirror(state) && CanBootsClipDw(state));
            world.Entrance("Death Mountain Offset Mirror (Houlihan Exit)").AccessRule =
                state => HasMirror(state) && CanBootsClipDw(state) && state.Has(player, Thing.MoonPearl);
            Alternate(world.Entrance("Waterfall of Wishing Cave"), state => state.Has(player, Thing.MoonPearl));
        }
        world.Entrance("Dark Desert Teleporter").AccessRule =
            state => (state.Has(player, Thing.Flute) || state.Has(player, Thing.PegasusBoots)) && CanLiftHeavyRocks(state);
        Alternate(world.Entrance("Catfish Exit Rock"), CanBootsClipDw);
        Alternate(world.Entrance("East Dark World Broken Bridge Pass"), CanBootsClipDw);
        var ledge = world.Location("Zora's Ledge");
        ledge.AccessRule = OrElse(ledge.AccessRule, state => state.Has(player, Thing.PegasusBoots));
    }

    private static void Alternate(Entrance way, Func<State, bool> rule) => way.AccessRule = OrElse(way.AccessRule, rule);

    // ---- the clips from one dungeon into another ----

    private State WithPearl(State state)
    {
        if (state.Has(player, Thing.MoonPearl))
            return state;
        var with = state.Copy();
        with.Add(player, Thing.MoonPearl);
        return with;
    }

    /// <summary>Where a clip that comes out of a dungeon lets one go, as its doors are shuffled.</summary>
    private void DungeonReentryRules(Entrance clip, string dungeon, string exit)
    {
        var door = world.Region(dungeon).Entrances.Find(e => e.Name != clip.Name) ?? throw new NotSupportedException($"nothing leads to {dungeon} any more");
        if (world.Guess == Guess.Worst && door.ParentRegion.Name == World.Unseen)   // (nobody knows what the clip asks for)
            SetRule(clip, s_never);
        if (!world.FixPalaceOfDarknessExit)
        {
            switch (door.Name)
            {
                case "Skull Woods Final Section":   // (not there before it is burnt open from its other side)
                    SetRule(clip, s_never);
                    break;
                case "Misery Mire":
                    AddRule(clip, state => HasSword(state) && HasMiseryMireMedallion(state));
                    break;
                case "Agahnims Tower":
                    AddRule(clip, state => state.Has(player, Thing.Cape) || HasBeamSword(state) || state.Has(player, Thing.BeatAgahnim1));
                    break;
            }
            AddRule(world.Entrance(exit), door.CanReach);
        }
        else if (!world.FixFakeWorld)
        {
            AddRule(clip, state => door.AccessRule == null || door.AccessRule(WithPearl(state)));
            AddRule(world.Entrance(exit), door.CanReach);
        }
    }

    private void UnderworldGlitchesRules()
    {
        // the Ice Palace, its first wall gone through
        var ice = world.Region("Ice Palace (Entrance)");
        AddRule(world.Entrance("Ice Palace (Main)"), state => CanBombClip(state, ice), "or");
        AddRule(world.Location("Ice Palace - Freezor Chest"), CanMeltThings);
        AddRule(world.Location("Ice Palace - Jelly Key Drop"), state => CanBombClip(state, ice), "or");

        var kiki = world.Entrance("Kiki Skip");
        SetRule(kiki, state => CanBombClip(state, kiki.ParentRegion));
        DungeonReentryRules(kiki, "Palace of Darkness (Entrance)", "Palace of Darkness Exit");

        // from the Mire to Hera, from Hera to the swamp, the Mire's keys used on their doors
        var (mire, hera) = (world.Region("Misery Mire (West)"), world.Region("Tower of Hera (Top)"));
        bool MireClip(State state) => mire.CanReach(state) && CanBombClip(state, mire) && HasFireSource(state);
        bool HeraClip(State state) => hera.CanReach(state) && CanBombClip(state, hera);
        AddRule(world.Entrance("Tower of Hera Big Key Door"), state => MireClip(state) && state.Has(player, Thing.BigKeyMiseryMire), "or");
        AddRule(world.Entrance("Swamp Palace Small Key Door"), MireClip, "or");
        AddRule(world.Entrance("Swamp Palace (Center)"), state => MireClip(state) || HeraClip(state), "or");

        if (!world.SwampPatchRequired)
        {
            var moat = world.Entrance("Swamp Palace Moat");
            if (Options.EntranceShuffle is "vanilla" or "dungeons_simple" or "dungeons_full" or "dungeons_crossed")
            {
                bool inverted = Options.Mode == "inverted";
                bool Through(State state, string door) => world.Entrance(door).ConnectedRegion.Name switch
                {
                    "Misery Mire (Entrance)" => true,
                    "Tower of Hera (Bottom)" => ReachesEntrance(state, "Tower of Hera Big Key Door"),
                    World.Unseen => world.Guess == Guess.Best,
                    _ => false,
                };
                AddRule(moat, state => state.Has(player, Thing.MagicMirror) || ReachesEntrance(state, "Old Man S&Q") && MireClip(state)
                    && ((state.Has(player, Thing.MoonPearl) || !inverted) && Through(state, "Tower of Hera")
                        || (state.Has(player, Thing.MoonPearl) || inverted) && Through(state, inverted ? "Inverted Ganons Tower" : "Ganons Tower")));
            }
            else
                AddRule(moat, state => state.Has(player, Thing.MagicMirror));
        }

        var (toHera, toSwamp) = (world.Entrance("Mire to Hera Clip"), world.Entrance("Hera to Swamp Clip"));
        SetRule(toHera, MireClip);
        SetRule(toSwamp, state => MireClip(state) && state.Has(player, Thing.Flippers));
        DungeonReentryRules(toHera, "Tower of Hera (Bottom)", "Tower of Hera Exit");
        DungeonReentryRules(toSwamp, "Swamp Palace (Entrance)", "Swamp Palace Exit");
    }
}
