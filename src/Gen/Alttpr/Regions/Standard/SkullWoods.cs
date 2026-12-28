// From the generator of alttpr.com (sporchia/alttp_vt_randomizer), MIT License, Copyright (c) 2016 sporchia.
namespace Randomizer.Alttpr.Standard;

internal class SkullWoods : Region
{
    public SkullWoods(World world) : base(world)
    {
        Name = "Skull Woods";
        MapReveal = 0x0080;
        MusicAddresses = [0x155BA, 0x155BB, 0x155BC, 0x155BD, 0x15608, 0x15609, 0x1560A, 0x1560B];
        Own(Id.BigKey, Id.BigKeyD3, Id.Compass, Id.CompassD3, Id.Key, Id.KeyD3, Id.Map, Id.MapD3, Id.Crystal3);
        Boss = World.Bosses["Mothula"];

        Locations = new Places
        {
            new Location(Spot.BigChest, "Skull Woods - Big Chest", this, 0xE998),
            new Location(Spot.Chest, "Skull Woods - Big Key Chest", this, 0xE99E),
            new Location(Spot.Chest, "Skull Woods - Compass Chest", this, 0xE992),
            new Location(Spot.Chest, "Skull Woods - Map Chest", this, 0xE99B),
            new Location(Spot.Chest, "Skull Woods - Bridge Room", this, 0xE9FE),
            new Location(Spot.Chest, "Skull Woods - Pot Prison", this, 0xE9A1),
            new Location(Spot.Chest, "Skull Woods - Pinball Room", this, 0xE9C8),
            new Location(Spot.Drop, "Skull Woods - Boss", this, 0x180155),
            new Location(Spot.PrizeCrystal, "Skull Woods - Prize", this, null, 0x120A3, 0x53E7E, 0x53E7F, 0x180058, 0x180074, 0xC704),
        };

        PrizeLocation = Locations["Skull Woods - Prize"];
    }

    // Trinexx does not fit there
    public override bool CanPlaceBoss(string boss, string level = "top") => base.CanPlaceBoss(boss, level) && boss != "Trinexx";

    public override void Initialize()
    {
        Locations["Skull Woods - Pinball Room"].SetFillRules((item, locations, items) => !World.On("region.forceSkullWoodsKey") || item == World.Item(Id.KeyD3));

        Locations["Skull Woods - Big Chest"].SetRequirements((locations, items) => items.Has(Id.BigKeyD3))
            .SetAlwaysAllow((item, items) => World.Text("accessibility") != "locations" && item == World.Item(Id.BigKeyD3))
            .SetFillRules((item, locations, items) => World.Text("accessibility") != "locations" || item != World.Item(Id.BigKeyD3));

        Locations["Skull Woods - Bridge Room"].SetRequirements((locations, items) => items.Has(Id.FireRod) && (items.Has(Id.MoonPearl)
                || (World.On("canDungeonRevive") && items.Has(Id.PegasusBoots)
                    && (items.Has(Id.MagicMirror) || items.HasABottle()))));

        Completing = (locations, items) => Locations["Skull Woods - Boss"].CanAccess(items);

        Locations["Skull Woods - Boss"].SetRequirements((locations, items) => CanEnter(locations, items)
                && items.Has(Id.FireRod) && (items.Has(Id.MoonPearl)
                || (World.On("canDungeonRevive") && items.Has(Id.PegasusBoots)
                    && (items.Has(Id.MagicMirror) || items.HasABottle())))
                && (World.Text("mode.weapons") == "swordless" || items.HasSword())
                && items.Has(Id.KeyD3, 3)
                && Boss.CanBeat(items, locations)
                && (!World.On("region.wildCompasses") || items.Has(Id.CompassD3) || Locations["Skull Woods - Boss"].HasItem(World.Item(Id.CompassD3)))
                && (!World.On("region.wildMaps") || items.Has(Id.MapD3) || Locations["Skull Woods - Boss"].HasItem(World.Item(Id.MapD3))))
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
                && (item == World.Item(Id.CompassD3) || item == World.Item(Id.MapD3)));

        Entering = (locations, items) => items.Has(Id.RescueZelda)
                && (World.Text("itemPlacement") != "basic"
                    || ((World.Text("mode.weapons") == "swordless" || items.HasSword()) && items.HasHealth(7) && items.HasABottle()))
                && (World.On("canDungeonRevive") || items.Has(Id.MoonPearl)
                    || ((items.HasABottle() && World.On("canOWYBA"))
                        || (World.On("canBunnyRevive") && items.CanBunnyRevive(World))))
                && World.GetRegion("North West Dark World").CanEnter(locations, items);

        PrizeLocation.SetRequirements(Completing);
    }
}
