// From the generator of alttpr.com (sporchia/alttp_vt_randomizer), MIT License, Copyright (c) 2016 sporchia.
namespace Randomizer.Alttpr.Standard;

internal class TurtleRock : Region
{
    public TurtleRock(World world) : base(world)
    {
        Name = "Turtle Rock";
        MapReveal = 0x0008;
        MusicAddresses = [0x155C7, 0x155A7, 0x155AA, 0x155AB];
        Own(Id.BigKey, Id.BigKeyD7, Id.Compass, Id.CompassD7, Id.Key, Id.KeyD7, Id.Map, Id.MapD7, Id.Crystal7);
        Boss = World.Bosses["Trinexx"];

        Locations = new Places
        {
            new Location(Spot.Chest, "Turtle Rock - Chain Chomps", this, 0xEA16),
            new Location(Spot.Chest, "Turtle Rock - Compass Chest", this, 0xEA22),
            new Location(Spot.Chest, "Turtle Rock - Roller Room - Left", this, 0xEA1C),
            new Location(Spot.Chest, "Turtle Rock - Roller Room - Right", this, 0xEA1F),
            new Location(Spot.BigChest, "Turtle Rock - Big Chest", this, 0xEA19),
            new Location(Spot.Chest, "Turtle Rock - Big Key Chest", this, 0xEA25),
            new Location(Spot.Chest, "Turtle Rock - Crystaroller Room", this, 0xEA34),
            new Location(Spot.Chest, "Turtle Rock - Eye Bridge - Bottom Left", this, 0xEA31),
            new Location(Spot.Chest, "Turtle Rock - Eye Bridge - Bottom Right", this, 0xEA2E),
            new Location(Spot.Chest, "Turtle Rock - Eye Bridge - Top Left", this, 0xEA2B),
            new Location(Spot.Chest, "Turtle Rock - Eye Bridge - Top Right", this, 0xEA28),
            new Location(Spot.Drop, "Turtle Rock - Boss", this, 0x180159),
            new Location(Spot.PrizeCrystal, "Turtle Rock - Prize", this, null, 0x120A7, 0x53E80, 0x53E81, 0x18005C, 0x180075, 0xC708),
        };
        PrizeLocation = Locations["Turtle Rock - Prize"];
    }

