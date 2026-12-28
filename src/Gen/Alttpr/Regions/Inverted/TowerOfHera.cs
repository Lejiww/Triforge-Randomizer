// From the generator of alttpr.com (sporchia/alttp_vt_randomizer), MIT License, Copyright (c) 2016 sporchia.
namespace Randomizer.Alttpr.Inverted;

internal class TowerOfHera : Standard.TowerOfHera
{
    public TowerOfHera(World world) : base(world) { }

    public override void Initialize()
    {
        base.Initialize();

        Need main = (locations, items) => (World.GetRegion("East Death Mountain").CanEnter(locations, items)
                && items.Has(Id.MoonPearl)
                && items.Has(Id.Hammer)) || (World.GetRegion("West Death Mountain").CanEnter(locations, items)
                    && (((items.Has(Id.MoonPearl)
                        || (World.On("canOWYBA") && items.HasBottle(2))
                            || (((World.On("canOWYBA") && items.HasABottle())
                            || (World.On("canBunnyRevive") && items.CanBunnyRevive(World)))
                                && ((World.On("canBootsClip") && items.Has(Id.PegasusBoots))
                                    || World.On("canOneFrameClipOW"))))
                            && (World.On("canOneFrameClipOW")
                                || (World.On("canSuperSpeed") && items.CanSpinSpeed())
                                || (World.On("canBootsClip") && items.Has(Id.PegasusBoots))))
                        || (World.On("canOneFrameClipOW") && items.HasSword()
                            && World.On("canSuperBunny") && items.Has(Id.MagicMirror))));

        Need mire = (locations, items) => World.On("canOneFrameClipUW")
                && (
                    (locations.ItemInLocations(World.Item(Id.BigKeyD6), [
                        "Misery Mire - Compass Chest",
                        "Misery Mire - Big Key Chest",
                    ]) &&
                        items.Has(Id.KeyD6, 2)) || items.Has(Id.KeyD6, 3)) &&
                World.GetRegion("Misery Mire").CanEnter(locations, items);

        Locations["Tower of Hera - Big Key Chest"].SetRequirements((locations, items) => items.CanLightTorches()
                && ((items.Has(Id.KeyP3)
                    && (items.Has(Id.MoonPearl) || (World.On("canOWYBA")
                    && items.HasABottle()) || (World.On("canBunnyRevive")
                    && items.CanBunnyRevive(World)))) || mire(locations, items)))
            .SetAlwaysAllow((item, items) => World.Text("accessibility") != "locations" && item == World.Item(Id.KeyP3))
            .SetFillRules((item, locations, items) => World.Text("accessibility") != "locations" || item != World.Item(Id.KeyP3));

        Locations["Tower of Hera - Compass Chest"].SetRequirements((locations, items) => (main(locations, items)
                && items.Has(Id.BigKeyP3)) ||
                mire(locations, items));

        Locations["Tower of Hera - Big Chest"].SetRequirements((locations, items) => (main(locations, items)
                && items.Has(Id.BigKeyP3)) || (mire(locations, items)
                && (items.Has(Id.BigKeyP3)
                    || items.Has(Id.BigKeyD6))));

        Locations["Tower of Hera - Boss"].SetRequirements((locations, items) => main(locations, items)
                && Boss.CanBeat(items, locations)
                && (items.Has(Id.BigKeyP3) || (mire(locations, items) && items.Has(Id.BigKeyD6)))
                && (!World.On("region.wildCompasses")
                    || items.Has(Id.CompassP3)
                    || Locations["Tower of Hera - Boss"].HasItem(World.Item(Id.CompassP3))) && (!World.On("region.wildMaps")
                    || items.Has(Id.MapP3)
                    || Locations["Tower of Hera - Boss"].HasItem(World.Item(Id.MapP3))))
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

        Entering = (locations, items) => (main(locations, items)
                || mire(locations, items));
    }
}
