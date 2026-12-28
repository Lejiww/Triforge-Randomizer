// From the generator of alttpr.com (sporchia/alttp_vt_randomizer), MIT License, Copyright (c) 2016 sporchia.
namespace Randomizer.Alttpr.Inverted;

internal class SwampPalace : Standard.SwampPalace
{
    public SwampPalace(World world) : base(world) { }

    public override void Initialize()
    {
        base.Initialize();

        Need mire = (locations, items) => World.On("canOneFrameClipUW")
                && ((locations.ItemInLocations(World.Item(Id.BigKeyD6), [
                    "Misery Mire - Compass Chest",
                    "Misery Mire - Big Key Chest",
                ]) &&
                    items.Has(Id.KeyD6, 2)) || items.Has(Id.KeyD6, 3))
                && World.GetRegion("Misery Mire").CanEnter(locations, items);

        Need hera = (locations, items) => World.On("canOneFrameClipUW")
                && World.GetRegion("Tower of Hera").CanEnter(locations, items)
                && (items.Has(Id.BigKeyP3)
                    || (mire(locations, items) && items.Has(Id.BigKeyD6)));

        Locations["Swamp Palace - Entrance"].SetFillRules((item, locations, items) => World.On("region.wildKeys") || item == World.Item(Id.KeyD2)
                || mire(locations, items));

        Locations["Swamp Palace - Big Chest"].SetRequirements((locations, items) => (items.Has(Id.KeyD2) || mire(locations, items))
                && (items.Has(Id.Hammer)
                    || mire(locations, items) || hera(locations, items))
                && (items.Has(Id.BigKeyD2)
                    || (mire(locations, items) && items.Has(Id.BigKeyD6))
                    || (hera(locations, items) && items.Has(Id.BigKeyP3))))
            .SetAlwaysAllow((item, items) => World.Text("accessibility") != "locations" && item == World.Item(Id.BigKeyD2))
            .SetFillRules((item, locations, items) => World.Text("accessibility") != "locations" || item != World.Item(Id.BigKeyD2));

        Locations["Swamp Palace - Big Key Chest"].SetRequirements((locations, items) => (items.Has(Id.KeyD2) || mire(locations, items))
                && (items.Has(Id.Hammer)
                    || mire(locations, items) || hera(locations, items)));

        Locations["Swamp Palace - Map Chest"].SetRequirements((locations, items) => items.CanBombThings()
                && (items.Has(Id.KeyD2) || mire(locations, items)));

        Locations["Swamp Palace - West Chest"].SetRequirements((locations, items) => (items.Has(Id.KeyD2) || mire(locations, items))
                && (items.Has(Id.Hammer)
                    || mire(locations, items) || hera(locations, items)));

        Locations["Swamp Palace - Compass Chest"].SetRequirements((locations, items) => (items.Has(Id.KeyD2) || mire(locations, items))
                && (items.Has(Id.Hammer)
                    || mire(locations, items) || hera(locations, items)));

        Locations["Swamp Palace - Flooded Room - Left"].SetRequirements((locations, items) => items.Has(Id.Hookshot)
                && (items.Has(Id.KeyD2) || mire(locations, items))
                && (items.Has(Id.Hammer)
                    || mire(locations, items) || hera(locations, items)));

        Locations["Swamp Palace - Flooded Room - Right"].SetRequirements((locations, items) => items.Has(Id.Hookshot)
                && (items.Has(Id.KeyD2) || mire(locations, items))
                && (items.Has(Id.Hammer)
                    || mire(locations, items) || hera(locations, items)));

        Locations["Swamp Palace - Waterfall Room"].SetRequirements((locations, items) => items.Has(Id.Hookshot)
                && (items.Has(Id.KeyD2) || mire(locations, items))
                && (items.Has(Id.Hammer)
                    || mire(locations, items) || hera(locations, items)));

        Locations["Swamp Palace - Boss"].SetRequirements((locations, items) => items.Has(Id.Hookshot)
                && (items.Has(Id.KeyD2) || mire(locations, items))
                && (items.Has(Id.Hammer)
                    || mire(locations, items) || hera(locations, items))
                && Boss.CanBeat(items, locations)
                && (!World.On("region.wildCompasses")
                    || items.Has(Id.CompassD2)
                    || Locations["Swamp Palace - Boss"].HasItem(World.Item(Id.CompassD2))) && (!World.On("region.wildMaps")
                    || items.Has(Id.MapD2)
                    || Locations["Swamp Palace - Boss"].HasItem(World.Item(Id.MapD2))))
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
                && (item == World.Item(Id.CompassD2) || item == World.Item(Id.MapD2)));

        Entering = (locations, items) => items.Has(Id.Flippers)
                && (World.Text("itemPlacement") != "basic"
                    || ((World.Text("mode.weapons") == "swordless"
                        || items.HasSword())
                        && items.HasHealth(7)
                        && items.HasBottle()))
                && ((items.Has(Id.MoonPearl)
                    || (World.On("canOWYBA")
                        && items.HasABottle())
                    || (World.On("canBunnyRevive")
                        && items.CanBunnyRevive(World)))
                    || (World.On("canSuperBunny")
                        && items.Has(Id.MagicMirror)))
                && (items.Has(Id.MagicMirror)
                    || (World.On("canOneFrameClipUW")
                        && items.Has(Id.MoonPearl)
                        && (items.Has(Id.BigKeyP3) || items.Has(Id.BigKeyD6)) && mire(locations, items)
                        && locations["Old Man"].CanAccess(items)
                        && ((items.Has(Id.PegasusBoots) && World.On("canBootsClip"))
                            || (World.On("canSuperSpeed") && items.CanSpinSpeed())
                            || World.On("canOneFrameClipOW"))))
                && World.GetRegion("South Light World").CanEnter(locations, items);
    }
}
