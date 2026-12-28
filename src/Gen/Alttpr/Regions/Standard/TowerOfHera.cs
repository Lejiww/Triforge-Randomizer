// From the generator of alttpr.com (sporchia/alttp_vt_randomizer), MIT License, Copyright (c) 2016 sporchia.
namespace Randomizer.Alttpr.Standard;

internal class TowerOfHera : Region
{
    public TowerOfHera(World world) : base(world)
    {
        Name = "Tower Of Hera";
        MapReveal = 0x0020;
        MusicAddresses = [0x155C5, 0x1107A, 0x10B8C];
        Own(Id.BigKey, Id.BigKeyP3, Id.Compass, Id.CompassP3, Id.Key, Id.KeyP3, Id.Map, Id.MapP3, Id.PendantOfWisdom);
        Boss = World.Bosses["Moldorm"];

        Locations = new Places
        {
            new Location(Spot.Chest, "Tower of Hera - Big Key Chest", this, 0xE9E6),
            new Location(Spot.HeraBasement, "Tower of Hera - Basement Cage", this, 0x180162),
            new Location(Spot.Chest, "Tower of Hera - Map Chest", this, 0xE9AD),
            new Location(Spot.Chest, "Tower of Hera - Compass Chest", this, 0xE9FB),
            new Location(Spot.BigChest, "Tower of Hera - Big Chest", this, 0xE9F8),
            new Location(Spot.Drop, "Tower of Hera - Boss", this, 0x180152),
            new Location(Spot.PrizePendant, "Tower of Hera - Prize", this, null, 0x120A5, 0x53E78, 0x53E79, 0x18005A, 0x180071, 0xC706),
        };
        PrizeLocation = Locations["Tower of Hera - Prize"];
    }

    // (few bosses fit in its top room)
    public override bool CanPlaceBoss(string boss, string level = "top") => base.CanPlaceBoss(boss, level) && boss is not ("Armos Knights" or "Arrghus" or "Blind" or "Lanmolas" or "Trinexx");

    public override void Initialize()
    {
        Need main = (locations, items) => ((items.Has(Id.PegasusBoots) && World.On("canBootsClip"))
                || (World.On("canSuperSpeed") && items.CanSpinSpeed()))
                || World.On("canOneFrameClipOW")
                || ((items.Has(Id.MagicMirror) || (items.Has(Id.Hookshot) && items.Has(Id.Hammer)))
                    && World.GetRegion("West Death Mountain").CanEnter(locations, items));

        Need mire = (locations, items) => World.On("canOneFrameClipUW")
                && ((locations.ItemInLocations(World.Item(Id.BigKeyD6), [
                    "Misery Mire - Compass Chest",
                    "Misery Mire - Big Key Chest",
                ]) && items.Has(Id.KeyD6, 2))
                    || items.Has(Id.KeyD6, 3))
                && World.GetRegion("Misery Mire").CanEnter(locations, items);

        Locations["Tower of Hera - Big Key Chest"].SetRequirements((locations, items) => items.CanLightTorches() && items.Has(Id.KeyP3))
            .SetAlwaysAllow((item, items) => World.Text("accessibility") != "locations" && item == World.Item(Id.KeyP3))
            .SetFillRules((item, locations, items) => World.Text("accessibility") != "locations" || item != World.Item(Id.KeyP3));

        Locations["Tower of Hera - Compass Chest"].SetRequirements((locations, items) => (main(locations, items) && items.Has(Id.BigKeyP3))
                || mire(locations, items));

        Locations["Tower of Hera - Big Chest"].SetRequirements((locations, items) => (main(locations, items) && items.Has(Id.BigKeyP3))
                || (mire(locations, items) && (items.Has(Id.BigKeyP3) || items.Has(Id.BigKeyD6))));

        Completing = (locations, items) => Locations["Tower of Hera - Boss"].CanAccess(items);

        Locations["Tower of Hera - Boss"].SetRequirements((locations, items) => main(locations, items)
                && Boss.CanBeat(items, locations)
                && (items.Has(Id.BigKeyP3) || (mire(locations, items) && items.Has(Id.BigKeyD6)))
                && (!World.On("region.wildCompasses") || items.Has(Id.CompassP3) || Locations["Tower of Hera - Boss"].HasItem(World.Item(Id.CompassP3)))
                && (!World.On("region.wildMaps") || items.Has(Id.MapP3) || Locations["Tower of Hera - Boss"].HasItem(World.Item(Id.MapP3))))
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
                && (item == World.Item(Id.CompassP3) || item == World.Item(Id.MapP3)));

        Entering = (locations, items) => items.Has(Id.RescueZelda)
                && (main(locations, items)
                    || mire(locations, items));

        PrizeLocation.SetRequirements(Completing);
    }
}
