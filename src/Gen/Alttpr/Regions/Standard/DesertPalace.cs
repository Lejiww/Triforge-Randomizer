// From the generator of alttpr.com (sporchia/alttp_vt_randomizer), MIT License, Copyright (c) 2016 sporchia.
namespace Randomizer.Alttpr.Standard;

internal class DesertPalace : Region
{
    public DesertPalace(World world) : base(world)
    {
        Name = "Desert Palace";
        MapReveal = 0x1000;
        MusicAddresses = [0x1559B, 0x1559C, 0x1559D, 0x1559E];
        Own(Id.BigKey, Id.BigKeyP2, Id.Compass, Id.CompassP2, Id.Key, Id.KeyP2, Id.Map, Id.MapP2, Id.PendantOfPower);
        Boss = World.Bosses["Lanmolas"];

        Locations = new Places
        {
            new Location(Spot.BigChest, "Desert Palace - Big Chest", this, 0xE98F),
            new Location(Spot.Chest, "Desert Palace - Map Chest", this, 0xE9B6),
            new Location(Spot.Dash, "Desert Palace - Torch", this, 0x180160),
            new Location(Spot.Chest, "Desert Palace - Big Key Chest", this, 0xE9C2),
            new Location(Spot.Chest, "Desert Palace - Compass Chest", this, 0xE9CB),
            new Location(Spot.Drop, "Desert Palace - Boss", this, 0x180151),
            new Location(Spot.PrizePendant, "Desert Palace - Prize", this, null, 0x1209E, 0x53E7A, 0x53E7B, 0x180053, 0x180072, 0xC6FF),
        };
        PrizeLocation = Locations["Desert Palace - Prize"];
    }

    public override void Initialize()
    {
        Locations["Desert Palace - Big Chest"].SetRequirements((locations, items) => items.Has(Id.BigKeyP2));

        Locations["Desert Palace - Big Key Chest"].SetRequirements((locations, items) => items.Has(Id.KeyP2) && items.CanKillMostThings(World));

        Locations["Desert Palace - Compass Chest"].SetRequirements((locations, items) => items.Has(Id.KeyP2));

        Locations["Desert Palace - Torch"].SetRequirements((locations, items) => items.Has(Id.PegasusBoots));

        Completing = (locations, items) => Locations["Desert Palace - Boss"].CanAccess(items);

        Locations["Desert Palace - Boss"].SetRequirements((locations, items) => CanEnter(locations, items)
                && (items.CanLiftRocks()
                    || (World.On("canBootsClip") && items.Has(Id.PegasusBoots))
                    || (World.On("canSuperSpeed") && items.CanSpinSpeed())
                    || World.On("canOneFrameClipOW")
                    || (items.Has(Id.MagicMirror) && World.GetRegion("Mire").CanEnter(locations, items)))
                && items.CanLightTorches()
                && items.Has(Id.BigKeyP2) && items.Has(Id.KeyP2)
                && Boss.CanBeat(items, locations)
                && (!World.On("region.wildCompasses") || items.Has(Id.CompassP2) || Locations["Desert Palace - Boss"].HasItem(World.Item(Id.CompassP2)))
                && (!World.On("region.wildMaps") || items.Has(Id.MapP2) || Locations["Desert Palace - Boss"].HasItem(World.Item(Id.MapP2))))
            .SetFillRules((item, locations, items) => {
            if (
                !World.On("region.bossNormalLocation", true)
                && (item.Is(Kind.Key) || item.Is(Kind.BigKey)
                    || item.Is(Kind.Map) || item.Is(Kind.Compass))
            ) {
                return false;
            }
            return item != World.Item(Id.KeyP2) && item != World.Item(Id.BigKeyP2);
        })
            .SetAlwaysAllow((item, items) => World.On("region.bossNormalLocation", true)
                && (item == World.Item(Id.CompassP2) || item == World.Item(Id.MapP2)));

        Entering = (locations, items) => items.Has(Id.RescueZelda)
                && (items.Has(Id.BookOfMudora)
                    || (World.On("canBootsClip") && items.Has(Id.PegasusBoots))
                    || World.On("canOneFrameClipOW")
                    || (items.Has(Id.MagicMirror) && World.GetRegion("Mire").CanEnter(locations, items)));

        PrizeLocation.SetRequirements(Completing);
    }
}
