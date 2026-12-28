// From the generator of alttpr.com (sporchia/alttp_vt_randomizer), MIT License, Copyright (c) 2016 sporchia.
namespace Randomizer.Alttpr.Standard;

internal class PalaceOfDarkness : Region
{
    public PalaceOfDarkness(World world) : base(world)
    {
        Name = "Dark Palace";
        MapReveal = 0x0200;
        MusicAddresses = [0x155B8];
        Own(Id.BigKey, Id.BigKeyD1, Id.Compass, Id.CompassD1, Id.Key, Id.KeyD1, Id.Map, Id.MapD1, Id.Crystal1);
        Boss = World.Bosses["Helmasaur King"];

        Locations = new Places
        {
            new Location(Spot.Chest, "Palace of Darkness - Shooter Room", this, 0xEA5B),
            new Location(Spot.Chest, "Palace of Darkness - Big Key Chest", this, 0xEA37),
            new Location(Spot.Chest, "Palace of Darkness - The Arena - Ledge", this, 0xEA3A),
            new Location(Spot.Chest, "Palace of Darkness - The Arena - Bridge", this, 0xEA3D),
            new Location(Spot.Chest, "Palace of Darkness - Stalfos Basement", this, 0xEA49),
            new Location(Spot.Chest, "Palace of Darkness - Map Chest", this, 0xEA52),
            new Location(Spot.BigChest, "Palace of Darkness - Big Chest", this, 0xEA40),
            new Location(Spot.Chest, "Palace of Darkness - Compass Chest", this, 0xEA43),
            new Location(Spot.Chest, "Palace of Darkness - Harmless Hellway", this, 0xEA46),
            new Location(Spot.Chest, "Palace of Darkness - Dark Basement - Left", this, 0xEA4C),
            new Location(Spot.Chest, "Palace of Darkness - Dark Basement - Right", this, 0xEA4F),
            new Location(Spot.Chest, "Palace of Darkness - Dark Maze - Top", this, 0xEA55),
            new Location(Spot.Chest, "Palace of Darkness - Dark Maze - Bottom", this, 0xEA58),
            new Location(Spot.Drop, "Palace of Darkness - Boss", this, 0x180153),
            new Location(Spot.PrizeCrystal, "Palace of Darkness - Prize", this, null, 0x120A1, 0x53E7C, 0x53E7D, 0x180056, 0x180073, 0xC702),
        };
        PrizeLocation = Locations["Palace of Darkness - Prize"];
    }

