// From the generator of alttpr.com (sporchia/alttp_vt_randomizer), MIT License, Copyright (c) 2016 sporchia.
namespace Randomizer.Alttpr.Standard;

internal class MiseryMire : Region
{
    public MiseryMire(World world) : base(world)
    {
        Name = "Misery Mire";
        MapReveal = 0x0100;
        MusicAddresses = [0x155B9];
        Own(Id.BigKey, Id.BigKeyD6, Id.Compass, Id.CompassD6, Id.Key, Id.KeyD6, Id.Map, Id.MapD6, Id.Crystal6);
        Boss = World.Bosses["Vitreous"];

        Locations = new Places
        {
            new Location(Spot.BigChest, "Misery Mire - Big Chest", this, 0xEA67),
            new Location(Spot.Chest, "Misery Mire - Main Lobby", this, 0xEA5E),
            new Location(Spot.Chest, "Misery Mire - Big Key Chest", this, 0xEA6D),
            new Location(Spot.Chest, "Misery Mire - Compass Chest", this, 0xEA64),
            new Location(Spot.Chest, "Misery Mire - Bridge Chest", this, 0xEA61),
            new Location(Spot.Chest, "Misery Mire - Map Chest", this, 0xEA6A),
            new Location(Spot.Chest, "Misery Mire - Spike Chest", this, 0xE9DA),
            new Location(Spot.Drop, "Misery Mire - Boss", this, 0x180158),
            new Location(Spot.PrizeCrystal, "Misery Mire - Prize", this, null, 0x120A2, 0x53E84, 0x53E85, 0x180057, 0x180077, 0xC703),
        };
        PrizeLocation = Locations["Misery Mire - Prize"];
    }

    public override void Initialize()
    {
        Locations["Misery Mire - Big Chest"].SetRequirements((locations, items) => items.Has(Id.BigKeyD6));

        Locations["Misery Mire - Spike Chest"].SetRequirements((locations, items) => !World.On("region.cantTakeDamage")
                || items.Has(Id.CaneOfByrna) || items.Has(Id.Cape));

        Locations["Misery Mire - Main Lobby"].SetRequirements((locations, items) => items.Has(Id.KeyD6) || items.Has(Id.BigKeyD6));

        Locations["Misery Mire - Map Chest"].SetRequirements((locations, items) => items.Has(Id.KeyD6) || items.Has(Id.BigKeyD6));

        Locations["Misery Mire - Big Key Chest"].SetRequirements((locations, items) => items.CanLightTorches()
                && (((locations["Misery Mire - Compass Chest"].HasItem(World.Item(Id.BigKeyD6))
                    || locations["Misery Mire - Big Key Chest"].HasItem(World.Item(Id.BigKeyD6)))
                        && items.Has(Id.KeyD6, 2))
                    || items.Has(Id.KeyD6, 3)));

        Locations["Misery Mire - Compass Chest"].SetRequirements((locations, items) => items.CanLightTorches()
                && (((locations["Misery Mire - Big Key Chest"].HasItem(World.Item(Id.BigKeyD6))
                    || locations["Misery Mire - Compass Chest"].HasItem(World.Item(Id.BigKeyD6)))
                        && items.Has(Id.KeyD6, 2))
                    || items.Has(Id.KeyD6, 3)));

        Completing = (locations, items) => Locations["Misery Mire - Boss"].CanAccess(items);

        Locations["Misery Mire - Boss"].SetRequirements((locations, items) => CanEnter(locations, items)
                && items.Has(Id.CaneOfSomaria) && items.Has(Id.Lamp, World.Number("item.require.Lamp", 1))
                && items.Has(Id.BigKeyD6)
                && Boss.CanBeat(items, locations)
                && (!World.On("region.wildCompasses") || items.Has(Id.CompassD6) || Locations["Misery Mire - Boss"].HasItem(World.Item(Id.CompassD6)))
                && (!World.On("region.wildMaps") || items.Has(Id.MapD6) || Locations["Misery Mire - Boss"].HasItem(World.Item(Id.MapD6))))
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
                && (item == World.Item(Id.CompassD6) || item == World.Item(Id.MapD6)));

        Entering = (locations, items) => items.Has(Id.RescueZelda)
                && (World.Text("itemPlacement") != "basic"
                    || ((World.Text("mode.weapons") == "swordless" || items.HasSword(2)) && items.HasHealth(12) && (items.HasBottle(2) || items.HasArmor())))
                && (((locations["Misery Mire Medallion"].HasItem(World.Item(Id.Bombos)) && items.Has(Id.Bombos))
                    || (locations["Misery Mire Medallion"].HasItem(World.Item(Id.Ether)) && items.Has(Id.Ether))
                    || (locations["Misery Mire Medallion"].HasItem(World.Item(Id.Quake)) && items.Has(Id.Quake)))
                    && (World.Text("mode.weapons") == "swordless" || items.HasSword()))
                && (items.Has(Id.MoonPearl)
                    || (items.HasABottle()
                        && ((items.Has(Id.BugCatchingNet) && World.On("canBunnyRevive")
                            && ((items.CanLiftDarkRocks() && (items.CanFly(World) || (World.On("canBootsClip") && items.Has(Id.PegasusBoots))))
                                || (World.On("canOWYBA") && items.Has(Id.MagicMirror))
                                || World.On("canOneFrameClipOW")))
                            || (World.On("canOWYBA")
                                && ((World.On("canBootsClip") && items.Has(Id.PegasusBoots))
                                    || World.On("canOneFrameClipOW")
                                    || items.HasBottle(2))))))
                && ((World.Text("itemPlacement") != "basic" && items.Has(Id.PegasusBoots))
                    || items.Has(Id.Hookshot))
                && items.CanKillMostThings(World, 8)
                && World.GetRegion("Mire").CanEnter(locations, items);

        PrizeLocation.SetRequirements(Completing);
    }
}
