// From Archipelago (worlds/alttp), MIT License, Copyright (c) 2017 LLCoolDave, 2025 Berserker66, 2022 CaitSith2, 2021 LegendaryLinux.
namespace Randomizer.Archipelago;

internal sealed partial class Rules
{
    private void SetBigBombRules()
    {
        var bombshopEntrance = world.Region("Big Bomb Shop").Entrances[0];
        List<string> normalLWEntrances = ["Blinds Hideout", "Bonk Fairy (Light)", "Lake Hylia Fairy", "Light Hype Fairy", "Desert Fairy",
            "Chicken House", "Aginahs Cave", "Sahasrahlas Hut", "Cave Shop (Lake Hylia)", "Blacksmiths Hut", "Sick Kids House", "Lost Woods Gamble",
            "Fortune Teller (Light)", "Snitch Lady (East)", "Snitch Lady (West)", "Bush Covered House", "Tavern (Front)", "Light World Bomb Hut",
            "Kakariko Shop", "Mini Moldorm Cave", "Long Fairy Cave", "Good Bee Cave", "20 Rupee Cave", "50 Rupee Cave", "Ice Rod Cave", "Bonk Rock Cave",
            "Library", "Potion Shop", "Dam", "Lumberjack House", "Lake Hylia Fortune Teller", "Eastern Palace", "Kakariko Gamble Game",
            "Kakariko Well Cave", "Bat Cave Cave", "Elder House (East)", "Elder House (West)", "North Fairy Cave", "Lost Woods Hideout Stump",
            "Lumberjack Tree Cave", "Two Brothers House (East)", "Sanctuary", "Hyrule Castle Entrance (South)", "Hyrule Castle Secret Entrance Stairs"];
        List<string> lwWalkableEntrances = ["Dark Lake Hylia Ledge Fairy", "Dark Lake Hylia Ledge Spike Cave", "Dark Lake Hylia Ledge Hint", "Mire Shed",
            "Dark Desert Hint", "Dark Desert Fairy", "Misery Mire"];
        List<string> northernDWEntrances = ["Brewery", "C-Shaped House", "Chest Game", "Dark World Hammer Peg Cave", "Red Shield Shop",
            "Dark Sanctuary Hint", "Fortune Teller (Dark)", "Village of Outcasts Shop", "Dark World Lumberjack Shop", "Thieves Town",
            "Skull Woods First Section Door", "Skull Woods Second Section Door (East)"];
        List<string> southernDWEntrances = ["Hype Cave", "Bonk Fairy (Dark)", "Archery Game", "Big Bomb Shop", "Dark Lake Hylia Shop", "Swamp Palace"];
        List<string> isolatedDWEntrances = ["Spike Cave", "Cave Shop (Dark Death Mountain)", "Dark Death Mountain Fairy", "Mimic Cave",
            "Skull Woods Second Section Door (West)", "Skull Woods Final Section", "Ice Palace", "Turtle Rock", "Dark Death Mountain Ledge (West)",
            "Dark Death Mountain Ledge (East)", "Bumper Cave (Top)", "Superbunny Cave (Top)", "Superbunny Cave (Bottom)", "Hookshot Cave",
            "Ganons Tower", "Turtle Rock Isolated Ledge Entrance", "Hookshot Cave Back Entrance"];
        List<string> isolatedLWEntrances = ["Capacity Upgrade", "Tower of Hera", "Death Mountain Return Cave (West)", "Paradox Cave (Top)",
            "Fairy Ascension Cave (Top)", "Spiral Cave", "Desert Palace Entrance (East)"];
        List<string> westLWDMEntrances = ["Old Man Cave (East)", "Old Man House (Bottom)", "Old Man House (Top)", "Death Mountain Return Cave (East)",
            "Spectacle Rock Cave Peak", "Spectacle Rock Cave", "Spectacle Rock Cave (Bottom)"];
        List<string> eastLWDMEntrances = ["Paradox Cave (Bottom)", "Paradox Cave (Middle)", "Hookshot Fairy", "Spiral Cave (Bottom)"];
        List<string> mirrorFromSDWEntrances = ["Two Brothers House (West)", "Cave 45"];
        List<string> castleLedgeEntrances = ["Hyrule Castle Entrance (West)", "Hyrule Castle Entrance (East)", "Agahnims Tower"];
        List<string> desertMirrorableLedgeEntrances = ["Desert Palace Entrance (West)", "Desert Palace Entrance (North)",
            "Desert Palace Entrance (South)", "Checkerboard Cave"];
        SetRule(world.Entrance("Pyramid Fairy"), state => ReachesRegion(state, "East Dark World") && ReachesRegion(state, "Big Bomb Shop")
            && state.Has(player, Thing.Crystal5) && state.Has(player, Thing.Crystal6));
        bool CrossPegBridge(State state)
        {
            return state.Has(player, Thing.Hammer) && state.Has(player, Thing.MoonPearl);
        }
        bool SouthernTeleporter(State state)
        {
            return CanLiftRocks(state) && CrossPegBridge(state);
        }
        bool BasicRoutes(State state)
        {
            return SouthernTeleporter(state) || state.Has(player, Thing.BeatAgahnim1);
        }
        if (normalLWEntrances.Contains(bombshopEntrance.Name))
            AddRule(world.Entrance("Pyramid Fairy"), state => BasicRoutes(state) || state.Has(player, Thing.MagicMirror));
        else if (lwWalkableEntrances.Contains(bombshopEntrance.Name))
            AddRule(world.Entrance("Pyramid Fairy"), state => state.Has(player, Thing.MagicMirror) && BasicRoutes(state));
        else if (northernDWEntrances.Contains(bombshopEntrance.Name))
            AddRule(world.Entrance("Pyramid Fairy"), state => (CanLiftHeavyRocks(state) && CrossPegBridge(state))
                || (state.Has(player, Thing.MagicMirror) && BasicRoutes(state)));
        else if (bombshopEntrance.Name == "Bumper Cave (Bottom)")
            AddRule(world.Entrance("Pyramid Fairy"), state => (CanLiftHeavyRocks(state) && CrossPegBridge(state))
                || ((CanLiftRocks(state) || state.Has(player, Thing.Flute)) && state.Has(player, Thing.MagicMirror) && BasicRoutes(state)));
        else if (southernDWEntrances.Contains(bombshopEntrance.Name))
            AddRule(world.Entrance("Pyramid Fairy"), state => CrossPegBridge(state) || (state.Has(player, Thing.MagicMirror)
                && state.Has(player, Thing.BeatAgahnim1)));
        else if (isolatedDWEntrances.Contains(bombshopEntrance.Name))
            AddRule(world.Entrance("Pyramid Fairy"), state => state.Has(player, Thing.MagicMirror) && state.Has(player, Thing.ActivatedFlute)
                && BasicRoutes(state));
        else if (isolatedLWEntrances.Contains(bombshopEntrance.Name))
            AddRule(world.Entrance("Pyramid Fairy"), state => state.Has(player, Thing.ActivatedFlute) && BasicRoutes(state));
        else if (westLWDMEntrances.Contains(bombshopEntrance.Name))
            AddRule(world.Entrance("Pyramid Fairy"), state => state.Has(player, Thing.ActivatedFlute)
                && (state.Has(player, Thing.MagicMirror) || BasicRoutes(state)));
        else if (eastLWDMEntrances.Contains(bombshopEntrance.Name))
            AddRule(world.Entrance("Pyramid Fairy"), state => state.Has(player, Thing.ActivatedFlute)
                && ((state.Has(player, Thing.MagicMirror) && state.Has(player, Thing.Hookshot)) || BasicRoutes(state)));
        else if (bombshopEntrance.Name == "Fairy Ascension Cave (Bottom)")
            AddRule(world.Entrance("Pyramid Fairy"), state => state.Has(player, Thing.ActivatedFlute)
                && ((state.Has(player, Thing.MagicMirror) && state.Has(player, Thing.Hookshot) && CanLiftHeavyRocks(state)) || BasicRoutes(state)));
        else if (castleLedgeEntrances.Contains(bombshopEntrance.Name))
            AddRule(world.Entrance("Pyramid Fairy"), state => state.Has(player, Thing.MagicMirror)
                || (state.Has(player, Thing.ActivatedFlute) && BasicRoutes(state)));
        else if (desertMirrorableLedgeEntrances.Contains(bombshopEntrance.Name))
            AddRule(world.Entrance("Pyramid Fairy"), state => ((ReachesRegion(state, "Dark Desert") && state.Has(player, Thing.MagicMirror))
                || state.Has(player, Thing.ActivatedFlute)) && BasicRoutes(state));
        else if (bombshopEntrance.Name == "Old Man Cave (West)")
            AddRule(world.Entrance("Pyramid Fairy"), state => (state.Has(player, Thing.ActivatedFlute) || CanLiftRocks(state)) && BasicRoutes(state));
        else if (bombshopEntrance.Name == "Graveyard Cave")
            AddRule(world.Entrance("Pyramid Fairy"), state => (state.Has(player, Thing.ActivatedFlute)
                || (ReachesRegion(state, "West Dark World") && state.Has(player, Thing.MoonPearl) && state.Has(player, Thing.MagicMirror)))
                && BasicRoutes(state));
        else if (mirrorFromSDWEntrances.Contains(bombshopEntrance.Name))
            AddRule(world.Entrance("Pyramid Fairy"), state => (state.Has(player, Thing.ActivatedFlute)
                || (ReachesRegion(state, "South Dark World") && state.Has(player, Thing.MagicMirror))) && BasicRoutes(state));
        else if (bombshopEntrance.Name == "Dark World Potion Shop")
            AddRule(world.Entrance("Pyramid Fairy"), state => (state.Has(player, Thing.MoonPearl)
                && (state.Has(player, Thing.Hammer) || CanLiftRocks(state))) || (state.Has(player, Thing.MagicMirror) && BasicRoutes(state)));
        else if (bombshopEntrance.Name == "Kings Grave")
            AddRule(world.Entrance("Pyramid Fairy"), state => (CanLiftHeavyRocks(state) && state.Has(player, Thing.MagicMirror))
                || ((CanLiftHeavyRocks(state) || state.Has(player, Thing.ActivatedFlute) || (ReachesRegion(state, "West Dark World")
                && state.Has(player, Thing.MoonPearl) && state.Has(player, Thing.MagicMirror))) && BasicRoutes(state)));
        else if (bombshopEntrance.Name == "Waterfall of Wishing")
            AddRule(world.Entrance("Pyramid Fairy"), state => (state.Has(player, Thing.Flippers) || state.Has(player, Thing.ActivatedFlute))
                && (BasicRoutes(state) || state.Has(player, Thing.MagicMirror)));
    }

