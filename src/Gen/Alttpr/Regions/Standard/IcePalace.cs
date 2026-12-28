// From the generator of alttpr.com (sporchia/alttp_vt_randomizer), MIT License, Copyright (c) 2016 sporchia.
namespace Randomizer.Alttpr.Standard;

internal class IcePalace : Region
{
    public IcePalace(World world) : base(world)
    {
        Name = "Ice Palace";
        MapReveal = 0x0040;
        MusicAddresses = [0x155BF];
        Own(Id.BigKey, Id.BigKeyD5, Id.Compass, Id.CompassD5, Id.Key, Id.KeyD5, Id.Map, Id.MapD5, Id.Crystal5);
        Boss = World.Bosses["Kholdstare"];

        Locations = new Places
        {
            new Location(Spot.Chest, "Ice Palace - Big Key Chest", this, 0xE9A4),
            new Location(Spot.Chest, "Ice Palace - Compass Chest", this, 0xE9D4),
            new Location(Spot.Chest, "Ice Palace - Map Chest", this, 0xE9DD),
            new Location(Spot.Chest, "Ice Palace - Spike Room", this, 0xE9E0),
            new Location(Spot.Chest, "Ice Palace - Freezor Chest", this, 0xE995),
            new Location(Spot.Chest, "Ice Palace - Iced T Room", this, 0xE9E3),
            new Location(Spot.BigChest, "Ice Palace - Big Chest", this, 0xE9AA),
            new Location(Spot.Drop, "Ice Palace - Boss", this, 0x180157),
            new Location(Spot.PrizeCrystal, "Ice Palace - Prize", this, null, 0x120A4, 0x53E86, 0x53E87, 0x180059, 0x180078, 0xC705),
        };
        PrizeLocation = Locations["Ice Palace - Prize"];
    }

    public override void Initialize()
    {
        Locations["Ice Palace - Big Key Chest"].SetRequirements((locations, items) => items.Has(Id.Hammer) && items.CanLiftRocks()
                && (!World.On("region.cantTakeDamage")
                    || items.Has(Id.CaneOfByrna) || items.Has(Id.Cape) || items.Has(Id.Hookshot))
                && (Locations["Ice Palace - Spike Room"].CanAccess(items)));

        Locations["Ice Palace - Map Chest"].SetRequirements((locations, items) => items.Has(Id.Hammer) && items.CanLiftRocks()
                && (!World.On("region.cantTakeDamage")
                    || items.Has(Id.CaneOfByrna) || items.Has(Id.Cape) || items.Has(Id.Hookshot))
                && (Locations["Ice Palace - Spike Room"].CanAccess(items)));

        Locations["Ice Palace - Spike Room"].SetRequirements((locations, items) => (!World.On("region.cantTakeDamage")
                    || items.Has(Id.CaneOfByrna) || items.Has(Id.Cape) || items.Has(Id.Hookshot))
                    && ((items.Has(Id.Hookshot) || items.Has(Id.ShopKey))
                        || items.Has(Id.KeyD5, 1)
                            && locations.ItemInLocations(World.Item(Id.BigKeyD5),
                            ["Ice Palace - Spike Room", "Ice Palace - Big Key Chest","Ice Palace - Map Chest"])));

        Locations["Ice Palace - Freezor Chest"].SetRequirements((locations, items) => items.CanMeltThings(World));

        Locations["Ice Palace - Big Chest"].SetRequirements((locations, items) => items.Has(Id.BigKeyD5));

        Completing = (locations, items) => Locations["Ice Palace - Boss"].CanAccess(items);

        Locations["Ice Palace - Boss"].SetRequirements((locations, items) => CanEnter(locations, items)
                && items.Has(Id.Hammer) && items.CanLiftRocks()
                && Boss.CanBeat(items, locations)
                && items.Has(Id.BigKeyD5) && (
                    (World.Text("itemPlacement") != "basic" && (items.Has(Id.CaneOfSomaria) && items.Has(Id.KeyD5)
                        || items.Has(Id.KeyD5, 2)))
                    || (World.Text("itemPlacement") == "basic" && items.Has(Id.KeyD5, 2)))
                && (!World.On("region.wildCompasses") || items.Has(Id.CompassD5) || Locations["Ice Palace - Boss"].HasItem(World.Item(Id.CompassD5)))
                && (!World.On("region.wildMaps") || items.Has(Id.MapD5) || Locations["Ice Palace - Boss"].HasItem(World.Item(Id.MapD5))))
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
                && (item == World.Item(Id.CompassD5) || item == World.Item(Id.MapD5)));

        Entering = (locations, items) => items.Has(Id.RescueZelda)
                && (World.Text("itemPlacement") != "basic"
                    || ((World.Text("mode.weapons") == "swordless" || items.HasSword(2)) && items.HasHealth(12) && (items.HasBottle(2) || items.HasArmor())))
                && (items.CanMeltThings(World) || World.On("canOneFrameClipUW"))
                && (((items.Has(Id.MoonPearl) || World.On("canDungeonRevive"))
                    && (items.Has(Id.Flippers) || World.On("canFakeFlipper"))
                    && items.CanLiftDarkRocks())
                    || (World.GetRegion("South Dark World").CanEnter(locations, items)
                        && (((items.Has(Id.MoonPearl)
                            || (items.HasABottle() && World.On("canOWYBA"))
                            || (World.On("canBunnyRevive") && items.CanBunnyRevive(World)))
                        && ((World.On("canMirrorWrap") && items.Has(Id.MagicMirror)
                            && ((World.On("canBootsClip") && items.Has(Id.PegasusBoots))
                                || (World.On("canSuperSpeed") && items.CanSpinSpeed())))
                            || (items.Has(Id.Flippers) && World.On("canTransitionWrapped")
                                && ((World.On("canBootsClip") && items.Has(Id.PegasusBoots))
                                    || World.On("canOneFrameClipOW")))))
                        || (World.On("canOneFrameClipOW")
                            && World.On("canMirrorWrap") && items.Has(Id.MagicMirror)))));

        PrizeLocation.SetRequirements(Completing);
    }
}
