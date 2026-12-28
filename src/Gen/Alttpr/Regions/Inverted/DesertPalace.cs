// From the generator of alttpr.com (sporchia/alttp_vt_randomizer), MIT License, Copyright (c) 2016 sporchia.
namespace Randomizer.Alttpr.Inverted;

internal class DesertPalace : Standard.DesertPalace
{
    public DesertPalace(World world) : base(world) { }

    public override void Initialize()
    {
        base.Initialize();

        Need main = (locations, items) => items.Has(Id.BookOfMudora)
                && World.GetRegion("South Light World").CanEnter(locations, items);

        Need side = (locations, items) => World.On("canOneFrameClipOW")
                || (
                    (items.Has(Id.MoonPearl)
                        || (World.On("canOWYBA")
                            && items.HasABottle()) || (World.On("canBunnyRevive")
                            && items.CanBunnyRevive(World))) && (
                        (World.On("canBootsClip")
                            && items.Has(Id.PegasusBoots)))) &&
                World.GetRegion("South Light World").CanEnter(locations, items);

        Need thieves = (locations, items) => World.GetRegion("Thieves Town").CanEnter(locations, items)
                && items.Has(Id.KeyD4)
                && items.Has(Id.BigKeyD4)
                && World.On("canOneFrameClipUW");

        Locations["Desert Palace - Big Key Chest"].SetRequirements((locations, items) => items.Has(Id.KeyP2) && items.CanKillMostThings(World)
                && (items.Has(Id.MoonPearl)
                    || World.On("canDungeonRevive")
                    || (World.On("canBunnyRevive")
                        && items.CanBunnyRevive(World)) || (World.On("canOWYBA")
                        && items.HasABottle()) || items.HasSword()));

        Locations["Desert Palace - Boss"].SetRequirements((locations, items) => CanEnter(locations, items)
                && (
                    (items.Has(Id.MoonPearl)
                        || (World.On("canBunnyRevive")
                            && items.CanBunnyRevive(World)) || (World.On("canOWYBA")
                            && items.HasABottle())) || (World.On("canOneFrameClipOW")
                        && World.On("canDungeonRevive")))
                && (items.CanLiftRocks() || (World.On("canBootsClip")
                    && items.Has(Id.PegasusBoots)) || World.On("canOneFrameClipOW"))
                && items.CanLightTorches()
                && items.Has(Id.BigKeyP2)
                && items.Has(Id.KeyP2)
                && Boss.CanBeat(items, locations)
                && (!World.On("region.wildCompasses")
                    || items.Has(Id.CompassP2)
                    || Locations["Desert Palace - Boss"].HasItem(World.Item(Id.CompassP2)))
                && (!World.On("region.wildMaps")
                    || items.Has(Id.MapP2)
                    || Locations["Desert Palace - Boss"].HasItem(World.Item(Id.MapP2))));

        // (the book works for the bunny too)
        Entering = (locations, items) => (World.On("canDungeonRevive")
                || (World.On("canSuperBunny")
                    && items.Has(Id.MagicMirror)) || (World.On("canBunnyRevive")
                    && items.CanBunnyRevive(World)) || (World.On("canOWYBA")
                    && items.HasABottle()) ||
                items.Has(Id.MoonPearl)) && (main(locations, items)
                || side(locations, items)
                || thieves(locations, items));
    }
}
