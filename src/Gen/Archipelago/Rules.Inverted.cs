// From Archipelago (worlds/alttp), MIT License, Copyright (c) 2017 LLCoolDave, 2025 Berserker66, 2022 CaitSith2, 2021 LegendaryLinux.
namespace Randomizer.Archipelago;

internal sealed partial class Rules
{
    private void InvertedRules()
    {
        SetRule(world.Entrance("Castle Ledge S&Q"), state => state.Has(player, Thing.MagicMirror) && state.Has(player, Thing.BeatAgahnim1));
        SetRule(world.Location("Maze Race"), state => state.Has(player, Thing.MoonPearl));
        SetRule(world.Entrance("Mini Moldorm Cave"), state => state.Has(player, Thing.MoonPearl) && CanUseBombs(state));
        SetRule(world.Entrance("Ice Rod Cave"), state => state.Has(player, Thing.MoonPearl) && CanUseBombs(state));
        SetRule(world.Entrance("Light Hype Fairy"), state => state.Has(player, Thing.MoonPearl) && CanUseBombs(state));
        SetRule(world.Entrance("Potion Shop Pier"), state => state.Has(player, Thing.Flippers) && state.Has(player, Thing.MoonPearl));
        SetRule(world.Entrance("Light World Pier"), state => state.Has(player, Thing.Flippers) && state.Has(player, Thing.MoonPearl));
        SetRule(world.Entrance("Kings Grave"), state => state.Has(player, Thing.PegasusBoots) && state.Has(player, Thing.MoonPearl));
        SetRule(world.Entrance("Kings Grave Outer Rocks"), state => CanLiftHeavyRocks(state) && state.Has(player, Thing.MoonPearl));
        SetRule(world.Entrance("Kings Grave Inner Rocks"), state => CanLiftHeavyRocks(state) && state.Has(player, Thing.MoonPearl));
        SetRule(world.Entrance("Potion Shop Inner Bushes"), state => state.Has(player, Thing.MoonPearl));
        SetRule(world.Entrance("Potion Shop Outer Bushes"), state => state.Has(player, Thing.MoonPearl));
        SetRule(world.Entrance("Potion Shop Outer Rock"), state => CanLiftRocks(state) && state.Has(player, Thing.MoonPearl));
        SetRule(world.Entrance("Potion Shop Inner Rock"), state => CanLiftRocks(state) && state.Has(player, Thing.MoonPearl));
        SetRule(world.Entrance("Graveyard Cave Inner Bushes"), state => state.Has(player, Thing.MoonPearl));
        SetRule(world.Entrance("Graveyard Cave Outer Bushes"), state => state.Has(player, Thing.MoonPearl));
        SetRule(world.Entrance("Secret Passage Inner Bushes"), state => state.Has(player, Thing.MoonPearl));
        SetRule(world.Entrance("Secret Passage Outer Bushes"), state => state.Has(player, Thing.MoonPearl));
        SetRule(world.Entrance("Bonk Fairy (Light)"), state => state.Has(player, Thing.PegasusBoots) && state.Has(player, Thing.MoonPearl));
        SetRule(world.Entrance("Bat Cave Drop Ledge"), state => state.Has(player, Thing.Hammer) && state.Has(player, Thing.MoonPearl));
        SetRule(world.Entrance("Lumberjack Tree Tree"), state => state.Has(player, Thing.PegasusBoots) && state.Has(player, Thing.MoonPearl)
            && state.Has(player, Thing.BeatAgahnim1));
        SetRule(world.Entrance("Bonk Rock Cave"), state => state.Has(player, Thing.PegasusBoots) && state.Has(player, Thing.MoonPearl));
        SetRule(world.Entrance("Desert Palace Stairs"), state => state.Has(player, Thing.BookOfMudora));
        SetRule(world.Entrance("Sanctuary Grave"), state => CanLiftRocks(state) && state.Has(player, Thing.MoonPearl));
        SetRule(world.Entrance("20 Rupee Cave"), state => CanLiftRocks(state) && state.Has(player, Thing.MoonPearl));
        SetRule(world.Entrance("50 Rupee Cave"), state => CanLiftRocks(state) && state.Has(player, Thing.MoonPearl));
        SetRule(world.Entrance("Death Mountain Entrance Rock"), state => CanLiftRocks(state) && state.Has(player, Thing.MoonPearl));
        SetRule(world.Entrance("Bumper Cave Entrance Mirror Spot"), state => state.Has(player, Thing.MagicMirror));
        SetRule(world.Entrance("Lake Hylia Central Island Mirror Spot"), state => state.Has(player, Thing.MagicMirror));
        SetRule(world.Entrance("Dark Lake Hylia Central Island Teleporter"), state => CanLiftHeavyRocks(state));
        SetRule(world.Entrance("Dark Desert Teleporter"), state => state.Has(player, Thing.ActivatedFlute) && CanLiftHeavyRocks(state));
        SetRule(world.Entrance("East Dark World Teleporter"), state => state.Has(player, Thing.Hammer) && CanLiftRocks(state)
            && state.Has(player, Thing.MoonPearl));
        SetRule(world.Entrance("South Dark World Teleporter"), state => state.Has(player, Thing.Hammer) && CanLiftRocks(state)
            && state.Has(player, Thing.MoonPearl));
        SetRule(world.Entrance("West Dark World Teleporter"), state => ((state.Has(player, Thing.Hammer) && CanLiftRocks(state))
            || CanLiftHeavyRocks(state)) && state.Has(player, Thing.MoonPearl));
        SetRule(world.Location("Flute Spot"), state => state.Has(player, Thing.Shovel) && state.Has(player, Thing.MoonPearl));
        SetRule(world.Location("Zora's Ledge"), state => state.Has(player, Thing.Flippers) && state.Has(player, Thing.MoonPearl));
        SetRule(world.Entrance("Waterfall of Wishing Cave"), state => state.Has(player, Thing.Flippers) && state.Has(player, Thing.MoonPearl));
        SetRule(world.Entrance("Northeast Light World Return"), state => state.Has(player, Thing.Flippers) && state.Has(player, Thing.MoonPearl));
        SetRule(world.Location("Frog"), state => (CanLiftHeavyRocks(state) && (state.Has(player, Thing.MoonPearl)
            || state.Has(player, Thing.BeatAgahnim1))) || (ReachesRegion(state, "Light World") && state.Has(player, Thing.MagicMirror)));
        SetRule(world.Location("Missing Smith"), state => state.Has(player, Thing.GetFrog) && ReachesRegion(state, "Blacksmiths Hut"));
        SetRule(world.Location("Blacksmith"), state => state.Has(player, Thing.ReturnSmith));
        SetRule(world.Location("Magic Bat"), state => state.Has(player, Thing.MagicPowder) && state.Has(player, Thing.MoonPearl));
        SetRule(world.Location("Sick Kid"), state => HasBottle(state));
        SetRule(world.Location("Mushroom"), state => state.Has(player, Thing.MoonPearl));
        SetRule(world.Entrance("Bush Covered Lawn Mirror Spot"), state => state.Has(player, Thing.MagicMirror));
        SetRule(world.Entrance("Bush Covered Lawn Inner Bushes"), state => state.Has(player, Thing.MoonPearl));
        SetRule(world.Entrance("Bush Covered Lawn Outer Bushes"), state => state.Has(player, Thing.MoonPearl));
        SetRule(world.Entrance("Bomb Hut Inner Bushes"), state => state.Has(player, Thing.MoonPearl));
        SetRule(world.Entrance("Bomb Hut Outer Bushes"), state => state.Has(player, Thing.MoonPearl));
        SetRule(world.Entrance("Light World Bomb Hut"), state => state.Has(player, Thing.MoonPearl) && CanUseBombs(state));
        SetRule(world.Entrance("North Fairy Cave Drop"), state => state.Has(player, Thing.MoonPearl));
        SetRule(world.Entrance("Lost Woods Hideout Drop"), state => state.Has(player, Thing.MoonPearl));
        SetRule(world.Location("Potion Shop"), state => state.Has(player, Thing.Mushroom) && ReachesRegion(state, "Potion Shop Area"));
        SetRule(world.Entrance("Desert Palace Entrance (North) Rocks"), state => CanLiftRocks(state) && state.Has(player, Thing.MoonPearl));
        SetRule(world.Entrance("Desert Ledge Return Rocks"), state => CanLiftRocks(state) && state.Has(player, Thing.MoonPearl));
        SetRule(world.Entrance("Checkerboard Cave"), state => CanLiftRocks(state) && state.Has(player, Thing.MoonPearl));
        SetRule(world.Entrance("Hyrule Castle Secret Entrance Drop"), state => state.Has(player, Thing.MoonPearl));
        SetRule(world.Entrance("Old Man Cave Exit (West)"), state => false);
        SetRule(world.Entrance("Broken Bridge (West)"), state => state.Has(player, Thing.Hookshot) && state.Has(player, Thing.MoonPearl));
        SetRule(world.Entrance("Broken Bridge (East)"), state => state.Has(player, Thing.Hookshot) && state.Has(player, Thing.MoonPearl));
        SetRule(world.Entrance("Dark Death Mountain Teleporter (East Bottom)"), state => CanLiftHeavyRocks(state));
        SetRule(world.Entrance("Fairy Ascension Rocks"), state => CanLiftHeavyRocks(state) && state.Has(player, Thing.MoonPearl));
        SetRule(world.Entrance("Paradox Cave Push Block Reverse"), state => state.Has(player, Thing.MagicMirror));
        SetRule(world.Entrance("Death Mountain (Top)"), state => state.Has(player, Thing.Hammer) && state.Has(player, Thing.MoonPearl));
        SetRule(world.Entrance("Dark Death Mountain Teleporter (East)"), state => CanLiftHeavyRocks(state) && state.Has(player, Thing.Hammer)
            && state.Has(player, Thing.MoonPearl));
        SetRule(world.Entrance("East Death Mountain (Top)"), state => state.Has(player, Thing.Hammer) && state.Has(player, Thing.MoonPearl));
        SetRule(world.Entrance("Catfish Entrance Rock"), state => CanLiftRocks(state));
        SetRule(world.Entrance("Northeast Dark World Broken Bridge Pass"), state => CanLiftRocks(state) || state.Has(player, Thing.Hammer)
            || state.Has(player, Thing.Flippers));
        SetRule(world.Entrance("East Dark World Broken Bridge Pass"), state => CanLiftRocks(state) || state.Has(player, Thing.Hammer));
        SetRule(world.Entrance("South Dark World Bridge"), state => state.Has(player, Thing.Hammer));
        SetRule(world.Entrance("Bonk Fairy (Dark)"), state => state.Has(player, Thing.PegasusBoots));
        SetRule(world.Entrance("West Dark World Gap"), state => state.Has(player, Thing.Hookshot));
        SetRule(world.Entrance("Dark Lake Hylia Drop (East)"), state => state.Has(player, Thing.Flippers));
        SetRule(world.Location("Bombos Tablet"), state => CanRetrieveTablet(state));
        SetRule(world.Entrance("Dark Lake Hylia Drop (South)"), state => state.Has(player, Thing.Flippers));
        SetRule(world.Entrance("Dark Lake Hylia Ledge Pier"), state => state.Has(player, Thing.Flippers));
        SetRule(world.Entrance("Dark Lake Hylia Ledge Spike Cave"), state => CanLiftRocks(state));
        SetRule(world.Entrance("Dark Lake Hylia Teleporter"), state => state.Has(player, Thing.Flippers));
        SetRule(world.Entrance("Dark Lake Hylia Shallows"), state => state.Has(player, Thing.Flippers));
        SetRule(world.Entrance("Village of Outcasts Heavy Rock"), state => CanLiftHeavyRocks(state));
        SetRule(world.Entrance("East Dark World Bridge"), state => state.Has(player, Thing.Hammer));
        SetRule(world.Entrance("Lake Hylia Central Island Mirror Spot"), state => state.Has(player, Thing.MagicMirror));
        SetRule(world.Entrance("East Dark World River Pier"), state => state.Has(player, Thing.Flippers));
        SetRule(world.Entrance("Bumper Cave Entrance Rock"), state => CanLiftRocks(state));
        SetRule(world.Entrance("Bumper Cave Ledge Mirror Spot"), state => state.Has(player, Thing.MagicMirror));
        SetRule(world.Entrance("Hammer Peg Area Mirror Spot"), state => state.Has(player, Thing.MagicMirror));
        SetRule(world.Entrance("Dark World Hammer Peg Cave"), state => state.Has(player, Thing.Hammer));
        SetRule(world.Entrance("Village of Outcasts Eastern Rocks"), state => CanLiftHeavyRocks(state));
        SetRule(world.Entrance("Peg Area Rocks"), state => CanLiftHeavyRocks(state));
        SetRule(world.Entrance("Village of Outcasts Pegs"), state => state.Has(player, Thing.Hammer));
        SetRule(world.Entrance("Grassy Lawn Pegs"), state => state.Has(player, Thing.Hammer));
        SetRule(world.Entrance("Bumper Cave Exit (Top)"), state => state.Has(player, Thing.Cape));
        SetRule(world.Entrance("Bumper Cave Exit (Bottom)"), state => state.Has(player, Thing.Cape) || state.Has(player, Thing.Hookshot));
        SetRule(world.Entrance("Hype Cave"), state => CanUseBombs(state));
        SetRule(world.Entrance("Brewery"), state => CanUseBombs(state));
        SetRule(world.Entrance("Dark Lake Hylia Ledge Fairy"), state => CanUseBombs(state));
        SetRule(world.Entrance("Skull Woods Final Section"), state => state.Has(player, Thing.FireRod));
        SetRule(world.Entrance("Misery Mire"), state => HasSword(state) && HasMiseryMireMedallion(state));
        SetRule(world.Entrance("Hookshot Cave"), state => CanLiftRocks(state));
        SetRule(world.Entrance("East Death Mountain Mirror Spot (Top)"), state => state.Has(player, Thing.MagicMirror));
        SetRule(world.Entrance("Death Mountain (Top) Mirror Spot"), state => state.Has(player, Thing.MagicMirror));
        SetRule(world.Entrance("East Death Mountain Mirror Spot (Bottom)"), state => state.Has(player, Thing.MagicMirror));
        SetRule(world.Entrance("Dark Death Mountain Ledge Mirror Spot (East)"), state => state.Has(player, Thing.MagicMirror));
        SetRule(world.Entrance("Dark Death Mountain Ledge Mirror Spot (West)"), state => state.Has(player, Thing.MagicMirror));
        SetRule(world.Entrance("Laser Bridge Mirror Spot"), state => state.Has(player, Thing.MagicMirror));
        SetRule(world.Entrance("Floating Island Mirror Spot"), state => state.Has(player, Thing.MagicMirror));
        SetRule(world.Entrance("Turtle Rock"), state => HasSword(state) && HasTurtleRockMedallion(state) && ReachesRegion(state, "Turtle Rock (Top)"));
        SetRule(world.Entrance("Post Aga Teleporter"), state => state.Has(player, Thing.BeatAgahnim1));
        SetRule(world.Entrance("Mire Mirror Spot"), state => state.Has(player, Thing.MagicMirror));
        SetRule(world.Entrance("Desert Palace Stairs Mirror Spot"), state => state.Has(player, Thing.MagicMirror));
        SetRule(world.Entrance("Death Mountain Mirror Spot"), state => state.Has(player, Thing.MagicMirror));
        SetRule(world.Entrance("East Dark World Mirror Spot"), state => state.Has(player, Thing.MagicMirror));
        SetRule(world.Entrance("West Dark World Mirror Spot"), state => state.Has(player, Thing.MagicMirror));
        SetRule(world.Entrance("South Dark World Mirror Spot"), state => state.Has(player, Thing.MagicMirror));
        SetRule(world.Entrance("Catfish Mirror Spot"), state => state.Has(player, Thing.MagicMirror));
        SetRule(world.Entrance("Potion Shop Mirror Spot"), state => state.Has(player, Thing.MagicMirror));
        SetRule(world.Entrance("Shopping Mall Mirror Spot"), state => state.Has(player, Thing.MagicMirror));
        SetRule(world.Entrance("Maze Race Mirror Spot"), state => state.Has(player, Thing.MagicMirror));
        SetRule(world.Entrance("Desert Palace North Mirror Spot"), state => state.Has(player, Thing.MagicMirror));
        SetRule(world.Entrance("Death Mountain (Top) Mirror Spot"), state => state.Has(player, Thing.MagicMirror));
        SetRule(world.Entrance("Graveyard Cave Mirror Spot"), state => state.Has(player, Thing.MagicMirror));
        SetRule(world.Entrance("Bomb Hut Mirror Spot"), state => state.Has(player, Thing.MagicMirror));
        SetRule(world.Entrance("Skull Woods Mirror Spot"), state => state.Has(player, Thing.MagicMirror));
        SetRule(world.Entrance("DDM Flute"), state => state.Has(player, Thing.ActivatedFlute));
        SetRule(world.Entrance("NEDW Flute"), state => state.Has(player, Thing.ActivatedFlute));
        SetRule(world.Entrance("WDW Flute"), state => state.Has(player, Thing.ActivatedFlute));
        SetRule(world.Entrance("SDW Flute"), state => state.Has(player, Thing.ActivatedFlute));
        SetRule(world.Entrance("EDW Flute"), state => state.Has(player, Thing.ActivatedFlute));
        SetRule(world.Entrance("DLHL Flute"), state => state.Has(player, Thing.ActivatedFlute));
        SetRule(world.Entrance("DD Flute"), state => state.Has(player, Thing.ActivatedFlute));
        SetRule(world.Entrance("EDDM Flute"), state => state.Has(player, Thing.ActivatedFlute));
        SetRule(world.Entrance("Dark Grassy Lawn Flute"), state => state.Has(player, Thing.ActivatedFlute));
        SetRule(world.Entrance("Hammer Peg Area Flute"), state => state.Has(player, Thing.ActivatedFlute));
        SetRule(world.Entrance("Inverted Pyramid Hole"), state => state.Has(player, Thing.BeatAgahnim2) || Options.OpenPyramid != "closed");
        if (Options.Swordless)
            SwordlessRules();
    }
}
