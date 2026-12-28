// From the generator of alttpr.com (sporchia/alttp_vt_randomizer), MIT License, Copyright (c) 2016 sporchia.
namespace Randomizer.Alttpr.Standard;

internal class GanonsTower : Region
{
    public GanonsTower(World world) : base(world)
    {
        Name = "Ganons Tower";
        MusicAddresses = [0x155C9];
        Own(Id.BigKey, Id.BigKeyA2, Id.Compass, Id.CompassA2, Id.Key, Id.KeyA2, Id.Map, Id.MapA2);
        Boss = World.Bosses["Agahnim2"];
        BossTop = World.Bosses["Moldorm"];
        BossMiddle = World.Bosses["Lanmolas"];
        BossBottom = World.Bosses["Armos Knights"];

        Locations = new Places
        {
            new Location(Spot.Dash, "Ganon's Tower - Bob's Torch", this, 0x180161),
            new Location(Spot.Chest, "Ganon's Tower - DMs Room - Top Left", this, 0xEAB8),
            new Location(Spot.Chest, "Ganon's Tower - DMs Room - Top Right", this, 0xEABB),
            new Location(Spot.Chest, "Ganon's Tower - DMs Room - Bottom Left", this, 0xEABE),
            new Location(Spot.Chest, "Ganon's Tower - DMs Room - Bottom Right", this, 0xEAC1),
            new Location(Spot.Chest, "Ganon's Tower - Randomizer Room - Top Left", this, 0xEAC4),
            new Location(Spot.Chest, "Ganon's Tower - Randomizer Room - Top Right", this, 0xEAC7),
            new Location(Spot.Chest, "Ganon's Tower - Randomizer Room - Bottom Left", this, 0xEACA),
            new Location(Spot.Chest, "Ganon's Tower - Randomizer Room - Bottom Right", this, 0xEACD),
            new Location(Spot.Chest, "Ganon's Tower - Firesnake Room", this, 0xEAD0),
            new Location(Spot.Chest, "Ganon's Tower - Map Chest", this, 0xEAD3),
            new Location(Spot.BigChest, "Ganon's Tower - Big Chest", this, 0xEAD6),
            new Location(Spot.Chest, "Ganon's Tower - Hope Room - Left", this, 0xEAD9),
            new Location(Spot.Chest, "Ganon's Tower - Hope Room - Right", this, 0xEADC),
            new Location(Spot.Chest, "Ganon's Tower - Bob's Chest", this, 0xEADF),
            new Location(Spot.Chest, "Ganon's Tower - Tile Room", this, 0xEAE2),
            new Location(Spot.Chest, "Ganon's Tower - Compass Room - Top Left", this, 0xEAE5),
            new Location(Spot.Chest, "Ganon's Tower - Compass Room - Top Right", this, 0xEAE8),
            new Location(Spot.Chest, "Ganon's Tower - Compass Room - Bottom Left", this, 0xEAEB),
            new Location(Spot.Chest, "Ganon's Tower - Compass Room - Bottom Right", this, 0xEAEE),
            new Location(Spot.Chest, "Ganon's Tower - Big Key Chest", this, 0xEAF1),
            new Location(Spot.Chest, "Ganon's Tower - Big Key Room - Left", this, 0xEAF4),
            new Location(Spot.Chest, "Ganon's Tower - Big Key Room - Right", this, 0xEAF7),
            new Location(Spot.Chest, "Ganon's Tower - Mini Helmasaur Room - Left", this, 0xEAFD),
            new Location(Spot.Chest, "Ganon's Tower - Mini Helmasaur Room - Right", this, 0xEB00),
            new Location(Spot.Chest, "Ganon's Tower - Pre-Moldorm Chest", this, 0xEB03),
            new Location(Spot.Chest, "Ganon's Tower - Moldorm Chest", this, 0xEB06),
            new Location(Spot.PrizeEvent, "Agahnim 2", this),
        };
        PrizeLocation = Locations["Agahnim 2"];
        PrizeLocation.SetItem(World.Item(Id.DefeatAgahnim2));
    }

    // (few bosses fit on its upper floors)
    public override bool CanPlaceBoss(string boss, string level = "top") => base.CanPlaceBoss(boss, level) && level switch
    {
        "top" => boss is not ("Armos Knights" or "Arrghus" or "Blind" or "Lanmolas" or "Trinexx"),
        "middle" => boss != "Blind",
        _ => true,
    };

