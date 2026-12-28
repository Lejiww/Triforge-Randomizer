// From the generator of alttpr.com (sporchia/alttp_vt_randomizer), MIT License, Copyright (c) 2016 sporchia.
namespace Randomizer.Alttpr.Standard;

internal class ThievesTown : Region
{
    public ThievesTown(World world) : base(world)
    {
        Name = "Thieves Town";
        MapReveal = 0x0010;
        MusicAddresses = [0x155C6];
        Own(Id.BigKey, Id.BigKeyD4, Id.Compass, Id.CompassD4, Id.Key, Id.KeyD4, Id.Map, Id.MapD4, Id.Crystal4);
        Boss = World.Bosses["Blind"];

        Locations = new Places
        {
            new Location(Spot.Chest, "Thieves' Town - Attic", this, 0xEA0D),
            new Location(Spot.Chest, "Thieves' Town - Big Key Chest", this, 0xEA04),
            new Location(Spot.Chest, "Thieves' Town - Map Chest", this, 0xEA01),
            new Location(Spot.Chest, "Thieves' Town - Compass Chest", this, 0xEA07),
            new Location(Spot.Chest, "Thieves' Town - Ambush Chest", this, 0xEA0A),
            new Location(Spot.BigChest, "Thieves' Town - Big Chest", this, 0xEA10),
            new Location(Spot.Chest, "Thieves' Town - Blind's Cell", this, 0xEA13),
            new Location(Spot.Drop, "Thieves' Town - Boss", this, 0x180156),
            new Location(Spot.PrizeCrystal, "Thieves' Town - Prize", this, null, 0x120A6, 0x53E82, 0x53E83, 0x18005B, 0x180076, 0xC707),
        };
        PrizeLocation = Locations["Thieves' Town - Prize"];
    }

    public override void Initialize()
    {
        Locations["Thieves' Town - Attic"].SetRequirements((locations, items) => items.Has(Id.KeyD4) && items.Has(Id.BigKeyD4));

        Locations["Thieves' Town - Big Chest"].SetRequirements((locations, items) => {
            if (locations["Thieves' Town - Big Chest"].HasItem(World.Item(Id.KeyD4))) {
                return items.Has(Id.Hammer) && items.Has(Id.BigKeyD4);
            }

            return items.Has(Id.Hammer) && items.Has(Id.KeyD4) && items.Has(Id.BigKeyD4);
        })
            .SetAlwaysAllow((item, items) => World.Text("accessibility") != "locations" && item == World.Item(Id.KeyD4) && items.Has(Id.Hammer))
            .SetFillRules((item, locations, items) => World.Text("accessibility") != "locations" || item != World.Item(Id.KeyD4));

        Locations["Thieves' Town - Blind's Cell"].SetRequirements((locations, items) => items.Has(Id.BigKeyD4));

        Completing = (locations, items) => Locations["Thieves' Town - Boss"].CanAccess(items);

        Locations["Thieves' Town - Boss"].SetRequirements((locations, items) => CanEnter(locations, items)
                && items.Has(Id.KeyD4) && items.Has(Id.BigKeyD4)
                && Boss.CanBeat(items, locations)
                && (!World.On("region.wildCompasses") || items.Has(Id.CompassD4) || Locations["Thieves' Town - Boss"].HasItem(World.Item(Id.CompassD4)))
                && (!World.On("region.wildMaps") || items.Has(Id.MapD4) || Locations["Thieves' Town - Boss"].HasItem(World.Item(Id.MapD4))))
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
                && (item == World.Item(Id.CompassD4) || item == World.Item(Id.MapD4)));

        Entering = (locations, items) => items.Has(Id.RescueZelda)
                && (World.Text("itemPlacement") != "basic"
                    || ((World.Text("mode.weapons") == "swordless" || items.HasSword()) && items.HasHealth(7) && items.HasABottle()))
                && (items.Has(Id.MoonPearl)
                    || (items.HasABottle() && World.On("canOWYBA"))
                    || (World.On("canBunnyRevive") && items.CanSpinSpeed()))
                && World.GetRegion("North West Dark World").CanEnter(locations, items);

        PrizeLocation.SetRequirements(Completing);
    }
}
