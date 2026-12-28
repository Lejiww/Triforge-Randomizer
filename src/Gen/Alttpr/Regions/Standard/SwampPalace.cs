// From the generator of alttpr.com (sporchia/alttp_vt_randomizer), MIT License, Copyright (c) 2016 sporchia.
namespace Randomizer.Alttpr.Standard;

internal class SwampPalace : Region
{
    public SwampPalace(World world) : base(world)
    {
        Name = "Swamp Palace";
        MapReveal = 0x0400;
        MusicAddresses = [0x155B7];
        Own(Id.BigKey, Id.BigKeyD2, Id.Compass, Id.CompassD2, Id.Key, Id.KeyD2, Id.Map, Id.MapD2, Id.Crystal2);
        Boss = World.Bosses["Arrghus"];

        Locations = new Places
        {
            new Location(Spot.Chest, "Swamp Palace - Entrance", this, 0xEA9D),
            new Location(Spot.BigChest, "Swamp Palace - Big Chest", this, 0xE989),
            new Location(Spot.Chest, "Swamp Palace - Big Key Chest", this, 0xEAA6),
            new Location(Spot.Chest, "Swamp Palace - Map Chest", this, 0xE986),
            new Location(Spot.Chest, "Swamp Palace - West Chest", this, 0xEAA3),
            new Location(Spot.Chest, "Swamp Palace - Compass Chest", this, 0xEAA0),
            new Location(Spot.Chest, "Swamp Palace - Flooded Room - Left", this, 0xEAA9),
            new Location(Spot.Chest, "Swamp Palace - Flooded Room - Right", this, 0xEAAC),
            new Location(Spot.Chest, "Swamp Palace - Waterfall Room", this, 0xEAAF),
            new Location(Spot.Drop, "Swamp Palace - Boss", this, 0x180154),
            new Location(Spot.PrizeCrystal, "Swamp Palace - Prize", this, null, 0x120A0, 0x53E88, 0x53E89, 0x180055, 0x180079, 0xC701),
        };
        PrizeLocation = Locations["Swamp Palace - Prize"];
    }

    public override void Initialize()
    {
        Need mire = (locations, items) => World.On("canOneFrameClipUW")
                && items.Has(Id.KeyD6, 3)
                && World.GetRegion("Misery Mire").CanEnter(locations, items);

        Need hera = (locations, items) => World.On("canOneFrameClipUW")
                && World.GetRegion("Tower of Hera").CanEnter(locations, items)
                && items.Has(Id.BigKeyP3);

        Locations["Swamp Palace - Entrance"].SetFillRules((item, locations, items) => World.On("canOneFrameClipUW")
                || World.On("region.wildKeys")
                || item == World.Item(Id.KeyD2));

        Locations["Swamp Palace - Big Chest"].SetRequirements((locations, items) => (items.Has(Id.KeyD2) || mire(locations, items))
                && (items.Has(Id.Hammer)
                    || mire(locations, items) || hera(locations, items))
                && (items.Has(Id.BigKeyD2)
                    || (mire(locations, items) && items.Has(Id.BigKeyD6))
                    || (hera(locations, items) && items.Has(Id.BigKeyP3))))
            .SetAlwaysAllow((item, items) => World.Text("accessibility") != "locations" && item == World.Item(Id.BigKeyD2))
            .SetFillRules((item, locations, items) => World.Text("accessibility") != "locations" || item != World.Item(Id.BigKeyD2));

        Locations["Swamp Palace - Big Key Chest"].SetRequirements((locations, items) => (items.Has(Id.KeyD2) || mire(locations, items))
                && (items.Has(Id.Hammer)
                    || mire(locations, items) || hera(locations, items)));

        Locations["Swamp Palace - Map Chest"].SetRequirements((locations, items) => items.CanBombThings()
                && (items.Has(Id.KeyD2) || mire(locations, items)));

        Locations["Swamp Palace - West Chest"].SetRequirements((locations, items) => (items.Has(Id.KeyD2) || mire(locations, items))
                && (items.Has(Id.Hammer)
                    || mire(locations, items) || hera(locations, items)));

        Locations["Swamp Palace - Compass Chest"].SetRequirements((locations, items) => (items.Has(Id.KeyD2) || mire(locations, items))
                && (items.Has(Id.Hammer)
                    || mire(locations, items) || hera(locations, items)));

        Locations["Swamp Palace - Flooded Room - Left"].SetRequirements((locations, items) => items.Has(Id.Hookshot)
                && (items.Has(Id.KeyD2) || mire(locations, items))
                && (items.Has(Id.Hammer)
                    || mire(locations, items) || hera(locations, items)));

        Locations["Swamp Palace - Flooded Room - Right"].SetRequirements((locations, items) => items.Has(Id.Hookshot)
                && (items.Has(Id.KeyD2) || mire(locations, items))
                && (items.Has(Id.Hammer)
                    || mire(locations, items) || hera(locations, items)));

        Locations["Swamp Palace - Waterfall Room"].SetRequirements((locations, items) => items.Has(Id.Hookshot)
                && (items.Has(Id.KeyD2) || mire(locations, items))
                && (items.Has(Id.Hammer)
                    || mire(locations, items) || hera(locations, items)));

        Completing = (locations, items) => Locations["Swamp Palace - Boss"].CanAccess(items);

        Locations["Swamp Palace - Boss"].SetRequirements((locations, items) => items.Has(Id.Hookshot)
                && (items.Has(Id.KeyD2) || mire(locations, items))
                && (items.Has(Id.Hammer)
                    || mire(locations, items) || hera(locations, items))
                && Boss.CanBeat(items, locations)
                && (!World.On("region.wildCompasses") || items.Has(Id.CompassD2) || Locations["Swamp Palace - Boss"].HasItem(World.Item(Id.CompassD2)))
                && (!World.On("region.wildMaps") || items.Has(Id.MapD2) || Locations["Swamp Palace - Boss"].HasItem(World.Item(Id.MapD2))))
            .SetFillRules((item, locations, items) => {
            if (
                !World.On("region.bossNormalLocation", true)
                && (item.Is(Kind.Key) || item.Is(Kind.BigKey)
                    || item.Is(Kind.Map) || item.Is(Kind.Compass))
            ) {
                return false;
            }

            return true;
        })
            .SetAlwaysAllow((item, items) => World.On("region.bossNormalLocation", true)
                && (item == World.Item(Id.CompassD2) || item == World.Item(Id.MapD2)));

        Entering = (locations, items) => items.Has(Id.RescueZelda)
                && (World.Text("itemPlacement") != "basic"
                    || ((World.Text("mode.weapons") == "swordless" || items.HasSword()) && items.HasHealth(7) && items.HasABottle()))
                && items.Has(Id.Flippers)
                && World.GetRegion("South Dark World").CanEnter(locations, items)
                && ((items.Has(Id.MoonPearl)
                    && items.Has(Id.MagicMirror))
                    || (World.On("canOneFrameClipUW")
                        && (items.Has(Id.BigKeyP3) || items.Has(Id.BigKeyD6)) && mire(locations, items)
                        && locations["Old Man"].CanAccess(items)
                        && ((items.Has(Id.PegasusBoots)
                            && World.On("canBootsClip"))
                            || (World.On("canSuperSpeed")
                                && items.CanSpinSpeed())
                            || World.On("canOneFrameClipOW"))));

        PrizeLocation.SetRequirements(Completing);
    }
}
