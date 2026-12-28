// From the generator of alttpr.com (sporchia/alttp_vt_randomizer), MIT License, Copyright (c) 2016 sporchia.
namespace Randomizer.Alttpr.Inverted;

internal class DarkWorldDeathMountainWest : Standard.DarkWorldDeathMountainWest
{
    public DarkWorldDeathMountainWest(World world) : base(world)
    {
        // (the site means to close the fairy of the mountain, but it stays among the caves that may sell)
    }

    public override void Initialize()
    {
        Locations["Spike Cave"].SetRequirements((locations, items) => items.Has(Id.Hammer)
                && items.CanLiftRocks()
                && (
                    (items.CanExtendMagic()
                        && items.Has(Id.Cape)) || (
                        (!World.On("region.cantTakeDamage")
                            || items.CanExtendMagic()) &&
                        items.Has(Id.CaneOfByrna))));

        Entering = (locations, items) => items.CanFly(World)
                || (items.CanLiftRocks()
                    && items.Has(Id.Lamp, World.Number("item.require.Lamp", 1))) || (World.On("canBootsClip")
                    && items.Has(Id.PegasusBoots)) || (World.On("canOWYBA")
                    && items.HasABottle()) ||
                World.On("canOneFrameClipOW");
    }
}
