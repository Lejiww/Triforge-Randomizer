// From the generator of alttpr.com (sporchia/alttp_vt_randomizer), MIT License, Copyright (c) 2016 sporchia.
namespace Randomizer.Alttpr.Inverted;

internal class TurtleRock : Standard.TurtleRock
{
    public TurtleRock(World world) : base(world) { }

    private bool CanReachTop(Places locations, Items items)
    {
        return items.Has(Id.CaneOfSomaria)
            && (EnterTop(locations, items)
                || (EnterMiddle(locations, items)
                    && items.Has(Id.KeyD7, 4)) || (EnterBottom(locations, items)
                    && items.Has(Id.Lamp, World.Number("item.require.Lamp", 1))
                    && items.Has(Id.KeyD7, 4)));
    }

    private bool CanReachMiddle(Places locations, Items items)
    {
        return EnterMiddle(locations, items)
            || (EnterTop(locations, items)
                && items.Has(Id.KeyD7, AccountForWastingKeyOnTrinexxDoor(2, 3))) || (EnterBottom(locations, items)
                && items.Has(Id.Lamp, World.Number("item.require.Lamp", 1))
                && items.Has(Id.CaneOfSomaria));
    }

    private bool CanReachBottom(Places locations, Items items)
    {
        return EnterBottom(locations, items)
            || (
                (EnterTop(locations, items)
                    || EnterMiddle(locations, items))
                && items.Has(Id.Lamp, World.Number("item.require.Lamp", 1))
                && items.Has(Id.CaneOfSomaria)
                && items.Has(Id.BigKeyD7)
                && items.Has(Id.KeyD7, 3));
    }

    private int AccountForWastingKeyOnTrinexxDoor(int withoutWaste, int withWaste)
    {
        if (World.On("turtlerock.wastekey")) {
            return withoutWaste;
        }
        return withWaste;
    }

    private bool EnterTop(Places locations, Items items)
    {
        return ((locations["Turtle Rock Medallion"].HasItem(World.Item(Id.Bombos))
            && items.Has(Id.Bombos)) || (locations["Turtle Rock Medallion"].HasItem(World.Item(Id.Ether))
            && items.Has(Id.Ether)) || (locations["Turtle Rock Medallion"].HasItem(World.Item(Id.Quake))
            && items.Has(Id.Quake))) && (World.Text("mode.weapons") == "swordless"
            || items.HasSword())
            && items.Has(Id.CaneOfSomaria)
            && World.GetRegion("East Dark World Death Mountain").CanEnter(locations, items);
    }

    private bool EnterMiddle(Places locations, Items items)
    {
        return World.GetRegion("East Death Mountain").CanEnter(locations, items)
            && items.Has(Id.MagicMirror)
            || (World.GetRegion("East Dark World Death Mountain").CanEnter(locations, items)
                && World.On("canSuperSpeed")
                && items.CanSpinSpeed());
    }

    private bool EnterBottom(Places locations, Items items)
    {
        return items.Has(Id.MagicMirror)
            && World.GetRegion("East Death Mountain").CanEnter(locations, items);
    }