    public override void Initialize()
    {
        Locations["Palace of Darkness - The Arena - Ledge"].SetRequirements((locations, items) => items.CanShootArrows(World));

        Locations["Palace of Darkness - Big Key Chest"].SetRequirements((locations, items) => {
            if (locations["Palace of Darkness - Big Key Chest"].HasItem(World.Item(Id.KeyD1))) {
                return items.Has(Id.KeyD1);
            }

            return (((items.Has(Id.Hammer) && items.CanShootArrows(World) && items.Has(Id.Lamp, World.Number("item.require.Lamp", 1))) || World.On("region.wildKeys")) ? items.Has(Id.KeyD1, 6) : items.Has(Id.KeyD1, 5));
        })
            .SetAlwaysAllow((item, items) => World.Text("accessibility") != "locations" && item == World.Item(Id.KeyD1) && items.Has(Id.KeyD1, 5))
            .SetFillRules((item, locations, items) => World.Text("accessibility") != "locations" || item != World.Item(Id.KeyD1));

        Locations["Palace of Darkness - The Arena - Bridge"].SetRequirements((locations, items) => items.Has(Id.KeyD1)
                || (items.CanShootArrows(World) && items.Has(Id.Hammer)));

        Locations["Palace of Darkness - Big Chest"].SetRequirements((locations, items) => items.Has(Id.Lamp, World.Number("item.require.Lamp", 1)) && items.Has(Id.BigKeyD1)
                && (((items.Has(Id.Hammer) && items.CanShootArrows(World)) || World.On("region.wildKeys")) ? items.Has(Id.KeyD1, 6) : items.Has(Id.KeyD1, 5)))
            .SetFillRules((item, locations, items) => item != World.Item(Id.KeyD1));

        Locations["Palace of Darkness - Compass Chest"].SetRequirements((locations, items) => ((items.Has(Id.Hammer) && items.CanShootArrows(World) && items.Has(Id.Lamp, World.Number("item.require.Lamp", 1))) || World.On("region.wildKeys")) ? items.Has(Id.KeyD1, 4) : items.Has(Id.KeyD1, 3));

        Locations["Palace of Darkness - Harmless Hellway"].SetRequirements((locations, items) => {
            if (locations["Palace of Darkness - Harmless Hellway"].HasItem(World.Item(Id.KeyD1))) {
                return ((items.Has(Id.Hammer) && items.CanShootArrows(World) && items.Has(Id.Lamp, World.Number("item.require.Lamp", 1))) || World.On("region.wildKeys")) ? items.Has(Id.KeyD1, 4) : items.Has(Id.KeyD1, 3);
            }

            return (((items.Has(Id.Hammer) && items.CanShootArrows(World) && items.Has(Id.Lamp, World.Number("item.require.Lamp", 1))) || World.On("region.wildKeys")) ? items.Has(Id.KeyD1, 6) : items.Has(Id.KeyD1, 5));
        })
            .SetAlwaysAllow((item, items) => World.Text("accessibility") != "locations" && item == World.Item(Id.KeyD1) && items.Has(Id.KeyD1, 5))
            .SetFillRules((item, locations, items) => World.Text("accessibility") != "locations" || item != World.Item(Id.KeyD1));

        Locations["Palace of Darkness - Stalfos Basement"].SetRequirements((locations, items) => items.Has(Id.KeyD1)
                || (items.CanShootArrows(World) && items.Has(Id.Hammer)));

        Locations["Palace of Darkness - Dark Basement - Left"].SetRequirements((locations, items) => (items.Has(Id.Lamp, World.Number("item.require.Lamp", 1))
                || (World.Text("itemPlacement") == "advanced" && items.Has(Id.FireRod)))
                && (((items.Has(Id.Hammer) && items.CanShootArrows(World) && items.Has(Id.Lamp, World.Number("item.require.Lamp", 1))) || World.On("region.wildKeys")) ? items.Has(Id.KeyD1, 4) : items.Has(Id.KeyD1, 3)));

        Locations["Palace of Darkness - Dark Basement - Right"].SetRequirements((locations, items) => (items.Has(Id.Lamp, World.Number("item.require.Lamp", 1))
                || (World.Text("itemPlacement") == "advanced" && items.Has(Id.FireRod)))
                && (((items.Has(Id.Hammer) && items.CanShootArrows(World) && items.Has(Id.Lamp, World.Number("item.require.Lamp", 1))) || World.On("region.wildKeys")) ? items.Has(Id.KeyD1, 4) : items.Has(Id.KeyD1, 3)));

        Locations["Palace of Darkness - Map Chest"].SetRequirements((locations, items) => items.CanShootArrows(World));

        Locations["Palace of Darkness - Dark Maze - Top"].SetRequirements((locations, items) => items.Has(Id.Lamp, World.Number("item.require.Lamp", 1)) && (((items.Has(Id.Hammer) && items.CanShootArrows(World)) || World.On("region.wildKeys")) ? items.Has(Id.KeyD1, 6) : items.Has(Id.KeyD1, 5)))
            .SetFillRules((item, locations, items) => item != World.Item(Id.KeyD1));

        Locations["Palace of Darkness - Dark Maze - Bottom"].SetRequirements((locations, items) => items.Has(Id.Lamp, World.Number("item.require.Lamp", 1)) && (((items.Has(Id.Hammer) && items.CanShootArrows(World)) || World.On("region.wildKeys")) ? items.Has(Id.KeyD1, 6) : items.Has(Id.KeyD1, 5)))
            .SetFillRules((item, locations, items) => item != World.Item(Id.KeyD1));

        Completing = (locations, items) => Locations["Palace of Darkness - Boss"].CanAccess(items);

        Locations["Palace of Darkness - Boss"].SetRequirements((locations, items) => CanEnter(locations, items)
                && Boss.CanBeat(items, locations)
                && items.Has(Id.Hammer) && items.Has(Id.Lamp, World.Number("item.require.Lamp", 1)) && items.CanShootArrows(World)
                && items.Has(Id.BigKeyD1) && items.Has(Id.KeyD1, 6)
                && (!World.On("region.wildCompasses") || items.Has(Id.CompassD1) || Locations["Palace of Darkness - Boss"].HasItem(World.Item(Id.CompassD1)))
                && (!World.On("region.wildMaps") || items.Has(Id.MapD1) || Locations["Palace of Darkness - Boss"].HasItem(World.Item(Id.MapD1))))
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
                && (item == World.Item(Id.CompassD1) || item == World.Item(Id.MapD1)));

        Entering = (locations, items) => items.Has(Id.RescueZelda)
                && (World.Text("itemPlacement") != "basic"
                    || ((World.Text("mode.weapons") == "swordless" || items.HasSword()) && items.HasHealth(7) && items.HasABottle()))
                && (((items.Has(Id.MoonPearl)
                    || ((World.On("canOWYBA") && items.HasABottle())
                        || (World.On("canBunnyRevive") && items.CanBunnyRevive(World))))
                    && World.GetRegion("North East Dark World").CanEnter(locations, items))
                    || (World.On("canOneFrameClipUW") && World.On("canDungeonRevive")
                        && World.GetRegion("West Death Mountain").CanEnter(locations, items)));

        PrizeLocation.SetRequirements(Completing);
    }
}