    public override void Initialize()
    {
        Need upper = (locations, items) => ((locations["Turtle Rock Medallion"].HasItem(World.Item(Id.Bombos)) && items.Has(Id.Bombos))
                || (locations["Turtle Rock Medallion"].HasItem(World.Item(Id.Ether)) && items.Has(Id.Ether))
                || (locations["Turtle Rock Medallion"].HasItem(World.Item(Id.Quake)) && items.Has(Id.Quake)))
                && (World.Text("mode.weapons") == "swordless" || items.HasSword())
                && (items.Has(Id.MoonPearl)
                    || (World.On("canOWYBA") && items.HasABottle()
                        && ((World.On("canBootsClip") && items.Has(Id.PegasusBoots))
                            || World.On("canOneFrameClipOW"))))
                && items.Has(Id.CaneOfSomaria)
                && ((items.Has(Id.Hammer) && items.CanLiftDarkRocks()
                    && World.GetRegion("East Death Mountain").CanEnter(locations, items))
                    || ((World.On("canBootsClip") && items.Has(Id.PegasusBoots))
                        || World.On("canOneFrameClipOW")));

        Need middle = (locations, items) => (((World.On("canMirrorClip") && items.Has(Id.MagicMirror))
                && (items.Has(Id.MoonPearl) || World.On("canDungeonRevive")))
                || ((World.On("canBootsClip") && items.Has(Id.PegasusBoots))
                    && ((World.On("canOWYBA") && items.HasABottle()) || items.Has(Id.MoonPearl)))
                || (World.On("canSuperSpeed") && items.Has(Id.MoonPearl) && items.CanSpinSpeed())
                || (World.On("canOneFrameClipOW") && (World.On("canDungeonRevive")
                    || items.Has(Id.MoonPearl) || (World.On("canOWYBA") && items.HasABottle()))))
                && (items.Has(Id.PegasusBoots) || items.Has(Id.CaneOfSomaria) || items.Has(Id.Hookshot)
                    || !World.On("region.cantTakeDamage")
                    || items.Has(Id.Cape) || items.Has(Id.CaneOfByrna))
                && World.GetRegion("East Dark World Death Mountain").CanEnter(locations, items);

        Need lower = (locations, items) => World.On("canMirrorWrap") && items.Has(Id.MagicMirror)
                && (items.Has(Id.MoonPearl)
                    || (World.On("canOWYBA") && items.HasABottle()))
                && ((((World.On("canBootsClip") && items.Has(Id.PegasusBoots)) || World.On("canOneFrameClipOW"))
                    && World.GetRegion("West Death Mountain").CanEnter(locations, items))
                    || ((World.On("canSuperSpeed") && items.CanSpinSpeed())
                        && World.GetRegion("East Dark World Death Mountain").CanEnter(locations, items)));

        Locations["Turtle Rock - Chain Chomps"].SetRequirements((locations, items) => (upper(locations, items) && items.Has(Id.KeyD7))
                || middle(locations, items)
                || (lower(locations, items) && items.Has(Id.Lamp, World.Number("item.require.Lamp", 1)) && items.Has(Id.CaneOfSomaria)));

        Locations["Turtle Rock - Roller Room - Left"].SetRequirements((locations, items) => items.Has(Id.FireRod) && items.Has(Id.CaneOfSomaria)
                && (upper(locations, items)
                    || (middle(locations, items) && ((locations.ItemInLocations(World.Item(Id.BigKeyD7), [
                        "Turtle Rock - Roller Room - Right",
                        "Turtle Rock - Compass Chest",
                    ]) && items.Has(Id.KeyD7, 2))
                        || items.Has(Id.KeyD7, 4)))
                    || (lower(locations, items) && items.Has(Id.Lamp, World.Number("item.require.Lamp", 1)) && items.Has(Id.KeyD7, 4))));

        Locations["Turtle Rock - Roller Room - Right"].SetRequirements((locations, items) => items.Has(Id.FireRod) && items.Has(Id.CaneOfSomaria)
                && (upper(locations, items)
                    || (middle(locations, items) && ((locations.ItemInLocations(World.Item(Id.BigKeyD7), [
                        "Turtle Rock - Roller Room - Left",
                        "Turtle Rock - Compass Chest",
                    ]) && items.Has(Id.KeyD7, 2))
                        || items.Has(Id.KeyD7, 4)))
                    || (lower(locations, items) && items.Has(Id.Lamp, World.Number("item.require.Lamp", 1)) && items.Has(Id.KeyD7, 4))));

        Locations["Turtle Rock - Compass Chest"].SetRequirements((locations, items) => items.Has(Id.CaneOfSomaria)
                && (upper(locations, items)
                    || (middle(locations, items) && ((locations.ItemInLocations(World.Item(Id.BigKeyD7), [
                        "Turtle Rock - Roller Room - Left",
                        "Turtle Rock - Roller Room - Right",
                    ]) && items.Has(Id.KeyD7, 2))
                        || items.Has(Id.KeyD7, 4)))
                    || (lower(locations, items) && items.Has(Id.Lamp, World.Number("item.require.Lamp", 1)) && items.Has(Id.KeyD7, 4))));

        Locations["Turtle Rock - Big Chest"].SetRequirements((locations, items) => items.Has(Id.BigKeyD7)
                && ((upper(locations, items) && items.Has(Id.KeyD7, 2))
                    || (middle(locations, items) && (items.Has(Id.Hookshot) || items.Has(Id.CaneOfSomaria)))
                    || (lower(locations, items) && items.Has(Id.Lamp, World.Number("item.require.Lamp", 1)) && items.Has(Id.CaneOfSomaria))))
            .SetFillRules((item, locations, items) => item != World.Item(Id.BigKeyD7));

        Locations["Turtle Rock - Big Key Chest"].SetRequirements((locations, items) => {
            if (!locations["Turtle Rock - Big Key Chest"].HasItem(World.Item(Id.BigKeyD7)) && World.On("region.wildKeys")) {
                return locations["Turtle Rock - Big Key Chest"].HasItem(World.Item(Id.KeyD7)) ? items.Has(Id.KeyD7, 3) : items.Has(Id.KeyD7, 4);
            }
            return items.Has(Id.KeyD7, 2);
        })
            .SetAlwaysAllow((item, items) => World.Text("accessibility") != "locations" && item == World.Item(Id.KeyD7) && items.Has(Id.KeyD7, 3))
            .SetFillRules((item, locations, items) => World.Text("accessibility") != "locations" || item != World.Item(Id.KeyD7));

        Locations["Turtle Rock - Crystaroller Room"].SetRequirements((locations, items) => (items.Has(Id.BigKeyD7) && ((upper(locations, items) && items.Has(Id.KeyD7, 2))
                    || middle(locations, items)))
                || (lower(locations, items) && items.Has(Id.Lamp, World.Number("item.require.Lamp", 1)) && items.Has(Id.CaneOfSomaria)));

        Locations["Turtle Rock - Eye Bridge - Bottom Left"].SetRequirements((locations, items) => (lower(locations, items)
                || ((upper(locations, items) || middle(locations, items)) &&
                    items.Has(Id.Lamp, World.Number("item.require.Lamp", 1)) && items.Has(Id.CaneOfSomaria) && items.Has(Id.BigKeyD7) && items.Has(Id.KeyD7, 3)))
                && (World.Text("itemPlacement") != "basic" || items.Has(Id.Cape) || items.Has(Id.CaneOfByrna)
                    || (World.Number("item.overflow.count.Shield", 3) >= 3 && items.CanBlockLasers())));

        Locations["Turtle Rock - Eye Bridge - Bottom Right"].SetRequirements((locations, items) => (lower(locations, items)
                || ((upper(locations, items) || middle(locations, items)) &&
                    items.Has(Id.Lamp, World.Number("item.require.Lamp", 1)) && items.Has(Id.CaneOfSomaria) && items.Has(Id.BigKeyD7) && items.Has(Id.KeyD7, 3)))
                && (World.Text("itemPlacement") != "basic" || items.Has(Id.Cape) || items.Has(Id.CaneOfByrna)
                    || (World.Number("item.overflow.count.Shield", 3) >= 3 && items.CanBlockLasers())));

        Locations["Turtle Rock - Eye Bridge - Top Left"].SetRequirements((locations, items) => (lower(locations, items)
                || ((upper(locations, items) || middle(locations, items)) &&
                    items.Has(Id.Lamp, World.Number("item.require.Lamp", 1)) && items.Has(Id.CaneOfSomaria) && items.Has(Id.BigKeyD7) && items.Has(Id.KeyD7, 3)))
                && (World.Text("itemPlacement") != "basic" || items.Has(Id.Cape) || items.Has(Id.CaneOfByrna)
                    || (World.Number("item.overflow.count.Shield", 3) >= 3 && items.CanBlockLasers())));

        Locations["Turtle Rock - Eye Bridge - Top Right"].SetRequirements((locations, items) => (lower(locations, items)
                || ((upper(locations, items) || middle(locations, items)) &&
                    items.Has(Id.Lamp, World.Number("item.require.Lamp", 1)) && items.Has(Id.CaneOfSomaria) && items.Has(Id.BigKeyD7) && items.Has(Id.KeyD7, 3)))
                && (World.Text("itemPlacement") != "basic" || items.Has(Id.Cape) || items.Has(Id.CaneOfByrna)
                    || (World.Number("item.overflow.count.Shield", 3) >= 3 && items.CanBlockLasers())));

        Completing = (locations, items) => Locations["Turtle Rock - Boss"].CanAccess(items);

        Locations["Turtle Rock - Boss"].SetRequirements((locations, items) => CanEnter(locations, items)
                && items.Has(Id.KeyD7, 4)
                && ((World.On("canMirrorWrap") && items.Has(Id.MagicMirror)
                    && (items.Has(Id.MoonPearl)
                        || (World.On("canOWYBA") && items.HasABottle()))
                    && ((((World.On("canBootsClip") && items.Has(Id.PegasusBoots)) || World.On("canOneFrameClipOW"))
                        && World.GetRegion("West Death Mountain").CanEnter(locations, items))
                        || ((World.On("canSuperSpeed") && items.CanSpinSpeed())
                            && World.GetRegion("East Dark World Death Mountain").CanEnter(locations, items))))
                    || items.Has(Id.Lamp, World.Number("item.require.Lamp", 1)))
                && items.Has(Id.BigKeyD7) && items.Has(Id.CaneOfSomaria)
                && Boss.CanBeat(items, locations)
                && (!World.On("region.wildCompasses") || items.Has(Id.CompassD7) || Locations["Turtle Rock - Boss"].HasItem(World.Item(Id.CompassD7)))
                && (!World.On("region.wildMaps") || items.Has(Id.MapD7) || Locations["Turtle Rock - Boss"].HasItem(World.Item(Id.MapD7))))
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

        Entering = (locations, items) => items.Has(Id.RescueZelda)
                && (World.Text("itemPlacement") != "basic"
                    || ((World.Text("mode.weapons") == "swordless" || items.HasSword(2)) && items.HasHealth(12) && (items.HasBottle(2) || items.HasArmor())))
                && (lower(locations, items)
                    || middle(locations, items)
                    || upper(locations, items));

        PrizeLocation.SetRequirements(Completing);
    }
}
