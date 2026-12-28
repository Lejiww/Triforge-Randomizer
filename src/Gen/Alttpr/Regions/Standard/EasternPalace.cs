// From the generator of alttpr.com (sporchia/alttp_vt_randomizer), MIT License, Copyright (c) 2016 sporchia.
namespace Randomizer.Alttpr.Standard;

internal class EasternPalace : Region
{
    public EasternPalace(World world) : base(world)
    {
        Name = "Eastern Palace";
        MapReveal = 0x2000;
        MusicAddresses = [0x1559A];
        Own(Id.BigKey, Id.BigKeyP1, Id.Compass, Id.CompassP1, Id.Key, Id.KeyP1, Id.Map, Id.MapP1, Id.PendantOfWisdom);
        Boss = World.Bosses["Armos Knights"];

        Locations = new Places
        {
            new Location(Spot.Chest, "Eastern Palace - Compass Chest", this, 0xE977),
            new Location(Spot.BigChest, "Eastern Palace - Big Chest", this, 0xE97D),
            new Location(Spot.Chest, "Eastern Palace - Cannonball Chest", this, 0xE9B3),
            new Location(Spot.Chest, "Eastern Palace - Big Key Chest", this, 0xE9B9),
            new Location(Spot.Chest, "Eastern Palace - Map Chest", this, 0xE9F5),
            new Location(Spot.Drop, "Eastern Palace - Boss", this, 0x180150),
            new Location(Spot.PrizePendant, "Eastern Palace - Prize", this, null, 0x1209D, 0x53E76, 0x53E77, 0x180052, 0x180070, 0xC6FE),
        };
        PrizeLocation = Locations["Eastern Palace - Prize"];
    }

    public override void Initialize()
    {
        Locations["Eastern Palace - Big Chest"].SetRequirements((locations, items) => items.Has(Id.BigKeyP1));

        Locations["Eastern Palace - Big Key Chest"].SetRequirements((locations, items) => items.Has(Id.Lamp, World.Number("item.require.Lamp", 1)));

        Completing = (locations, items) => Locations["Eastern Palace - Boss"].CanAccess(items);

        Locations["Eastern Palace - Boss"].SetRequirements((locations, items) => items.CanShootArrows(World)
                && (items.Has(Id.Lamp, World.Number("item.require.Lamp", 1))
                    || (World.Text("itemPlacement") == "advanced" && items.Has(Id.FireRod)))
                && items.Has(Id.BigKeyP1)
                && Boss.CanBeat(items, locations)
                && (!World.On("region.wildCompasses") || items.Has(Id.CompassP1) || Locations["Eastern Palace - Boss"].HasItem(World.Item(Id.CompassP1)))
                && (!World.On("region.wildMaps") || items.Has(Id.MapP1) || Locations["Eastern Palace - Boss"].HasItem(World.Item(Id.MapP1))))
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
                && (item == World.Item(Id.CompassP1) || item == World.Item(Id.MapP1)));

        Entering = (locations, items) => items.Has(Id.RescueZelda);

        PrizeLocation.SetRequirements(Completing);
    }
}