    public override void Initialize()
    {
        Locations["Ganon's Tower - Bob's Torch"].SetRequirements((locations, items) => items.Has(Id.PegasusBoots));

        Locations["Ganon's Tower - DMs Room - Top Left"].SetRequirements((locations, items) => items.Has(Id.Hammer) && items.Has(Id.Hookshot));

        Locations["Ganon's Tower - DMs Room - Top Right"].SetRequirements((locations, items) => items.Has(Id.Hammer) && items.Has(Id.Hookshot));

        Locations["Ganon's Tower - DMs Room - Bottom Left"].SetRequirements((locations, items) => items.Has(Id.Hammer) && items.Has(Id.Hookshot));

        Locations["Ganon's Tower - DMs Room - Bottom Right"].SetRequirements((locations, items) => items.Has(Id.Hammer) && items.Has(Id.Hookshot));

        Locations["Ganon's Tower - Randomizer Room - Top Left"].SetRequirements((locations, items) => items.Has(Id.Hammer) && items.Has(Id.Hookshot)
                && ((locations.ItemInLocations(World.Item(Id.BigKeyA2), [
                    "Ganon's Tower - Randomizer Room - Top Right",
                    "Ganon's Tower - Randomizer Room - Bottom Left",
                    "Ganon's Tower - Randomizer Room - Bottom Right",
                ]) && items.Has(Id.KeyA2, 3))
                    || items.Has(Id.KeyA2, 4)));

        Locations["Ganon's Tower - Randomizer Room - Top Right"].SetRequirements((locations, items) => items.Has(Id.Hammer) && items.Has(Id.Hookshot)
                && ((locations.ItemInLocations(World.Item(Id.BigKeyA2), [
                    "Ganon's Tower - Randomizer Room - Top Left",
                    "Ganon's Tower - Randomizer Room - Bottom Left",
                    "Ganon's Tower - Randomizer Room - Bottom Right",
                ]) && items.Has(Id.KeyA2, 3))
                    || items.Has(Id.KeyA2, 4)));

        Locations["Ganon's Tower - Randomizer Room - Bottom Left"].SetRequirements((locations, items) => items.Has(Id.Hammer) && items.Has(Id.Hookshot)
                && ((locations.ItemInLocations(World.Item(Id.BigKeyA2), [
                    "Ganon's Tower - Randomizer Room - Top Right",
                    "Ganon's Tower - Randomizer Room - Top Left",
                    "Ganon's Tower - Randomizer Room - Bottom Right",
                ]) && items.Has(Id.KeyA2, 3))
                    || items.Has(Id.KeyA2, 4)));

        Locations["Ganon's Tower - Randomizer Room - Bottom Right"].SetRequirements((locations, items) => items.Has(Id.Hammer) && items.Has(Id.Hookshot)
                && ((locations.ItemInLocations(World.Item(Id.BigKeyA2), [
                    "Ganon's Tower - Randomizer Room - Top Right",
                    "Ganon's Tower - Randomizer Room - Top Left",
                    "Ganon's Tower - Randomizer Room - Bottom Left",
                ]) && items.Has(Id.KeyA2, 3))
                    || items.Has(Id.KeyA2, 4)));

        Locations["Ganon's Tower - Firesnake Room"].SetRequirements((locations, items) => items.Has(Id.Hammer) && items.Has(Id.Hookshot)
                && (((locations.ItemInLocations(World.Item(Id.BigKeyA2), [
                    "Ganon's Tower - Randomizer Room - Top Right",
                    "Ganon's Tower - Randomizer Room - Top Left",
                    "Ganon's Tower - Randomizer Room - Bottom Left",
                    "Ganon's Tower - Randomizer Room - Bottom Right",
                ]) || locations["Ganon's Tower - Firesnake Room"].HasItem(World.Item(Id.KeyA2))) && items.Has(Id.KeyA2, 2))
                    || items.Has(Id.KeyA2, 3)));

        Locations["Ganon's Tower - Map Chest"].SetRequirements((locations, items) => items.Has(Id.Hammer) && (items.Has(Id.Hookshot) || (World.Text("itemPlacement") != "basic" && items.Has(Id.PegasusBoots)))
                && (locations["Ganon's Tower - Map Chest"].HasItem(World.Item(Id.BigKeyA2)) || locations["Ganon's Tower - Map Chest"].HasItem(World.Item(Id.KeyA2))
                    ? items.Has(Id.KeyA2, 3) : items.Has(Id.KeyA2, 4)))
            .SetAlwaysAllow((item, items) => World.Text("accessibility") != "locations" && item == World.Item(Id.KeyA2) && items.Has(Id.KeyA2, 3))
            .SetFillRules((item, locations, items) => World.Text("accessibility") != "locations" || item != World.Item(Id.KeyA2));

        Locations["Ganon's Tower - Big Chest"].SetRequirements((locations, items) => items.Has(Id.BigKeyA2) && items.Has(Id.KeyA2, 3)
                && ((items.Has(Id.Hammer) && items.Has(Id.Hookshot)) || (items.Has(Id.FireRod) && items.Has(Id.CaneOfSomaria))))
            .SetFillRules((item, locations, items) => item != World.Item(Id.BigKeyA2));

        Locations["Ganon's Tower - Bob's Chest"].SetRequirements((locations, items) => ((items.Has(Id.Hammer) && items.Has(Id.Hookshot))
                || (items.Has(Id.FireRod) && items.Has(Id.CaneOfSomaria)))
                && items.Has(Id.KeyA2, 3)
                && (World.Text("itemPlacement") != "basic" || (items.Has(Id.FireRod) || (items.Has(Id.Ether) && items.HasSword(1)))));

        Locations["Ganon's Tower - Tile Room"].SetRequirements((locations, items) => items.Has(Id.CaneOfSomaria));

        Locations["Ganon's Tower - Compass Room - Top Left"].SetRequirements((locations, items) => items.Has(Id.FireRod) && items.Has(Id.CaneOfSomaria)
                && ((locations.ItemInLocations(World.Item(Id.BigKeyA2), [
                    "Ganon's Tower - Compass Room - Top Right",
                    "Ganon's Tower - Compass Room - Bottom Left",
                    "Ganon's Tower - Compass Room - Bottom Right",
                ]) && items.Has(Id.KeyA2, 3))
                    || items.Has(Id.KeyA2, 4)));

        Locations["Ganon's Tower - Compass Room - Top Right"].SetRequirements((locations, items) => items.Has(Id.FireRod) && items.Has(Id.CaneOfSomaria)
                && ((locations.ItemInLocations(World.Item(Id.BigKeyA2), [
                    "Ganon's Tower - Compass Room - Top Left",
                    "Ganon's Tower - Compass Room - Bottom Left",
                    "Ganon's Tower - Compass Room - Bottom Right",
                ]) && items.Has(Id.KeyA2, 3))
                    || items.Has(Id.KeyA2, 4)));

        Locations["Ganon's Tower - Compass Room - Bottom Left"].SetRequirements((locations, items) => items.Has(Id.FireRod) && items.Has(Id.CaneOfSomaria)
                && ((locations.ItemInLocations(World.Item(Id.BigKeyA2), [
                    "Ganon's Tower - Compass Room - Top Right",
                    "Ganon's Tower - Compass Room - Top Left",
                    "Ganon's Tower - Compass Room - Bottom Right",
                ]) && items.Has(Id.KeyA2, 3))
                    || items.Has(Id.KeyA2, 4)));

        Locations["Ganon's Tower - Compass Room - Bottom Right"].SetRequirements((locations, items) => items.Has(Id.FireRod) && items.Has(Id.CaneOfSomaria)
                && ((locations.ItemInLocations(World.Item(Id.BigKeyA2), [
                    "Ganon's Tower - Compass Room - Top Right",
                    "Ganon's Tower - Compass Room - Top Left",
                    "Ganon's Tower - Compass Room - Bottom Left",
                ]) && items.Has(Id.KeyA2, 3))
                    || items.Has(Id.KeyA2, 4)));

        Locations["Ganon's Tower - Big Key Chest"].SetRequirements((locations, items) => ((items.Has(Id.Hammer) && items.Has(Id.Hookshot))
                || (items.Has(Id.FireRod) && items.Has(Id.CaneOfSomaria)))
                && items.Has(Id.KeyA2, 3)
                && BossBottom.CanBeat(items, locations));

        Locations["Ganon's Tower - Big Key Room - Left"].SetRequirements((locations, items) => ((items.Has(Id.Hammer) && items.Has(Id.Hookshot))
                || (items.Has(Id.FireRod) && items.Has(Id.CaneOfSomaria)))
                && items.Has(Id.KeyA2, 3)
                && BossBottom.CanBeat(items, locations));

        Locations["Ganon's Tower - Big Key Room - Right"].SetRequirements((locations, items) => ((items.Has(Id.Hammer) && items.Has(Id.Hookshot))
                || (items.Has(Id.FireRod) && items.Has(Id.CaneOfSomaria)))
                && items.Has(Id.KeyA2, 3)
                && BossBottom.CanBeat(items, locations));

        Locations["Ganon's Tower - Mini Helmasaur Room - Left"].SetRequirements((locations, items) => items.CanShootArrows(World) && items.CanLightTorches()
                && items.Has(Id.BigKeyA2) && items.Has(Id.KeyA2, 3)
                && BossMiddle.CanBeat(items, locations))
            .SetFillRules((item, locations, items) => item != World.Item(Id.BigKeyA2));

        Locations["Ganon's Tower - Mini Helmasaur Room - Right"].SetRequirements((locations, items) => items.CanShootArrows(World) && items.CanLightTorches()
                && items.Has(Id.BigKeyA2) && items.Has(Id.KeyA2, 3)
                && BossMiddle.CanBeat(items, locations))
            .SetFillRules((item, locations, items) => item != World.Item(Id.BigKeyA2));

        Locations["Ganon's Tower - Pre-Moldorm Chest"].SetRequirements((locations, items) => items.CanShootArrows(World) && items.CanLightTorches()
                && items.Has(Id.BigKeyA2) && items.Has(Id.KeyA2, 3)
                && BossMiddle.CanBeat(items, locations))
            .SetFillRules((item, locations, items) => item != World.Item(Id.BigKeyA2));

        Locations["Ganon's Tower - Moldorm Chest"].SetRequirements((locations, items) => items.Has(Id.Hookshot)
                && items.CanShootArrows(World) && items.CanLightTorches()
                && items.Has(Id.BigKeyA2) && items.Has(Id.KeyA2, 4)
                && BossMiddle.CanBeat(items, locations)
                && BossTop.CanBeat(items, locations))
            .SetFillRules((item, locations, items) => item != World.Item(Id.KeyA2) && item != World.Item(Id.BigKeyA2));

        Completing = (locations, items) => CanEnter(locations, items)
                && Locations["Ganon's Tower - Moldorm Chest"].CanAccess(items)
                && Boss.CanBeat(items, locations);

        PrizeLocation.SetRequirements(Completing);

        Entering = (locations, items) => items.Has(Id.RescueZelda)
                && (World.Text("itemPlacement") != "basic"
                    || ((World.Text("mode.weapons") == "swordless" || items.HasSword(2)) && items.HasHealth(12) && (items.HasBottle(2) || items.HasArmor())))
                && (((items.Has(Id.MoonPearl) || (World.On("canOWYBA") && items.HasABottle()))
                    && ((((items.One(Id.Crystal1)
                        + items.One(Id.Crystal2)
                        + items.One(Id.Crystal3)
                        + items.One(Id.Crystal4)
                        + items.One(Id.Crystal5)
                        + items.One(Id.Crystal6)
                        + items.One(Id.Crystal7)) >= World.Number("crystals.tower", 7))
                        && World.GetRegion("East Dark World Death Mountain").CanEnter(locations, items))
                        || (((World.On("canBootsClip") && items.Has(Id.PegasusBoots))
                            || (World.On("canSuperSpeed") && items.Has(Id.PegasusBoots)
                                && items.Has(Id.Hookshot)))
                            && World.GetRegion("West Dark World Death Mountain").CanEnter(locations, items))))
                    || (World.On("canOneFrameClipOW")
                        && (World.On("canDungeonRevive") || items.Has(Id.MoonPearl)
                            || (World.On("canOWYBA") && items.HasABottle()))));
    }
}
