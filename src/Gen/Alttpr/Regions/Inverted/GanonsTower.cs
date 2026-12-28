// From the generator of alttpr.com (sporchia/alttp_vt_randomizer), MIT License, Copyright (c) 2016 sporchia.
namespace Randomizer.Alttpr.Inverted;

internal class GanonsTower : Standard.GanonsTower
{
    public GanonsTower(World world) : base(world) { }

    public override void Initialize()
    {
        base.Initialize();

        Locations["Ganon's Tower - DMs Room - Top Left"].SetRequirements((locations, items) => items.Has(Id.Hammer)
                && items.Has(Id.Hookshot)
                && (items.Has(Id.MoonPearl) || World.On("canDungeonRevive")
                    || (
                        (World.On("canOneFrameClipOW")
                            || (World.On("canBootsClip")
                                && items.Has(Id.PegasusBoots))) && (
                            (World.On("canBunnyRevive")
                                && items.CanBunnyRevive(World)) || (World.On("canOWYBA")
                                && items.HasABottle())))));

        Locations["Ganon's Tower - DMs Room - Top Right"].SetRequirements((locations, items) => items.Has(Id.Hammer)
                && items.Has(Id.Hookshot)
                && (items.Has(Id.MoonPearl) || World.On("canDungeonRevive")
                    || (
                        (World.On("canOneFrameClipOW")
                            || (World.On("canBootsClip")
                                && items.Has(Id.PegasusBoots))) && (
                            (World.On("canBunnyRevive")
                                && items.CanBunnyRevive(World)) || (World.On("canOWYBA")
                                && items.HasABottle())))));

        Locations["Ganon's Tower - DMs Room - Bottom Left"].SetRequirements((locations, items) => items.Has(Id.Hammer)
                && items.Has(Id.Hookshot)
                && (items.Has(Id.MoonPearl) || World.On("canDungeonRevive")
                    || (
                        (World.On("canOneFrameClipOW")
                            || (World.On("canBootsClip")
                                && items.Has(Id.PegasusBoots))) && (
                            (World.On("canBunnyRevive")
                                && items.CanBunnyRevive(World)) || (World.On("canOWYBA")
                                && items.HasABottle())))));

        Locations["Ganon's Tower - DMs Room - Bottom Right"].SetRequirements((locations, items) => items.Has(Id.Hammer)
                && items.Has(Id.Hookshot)
                && (items.Has(Id.MoonPearl) || World.On("canDungeonRevive")
                    || (
                        (World.On("canOneFrameClipOW")
                            || (World.On("canBootsClip")
                                && items.Has(Id.PegasusBoots))) && (
                            (World.On("canBunnyRevive")
                                && items.CanBunnyRevive(World)) || (World.On("canOWYBA")
                                && items.HasABottle())))));

        Locations["Ganon's Tower - Randomizer Room - Top Left"].SetRequirements((locations, items) => items.Has(Id.Hammer)
                && items.Has(Id.Hookshot)
                && (
                    (locations.ItemInLocations(World.Item(Id.BigKeyA2), [
                        "Ganon's Tower - Randomizer Room - Top Right",
                        "Ganon's Tower - Randomizer Room - Bottom Left",
                        "Ganon's Tower - Randomizer Room - Bottom Right",
                    ])
                        && items.Has(Id.KeyA2, 3)) ||
                    items.Has(Id.KeyA2, 4)) && (items.Has(Id.MoonPearl)
                    || World.On("canDungeonRevive")
                    || (
                        (World.On("canOneFrameClipOW")
                            || (World.On("canBootsClip")
                                && items.Has(Id.PegasusBoots))) && (
                            (World.On("canBunnyRevive")
                                && items.CanBunnyRevive(World)) || (World.On("canOWYBA")
                                && items.HasABottle())))));

        Locations["Ganon's Tower - Randomizer Room - Top Right"].SetRequirements((locations, items) => items.Has(Id.Hammer)
                && items.Has(Id.Hookshot)
                && (
                    (locations.ItemInLocations(World.Item(Id.BigKeyA2), [
                        "Ganon's Tower - Randomizer Room - Top Left",
                        "Ganon's Tower - Randomizer Room - Bottom Left",
                        "Ganon's Tower - Randomizer Room - Bottom Right",
                    ])
                        && items.Has(Id.KeyA2, 3)) ||
                    items.Has(Id.KeyA2, 4)) && (items.Has(Id.MoonPearl)
                    || World.On("canDungeonRevive")
                    || (
                        (World.On("canOneFrameClipOW")
                            || (World.On("canBootsClip")
                                && items.Has(Id.PegasusBoots))) && (
                            (World.On("canBunnyRevive")
                                && items.CanBunnyRevive(World)) || (World.On("canOWYBA")
                                && items.HasABottle())))));

        Locations["Ganon's Tower - Randomizer Room - Bottom Left"].SetRequirements((locations, items) => items.Has(Id.Hammer)
                && items.Has(Id.Hookshot)
                && (
                    (locations.ItemInLocations(World.Item(Id.BigKeyA2), [
                        "Ganon's Tower - Randomizer Room - Top Right",
                        "Ganon's Tower - Randomizer Room - Top Left",
                        "Ganon's Tower - Randomizer Room - Bottom Right",
                    ])
                        && items.Has(Id.KeyA2, 3)) ||
                    items.Has(Id.KeyA2, 4)) && (items.Has(Id.MoonPearl)
                    || World.On("canDungeonRevive")
                    || (
                        (World.On("canOneFrameClipOW")
                            || (World.On("canBootsClip")
                                && items.Has(Id.PegasusBoots))) && (
                            (World.On("canBunnyRevive")
                                && items.CanBunnyRevive(World)) || (World.On("canOWYBA")
                                && items.HasABottle())))));

        Locations["Ganon's Tower - Randomizer Room - Bottom Right"].SetRequirements((locations, items) => items.Has(Id.Hammer)
                && items.Has(Id.Hookshot)
                && (
                    (locations.ItemInLocations(World.Item(Id.BigKeyA2), [
                        "Ganon's Tower - Randomizer Room - Top Right",
                        "Ganon's Tower - Randomizer Room - Top Left",
                        "Ganon's Tower - Randomizer Room - Bottom Left",
                    ])
                        && items.Has(Id.KeyA2, 3)) ||
                    items.Has(Id.KeyA2, 4)) && (items.Has(Id.MoonPearl)
                    || World.On("canDungeonRevive")
                    || (
                        (World.On("canOneFrameClipOW")
                            || (World.On("canBootsClip")
                                && items.Has(Id.PegasusBoots))) && (
                            (World.On("canBunnyRevive")
                                && items.CanBunnyRevive(World)) || (World.On("canOWYBA")
                                && items.HasABottle())))));

        Locations["Ganon's Tower - Firesnake Room"].SetRequirements((locations, items) => items.Has(Id.Hammer)
                && items.Has(Id.Hookshot)
                && (
                    ((locations.ItemInLocations(World.Item(Id.BigKeyA2), [
                        "Ganon's Tower - Randomizer Room - Top Right",
                        "Ganon's Tower - Randomizer Room - Top Left",
                        "Ganon's Tower - Randomizer Room - Bottom Left",
                        "Ganon's Tower - Randomizer Room - Bottom Right",
                    ])
                        ||
                        locations["Ganon's Tower - Firesnake Room"].HasItem(World.Item(Id.KeyA2))) &&
                        items.Has(Id.KeyA2, 2)) || items.Has(Id.KeyA2, 3)) && (items.Has(Id.MoonPearl)
                        || World.On("canDungeonRevive")
                    || (
                        (World.On("canOneFrameClipOW")
                            || (World.On("canBootsClip")
                                && items.Has(Id.PegasusBoots))) && (
                            (World.On("canBunnyRevive")
                                && items.CanBunnyRevive(World)) || (World.On("canOWYBA")
                                && items.HasABottle())))));

        Locations["Ganon's Tower - Map Chest"].SetRequirements((locations, items) => items.Has(Id.Hammer)
                && (items.Has(Id.Hookshot)
                    || (World.Text("itemPlacement") != "basic"
                        && items.Has(Id.PegasusBoots))) && (locations["Ganon's Tower - Map Chest"].HasItem(World.Item(Id.BigKeyA2)) || locations["Ganon's Tower - Map Chest"].HasItem(World.Item(Id.KeyA2))
                    ? items.Has(Id.KeyA2, 3) : items.Has(Id.KeyA2, 4)) && (items.Has(Id.MoonPearl)
                    || World.On("canDungeonRevive")
                    || (
                        (World.On("canOneFrameClipOW")
                            || (World.On("canBootsClip")
                                && items.Has(Id.PegasusBoots))) && (
                            (World.On("canBunnyRevive")
                                && items.CanBunnyRevive(World)) || (World.On("canOWYBA")
                                && items.HasABottle())))))
            .SetAlwaysAllow((item, items) => World.Text("accessibility") != "locations"
                && item == World.Item(Id.KeyA2)
                && items.Has(Id.KeyA2, 3))
            .SetFillRules((item, locations, items) => World.Text("accessibility") != "locations"
                || item != World.Item(Id.KeyA2));

        Locations["Ganon's Tower - Big Chest"].SetRequirements((locations, items) => items.Has(Id.BigKeyA2)
                && items.Has(Id.KeyA2, 3)
                && (
                    (items.Has(Id.Hammer)
                        && items.Has(Id.Hookshot)) || (items.Has(Id.FireRod)
                        && items.Has(Id.CaneOfSomaria))) && (items.Has(Id.MoonPearl)
                    || World.On("canDungeonRevive")
                    || (
                        (World.On("canOneFrameClipOW")
                            || (World.On("canBootsClip")
                                && items.Has(Id.PegasusBoots))) && (
                            (World.On("canBunnyRevive")
                                && items.CanBunnyRevive(World)) || (World.On("canOWYBA")
                                && items.HasABottle())))))
            .SetFillRules((item, locations, items) => item != World.Item(Id.BigKeyA2));

        Locations["Ganon's Tower - Bob's Chest"].SetRequirements((locations, items) => ((items.Has(Id.Hammer)
                && items.Has(Id.Hookshot)) || (items.Has(Id.FireRod)
                && items.Has(Id.CaneOfSomaria))) && items.Has(Id.KeyA2, 3)
                && (items.Has(Id.MoonPearl) || World.On("canDungeonRevive")
                    || (
                        (World.On("canOneFrameClipOW")
                            || (World.On("canBootsClip")
                                && items.Has(Id.PegasusBoots))) && (
                            (World.On("canBunnyRevive")
                                && items.CanBunnyRevive(World)) || (World.On("canOWYBA")
                                && items.HasABottle())))));

        Locations["Ganon's Tower - Tile Room"].SetRequirements((locations, items) => items.Has(Id.CaneOfSomaria)
                && (items.Has(Id.MoonPearl) || World.On("canDungeonRevive")
                    || (
                        (World.On("canOneFrameClipOW")
                            || (World.On("canBootsClip")
                                && items.Has(Id.PegasusBoots))) && (
                            (World.On("canBunnyRevive")
                                && items.CanBunnyRevive(World)) || (World.On("canOWYBA")
                                && items.HasABottle())))));

        Locations["Ganon's Tower - Compass Room - Top Left"].SetRequirements((locations, items) => items.Has(Id.FireRod)
                && items.Has(Id.CaneOfSomaria)
                && (
                    (locations.ItemInLocations(World.Item(Id.BigKeyA2), [
                        "Ganon's Tower - Compass Room - Top Right",
                        "Ganon's Tower - Compass Room - Bottom Left",
                        "Ganon's Tower - Compass Room - Bottom Right",
                    ])
                        && items.Has(Id.KeyA2, 3)) ||
                    items.Has(Id.KeyA2, 4)) && (items.Has(Id.MoonPearl)
                        || World.On("canDungeonRevive")
                    || (
                        (World.On("canOneFrameClipOW")
                            || (World.On("canBootsClip")
                                && items.Has(Id.PegasusBoots))) && (
                            (World.On("canBunnyRevive")
                                && items.CanBunnyRevive(World)) || (World.On("canOWYBA")
                                && items.HasABottle())))));

        Locations["Ganon's Tower - Compass Room - Top Right"].SetRequirements((locations, items) => items.Has(Id.FireRod)
                && items.Has(Id.CaneOfSomaria)
                && (
                    (locations.ItemInLocations(World.Item(Id.BigKeyA2), [
                        "Ganon's Tower - Compass Room - Top Left",
                        "Ganon's Tower - Compass Room - Bottom Left",
                        "Ganon's Tower - Compass Room - Bottom Right",
                    ])
                        && items.Has(Id.KeyA2, 3)) ||
                    items.Has(Id.KeyA2, 4)) && (items.Has(Id.MoonPearl)
                        || World.On("canDungeonRevive")
                    || (
                        (World.On("canOneFrameClipOW")
                            || (World.On("canBootsClip")
                                && items.Has(Id.PegasusBoots))) && (
                            (World.On("canBunnyRevive")
                                && items.CanBunnyRevive(World)) || (World.On("canOWYBA")
                                && items.HasABottle())))));

        Locations["Ganon's Tower - Compass Room - Bottom Left"].SetRequirements((locations, items) => items.Has(Id.FireRod)
                && items.Has(Id.CaneOfSomaria)
                && (
                    (locations.ItemInLocations(World.Item(Id.BigKeyA2), [
                        "Ganon's Tower - Compass Room - Top Right",
                        "Ganon's Tower - Compass Room - Top Left",
                        "Ganon's Tower - Compass Room - Bottom Right",
                    ]) && items.Has(Id.KeyA2, 3)) || items.Has(Id.KeyA2, 4)) && (items.Has(Id.MoonPearl)
                        || World.On("canDungeonRevive")
                    || (
                        (World.On("canOneFrameClipOW")
                            || (World.On("canBootsClip")
                                && items.Has(Id.PegasusBoots))) && (
                            (World.On("canBunnyRevive")
                                && items.CanBunnyRevive(World)) || (World.On("canOWYBA")
                                && items.HasABottle())))));

        Locations["Ganon's Tower - Compass Room - Bottom Right"].SetRequirements((locations, items) => items.Has(Id.FireRod)
                && items.Has(Id.CaneOfSomaria)
                && (
                    (locations.ItemInLocations(World.Item(Id.BigKeyA2), [
                        "Ganon's Tower - Compass Room - Top Right",
                        "Ganon's Tower - Compass Room - Top Left",
                        "Ganon's Tower - Compass Room - Bottom Left",
                    ]) && items.Has(Id.KeyA2, 3)) ||
                    items.Has(Id.KeyA2, 4)) && (items.Has(Id.MoonPearl)
                        || World.On("canDungeonRevive")
                    || (
                        (World.On("canOneFrameClipOW")
                            || (World.On("canBootsClip")
                                && items.Has(Id.PegasusBoots))) && (
                            (World.On("canBunnyRevive")
                                && items.CanBunnyRevive(World)) || (World.On("canOWYBA")
                                && items.HasABottle())))));

        Locations["Ganon's Tower - Big Key Chest"].SetRequirements((locations, items) => ((items.Has(Id.Hammer)
                && items.Has(Id.Hookshot)) || (items.Has(Id.FireRod)
                && items.Has(Id.CaneOfSomaria))) && items.Has(Id.KeyA2, 3)
                && BossBottom.CanBeat(items, locations)
                && (items.Has(Id.MoonPearl)
                    || World.On("canDungeonRevive")
                    || (
                        (World.On("canOneFrameClipOW")
                            || (World.On("canBootsClip")
                                && items.Has(Id.PegasusBoots))) && (
                            (World.On("canBunnyRevive")
                                && items.CanBunnyRevive(World)) || (World.On("canOWYBA")
                                && items.HasABottle())))));

        Locations["Ganon's Tower - Big Key Room - Left"].SetRequirements((locations, items) => ((items.Has(Id.Hammer)
                && items.Has(Id.Hookshot)) || (items.Has(Id.FireRod)
                && items.Has(Id.CaneOfSomaria))) && items.Has(Id.KeyA2, 3)
                && BossBottom.CanBeat(items, locations)
                && (items.Has(Id.MoonPearl) || World.On("canDungeonRevive")
                    || (
                        (World.On("canOneFrameClipOW")
                            || (World.On("canBootsClip")
                                && items.Has(Id.PegasusBoots))) && (
                            (World.On("canBunnyRevive")
                                && items.CanBunnyRevive(World)) || (World.On("canOWYBA")
                                && items.HasABottle())))));

        Locations["Ganon's Tower - Big Key Room - Right"].SetRequirements((locations, items) => ((items.Has(Id.Hammer)
                && items.Has(Id.Hookshot)) || (items.Has(Id.FireRod)
                && items.Has(Id.CaneOfSomaria))) && items.Has(Id.KeyA2, 3)
                && BossBottom.CanBeat(items, locations)
                && (items.Has(Id.MoonPearl) || World.On("canDungeonRevive")
                    || (
                        (World.On("canOneFrameClipOW")
                            || (World.On("canBootsClip")
                                && items.Has(Id.PegasusBoots))) && (
                            (World.On("canBunnyRevive")
                                && items.CanBunnyRevive(World)) || (World.On("canOWYBA")
                                && items.HasABottle())))));

        Locations["Ganon's Tower - Mini Helmasaur Room - Left"].SetRequirements((locations, items) => items.CanShootArrows(World)
                && items.CanLightTorches()
                && items.Has(Id.BigKeyA2)
                && items.Has(Id.KeyA2, 3)
                && BossMiddle.CanBeat(items, locations)
                && (items.Has(Id.MoonPearl) || World.On("canDungeonRevive")
                    || (
                        (World.On("canOneFrameClipOW")
                            || (World.On("canBootsClip")
                                && items.Has(Id.PegasusBoots))) && (
                            (World.On("canBunnyRevive")
                                && items.CanBunnyRevive(World)) || (World.On("canOWYBA")
                                && items.HasABottle())))))
            .SetFillRules((item, locations, items) => item != World.Item(Id.BigKeyA2));

        Locations["Ganon's Tower - Mini Helmasaur Room - Right"].SetRequirements((locations, items) => items.CanShootArrows(World)
                && items.CanLightTorches()
                && items.Has(Id.BigKeyA2)
                && items.Has(Id.KeyA2, 3)
                && BossMiddle.CanBeat(items, locations)
                && (items.Has(Id.MoonPearl) || World.On("canDungeonRevive")
                    || (
                        (World.On("canOneFrameClipOW")
                            || (World.On("canBootsClip")
                                && items.Has(Id.PegasusBoots))) && (
                            (World.On("canBunnyRevive")
                                && items.CanBunnyRevive(World)) || (World.On("canOWYBA")
                                && items.HasABottle())))))
            .SetFillRules((item, locations, items) => item != World.Item(Id.BigKeyA2));

        Locations["Ganon's Tower - Pre-Moldorm Chest"].SetRequirements((locations, items) => items.CanShootArrows(World)
                && items.CanLightTorches()
                && items.Has(Id.BigKeyA2)
                && items.Has(Id.KeyA2, 3)
                && BossMiddle.CanBeat(items, locations)
                && (items.Has(Id.MoonPearl) || World.On("canDungeonRevive")
                    || (
                        (World.On("canOneFrameClipOW")
                            || (World.On("canBootsClip")
                                && items.Has(Id.PegasusBoots))) && (
                            (World.On("canBunnyRevive")
                                && items.CanBunnyRevive(World)) || (World.On("canOWYBA")
                                && items.HasABottle())))))
            .SetFillRules((item, locations, items) => item != World.Item(Id.BigKeyA2));

        Locations["Ganon's Tower - Moldorm Chest"].SetRequirements((locations, items) => items.Has(Id.Hookshot)
                && items.CanShootArrows(World)
                && items.CanLightTorches()
                && items.Has(Id.BigKeyA2)
                && items.Has(Id.KeyA2, 4)
                && BossMiddle.CanBeat(items, locations)
                && BossTop.CanBeat(items, locations)
                && (items.Has(Id.MoonPearl) || World.On("canDungeonRevive")
                    || (
                        (World.On("canOneFrameClipOW")
                            || (World.On("canBootsClip")
                                && items.Has(Id.PegasusBoots))) && (
                            (World.On("canBunnyRevive")
                                && items.CanBunnyRevive(World)) || (World.On("canOWYBA")
                                && items.HasABottle())))))
            .SetFillRules((item, locations, items) => item != World.Item(Id.KeyA2)
                && item != World.Item(Id.BigKeyA2));

        Completing = (locations, items) => CanEnter(locations, items)
                && Locations["Ganon's Tower - Moldorm Chest"].CanAccess(items)
                && Boss.CanBeat(items, locations);

        PrizeLocation.SetRequirements(Completing);

        Entering = (locations, items) => (World.Text("itemPlacement") != "basic"
                || (
                    (World.Text("mode.weapons") == "swordless"
                        || items.HasSword(2))
                    && items.HasHealth(12)
                    && (items.HasBottle(2)
                        || items.HasArmor()))) && (World.On("canDungeonRevive")
                || (World.On("canSuperBunny")
                    && items.Has(Id.MagicMirror)) ||
                items.Has(Id.MoonPearl)
                || (
                    (World.On("canOneFrameClipOW")
                        || (World.On("canBootsClip")
                            && items.Has(Id.PegasusBoots))) && (
                        (World.On("canBunnyRevive")
                            && items.CanBunnyRevive(World)) || (World.On("canOWYBA")
                            && items.HasABottle())))) && (items.One(Id.Crystal1)
                + items.One(Id.Crystal2)
                + items.One(Id.Crystal3)
                + items.One(Id.Crystal4)
                + items.One(Id.Crystal5)
                + items.One(Id.Crystal6)
                + items.One(Id.Crystal7))    >= World.Number("crystals.tower", 7)
                && World.GetRegion("North East Light World").CanEnter(locations, items);
    }
}