    private void SetInvertedBigBombRules()
    {
        var bombshopEntrance = world.Region("Inverted Big Bomb Shop").Entrances[0];
        List<string> normalLWEntrances = ["Blinds Hideout", "Bonk Fairy (Light)", "Lake Hylia Fairy", "Light Hype Fairy", "Desert Fairy",
            "Chicken House", "Aginahs Cave", "Sahasrahlas Hut", "Cave Shop (Lake Hylia)", "Blacksmiths Hut", "Sick Kids House", "Lost Woods Gamble",
            "Fortune Teller (Light)", "Snitch Lady (East)", "Snitch Lady (West)", "Tavern (Front)", "Kakariko Shop", "Mini Moldorm Cave",
            "Long Fairy Cave", "Good Bee Cave", "20 Rupee Cave", "50 Rupee Cave", "Ice Rod Cave", "Bonk Rock Cave", "Library", "Potion Shop", "Dam",
            "Lumberjack House", "Lake Hylia Fortune Teller", "Eastern Palace", "Kakariko Gamble Game", "Kakariko Well Cave", "Bat Cave Cave",
            "Elder House (East)", "Elder House (West)", "North Fairy Cave", "Lost Woods Hideout Stump", "Lumberjack Tree Cave",
            "Two Brothers House (East)", "Sanctuary", "Hyrule Castle Entrance (South)", "Hyrule Castle Secret Entrance Stairs",
            "Hyrule Castle Entrance (West)", "Hyrule Castle Entrance (East)", "Inverted Ganons Tower", "Cave 45", "Checkerboard Cave",
            "Inverted Big Bomb Shop"];
        List<string> isolatedLWEntrances = ["Old Man Cave (East)", "Old Man House (Bottom)", "Old Man House (Top)", "Death Mountain Return Cave (East)",
            "Spectacle Rock Cave Peak", "Tower of Hera", "Death Mountain Return Cave (West)", "Paradox Cave (Top)", "Fairy Ascension Cave (Top)",
            "Spiral Cave", "Paradox Cave (Bottom)", "Paradox Cave (Middle)", "Hookshot Fairy", "Spiral Cave (Bottom)", "Mimic Cave",
            "Fairy Ascension Cave (Bottom)", "Desert Palace Entrance (West)", "Desert Palace Entrance (North)", "Desert Palace Entrance (South)"];
        List<string> easternDWEntrances = ["Palace of Darkness", "Palace of Darkness Hint", "Dark Lake Hylia Fairy", "East Dark World Hint"];
        List<string> northernDWEntrances = ["Brewery", "C-Shaped House", "Chest Game", "Dark World Hammer Peg Cave", "Inverted Dark Sanctuary",
            "Fortune Teller (Dark)", "Dark World Lumberjack Shop", "Thieves Town", "Skull Woods First Section Door",
            "Skull Woods Second Section Door (East)"];
        List<string> southernDWEntrances = ["Hype Cave", "Bonk Fairy (Dark)", "Archery Game", "Inverted Links House", "Dark Lake Hylia Shop",
            "Swamp Palace"];
        List<string> isolatedDWEntrances = ["Spike Cave", "Cave Shop (Dark Death Mountain)", "Dark Death Mountain Fairy",
            "Skull Woods Second Section Door (West)", "Skull Woods Final Section", "Turtle Rock", "Dark Death Mountain Ledge (West)",
            "Dark Death Mountain Ledge (East)", "Bumper Cave (Top)", "Superbunny Cave (Top)", "Superbunny Cave (Bottom)", "Hookshot Cave",
            "Turtle Rock Isolated Ledge Entrance", "Hookshot Cave Back Entrance", "Inverted Agahnims Tower"];
        List<string> lwWalkableEntrances = ["Dark Lake Hylia Ledge Fairy", "Dark Lake Hylia Ledge Spike Cave", "Dark Lake Hylia Ledge Hint", "Mire Shed",
            "Dark Desert Hint", "Dark Desert Fairy", "Misery Mire", "Red Shield Shop"];
        List<string> lwBushEntrances = ["Bush Covered House", "Light World Bomb Hut", "Graveyard Cave"];
        List<string> lwInaccessibleEntrances = ["Desert Palace Entrance (East)", "Spectacle Rock Cave", "Spectacle Rock Cave (Bottom)"];
        SetRule(world.Entrance("Pyramid Fairy"), state => ReachesRegion(state, "East Dark World") && ReachesRegion(state, "Inverted Big Bomb Shop")
            && state.Has(player, Thing.Crystal5) && state.Has(player, Thing.Crystal6));
        if (easternDWEntrances.Contains(bombshopEntrance.Name))
        {
            // (one walks to the pyramid from there: nothing more is asked)
        }
        else if (normalLWEntrances.Contains(bombshopEntrance.Name))
            AddRule(world.Entrance("Pyramid Fairy"), state => state.Has(player, Thing.MagicMirror));
        else if (isolatedLWEntrances.Contains(bombshopEntrance.Name))
            AddRule(world.Entrance("Pyramid Fairy"), state => state.Has(player, Thing.ActivatedFlute) && state.Has(player, Thing.MagicMirror));
        else if (northernDWEntrances.Contains(bombshopEntrance.Name))
            AddRule(world.Entrance("Pyramid Fairy"), state => state.Has(player, Thing.ActivatedFlute)
                || (CanLiftHeavyRocks(state) && state.Has(player, Thing.Hammer)) || (state.Has(player, Thing.MagicMirror)
                && ReachesRegion(state, "Light World")));
        else if (southernDWEntrances.Contains(bombshopEntrance.Name))
            AddRule(world.Entrance("Pyramid Fairy"), state => state.Has(player, Thing.Hammer) || state.Has(player, Thing.ActivatedFlute)
                || (state.Has(player, Thing.MagicMirror) && ReachesRegion(state, "Light World")));
        else if (isolatedDWEntrances.Contains(bombshopEntrance.Name))
            AddRule(world.Entrance("Pyramid Fairy"), state => state.Has(player, Thing.ActivatedFlute));
        else if (lwWalkableEntrances.Contains(bombshopEntrance.Name))
            AddRule(world.Entrance("Pyramid Fairy"), state => state.Has(player, Thing.ActivatedFlute)
                || (state.Has(player, Thing.MagicMirror) && ReachesRegion(state, "Light World")));
        else if (lwBushEntrances.Contains(bombshopEntrance.Name))
            AddRule(world.Entrance("Pyramid Fairy"), state => state.Has(player, Thing.MagicMirror)
                && (state.Has(player, Thing.ActivatedFlute) || state.Has(player, Thing.MoonPearl)
                || (CanLiftHeavyRocks(state) && state.Has(player, Thing.Hammer))));
        else if (bombshopEntrance.Name == "Village of Outcasts Shop")
            AddRule(world.Entrance("Pyramid Fairy"), state => state.Has(player, Thing.ActivatedFlute)
                || (CanLiftHeavyRocks(state) && state.Has(player, Thing.Hammer)) || (state.Has(player, Thing.MagicMirror)
                && ReachesRegion(state, "Light World") && (state.Has(player, Thing.MoonPearl) || state.Has(player, Thing.Hammer))));
        else if (bombshopEntrance.Name == "Bumper Cave (Bottom)")
            AddRule(world.Entrance("Pyramid Fairy"), state => state.Has(player, Thing.ActivatedFlute)
                || (CanLiftHeavyRocks(state) && state.Has(player, Thing.Hammer)) || (state.Has(player, Thing.MagicMirror) && CanLiftRocks(state)
                && ReachesRegion(state, "Light World")));
        else if (bombshopEntrance.Name == "Old Man Cave (West)")
            AddRule(world.Entrance("Pyramid Fairy"), state => state.Has(player, Thing.MagicMirror)
                && ((CanLiftHeavyRocks(state) && state.Has(player, Thing.Hammer)) || (CanLiftRocks(state) && state.Has(player, Thing.MoonPearl))
                || state.Has(player, Thing.ActivatedFlute)));
        else if (bombshopEntrance.Name == "Dark World Potion Shop")
            AddRule(world.Entrance("Pyramid Fairy"), state => state.Has(player, Thing.ActivatedFlute) || state.Has(player, Thing.Hammer)
                || CanLiftRocks(state));
        else if (bombshopEntrance.Name == "Kings Grave")
            AddRule(world.Entrance("Pyramid Fairy"), state => (state.Has(player, Thing.ActivatedFlute) || CanLiftHeavyRocks(state))
                && state.Has(player, Thing.MagicMirror));
        else if (bombshopEntrance.Name == "Waterfall of Wishing")
            AddRule(world.Entrance("Pyramid Fairy"), state => state.Has(player, Thing.Flippers) && state.Has(player, Thing.MoonPearl)
                && state.Has(player, Thing.MagicMirror));
        else if (bombshopEntrance.Name == "Ice Palace")
            AddRule(world.Entrance("Pyramid Fairy"), state => state.Has(player, Thing.Flippers) || state.Has(player, Thing.ActivatedFlute));
        else if (bombshopEntrance.Name == "Capacity Upgrade")
            AddRule(world.Entrance("Pyramid Fairy"), state => (state.Has(player, Thing.Flippers) || state.Has(player, Thing.ActivatedFlute))
                && state.Has(player, Thing.MagicMirror));
        else if (bombshopEntrance.Name == "Two Brothers House (West)")
            AddRule(world.Entrance("Pyramid Fairy"), state => (state.Has(player, Thing.ActivatedFlute) || state.Has(player, Thing.Hammer)
                || state.Has(player, Thing.BeatAgahnim1)) && state.Has(player, Thing.MagicMirror));
        else if (world.Guess != Guess.None)
        {
            // (the tracker does not know the way back: nothing more is asked)
        }
        else if (lwInaccessibleEntrances.Contains(bombshopEntrance.Name))
            throw new Gen.FillException("there is no way back from the bomb shop to the pyramid");
        else if (bombshopEntrance.Name == "Pyramid Fairy")
            SetRule(world.Entrance("Pyramid Fairy"), state => false);
        else
            throw new Gen.FillException("there is no way back from the bomb shop to the pyramid");
    }
}