    public override void Initialize()
    {
        Locations["Turtle Rock - Chain Chomps"].SetRequirements((locations, items) => (EnterTop(locations, items)
                && items.Has(Id.CaneOfSomaria)
                && items.Has(Id.KeyD7, AccountForWastingKeyOnTrinexxDoor(1, 2))) ||
                EnterMiddle(locations, items));

        Locations["Turtle Rock - Roller Room - Left"].SetRequirements((locations, items) => items.Has(Id.FireRod)
                && CanReachTop(locations, items));

        Locations["Turtle Rock - Roller Room - Right"].SetRequirements((locations, items) => items.Has(Id.FireRod)
                && CanReachTop(locations, items));

        Locations["Turtle Rock - Compass Chest"].SetRequirements((locations, items) => CanReachTop(locations, items));

        Locations["Turtle Rock - Big Chest"].SetRequirements((locations, items) => items.Has(Id.BigKeyD7)
                && CanReachMiddle(locations, items)
                && (items.Has(Id.Hookshot)
                    || items.Has(Id.CaneOfSomaria)))
            .SetFillRules((item, locations, items) => item != World.Item(Id.BigKeyD7));

        Locations["Turtle Rock - Big Key Chest"].SetRequirements((locations, items) => {
            return CanReachMiddle(locations, items)
                && (items.Has(Id.KeyD7, 4)
                    || Locations["Turtle Rock - Big Key Chest"].HasItem(World.Item(Id.KeyD7)));
        })
            .SetAlwaysAllow((item, items) => item == World.Item(Id.KeyD7))
            .SetFillRules((item, locations, items) => World.Text("accessibility") != "locations" || item != World.Item(Id.KeyD7));

        Locations["Turtle Rock - Crystaroller Room"].SetRequirements((locations, items) => (items.Has(Id.BigKeyD7)
                && CanReachMiddle(locations, items)) || (EnterBottom(locations, items)
                && items.Has(Id.Lamp, World.Number("item.require.Lamp", 1))
                && items.Has(Id.CaneOfSomaria)));

        Locations["Turtle Rock - Eye Bridge - Bottom Left"].SetRequirements((locations, items) => CanReachBottom(locations, items)
                && (World.Text("itemPlacement") != "basic"
                    || items.Has(Id.Cape)
                    || items.Has(Id.CaneOfByrna)
                    || (World.Number("item.overflow.count.Shield", 3) >= 3
                        && items.CanBlockLasers())));

        Locations["Turtle Rock - Eye Bridge - Bottom Right"].SetRequirements((locations, items) => CanReachBottom(locations, items)
                && (World.Text("itemPlacement") != "basic"
                    || items.Has(Id.Cape)
                    || items.Has(Id.CaneOfByrna)
                    || (World.Number("item.overflow.count.Shield", 3) >= 3
                        && items.CanBlockLasers())));

        Locations["Turtle Rock - Eye Bridge - Top Left"].SetRequirements((locations, items) => CanReachBottom(locations, items)
                && (World.Text("itemPlacement") != "basic"
                    || items.Has(Id.Cape)
                    || items.Has(Id.CaneOfByrna)
                    || (World.Number("item.overflow.count.Shield", 3) >= 3
                        && items.CanBlockLasers())));

        Locations["Turtle Rock - Eye Bridge - Top Right"].SetRequirements((locations, items) => CanReachBottom(locations, items)
                && (World.Text("itemPlacement") != "basic"
                    || items.Has(Id.Cape)
                    || items.Has(Id.CaneOfByrna)
                    || (World.Number("item.overflow.count.Shield", 3) >= 3
                        && items.CanBlockLasers())));

        Completing = (locations, items) => Locations["Turtle Rock - Boss"].CanAccess(items);

        Locations["Turtle Rock - Boss"].SetRequirements((locations, items) => CanReachBottom(locations, items)
                && items.Has(Id.KeyD7, 4)
                && items.Has(Id.BigKeyD7)
                && items.Has(Id.CaneOfSomaria)
                && Boss.CanBeat(items, locations)
                && (!World.On("region.wildCompasses")
                    || items.Has(Id.CompassD7)
                    || Locations["Turtle Rock - Boss"].HasItem(World.Item(Id.CompassD7)))
                && (!World.On("region.wildMaps")
                    || items.Has(Id.MapD7)
                    || Locations["Turtle Rock - Boss"].HasItem(World.Item(Id.MapD7))))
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
                && (item == World.Item(Id.CompassD7) || item == World.Item(Id.MapD7)));

        Entering = (locations, items) => (World.Text("itemPlacement") != "basic"
                || (
                    (World.Text("mode.weapons") == "swordless"
                        || items.HasSword(2))
                    && items.HasHealth(12)
                    && (items.HasBottle(2)
                        || items.HasArmor()))) && (EnterTop(locations, items)
                || EnterMiddle(locations, items)
                || EnterBottom(locations, items));

        PrizeLocation.SetRequirements(Completing);
    }
}
