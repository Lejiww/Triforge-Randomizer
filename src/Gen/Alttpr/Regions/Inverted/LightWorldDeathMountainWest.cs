// From the generator of alttpr.com (sporchia/alttp_vt_randomizer), MIT License, Copyright (c) 2016 sporchia.
namespace Randomizer.Alttpr.Inverted;

internal class LightWorldDeathMountainWest : Standard.LightWorldDeathMountainWest
{
    public LightWorldDeathMountainWest(World world) : base(world)
    {
        Locations.RemoveItem("Ether Tablet");
        Locations.RemoveItem("Spectacle Rock");
    }

    public override void Initialize()
    {
        Locations["Old Man"].SetRequirements((locations, items) => items.Has(Id.Lamp, World.Number("item.require.Lamp", 1)));

        Entering = (locations, items) => items.CanFly(World)
                || (items.CanLiftRocks()
                    && items.Has(Id.Lamp, World.Number("item.require.Lamp", 1))) || (World.On("canBootsClip")
                    && items.Has(Id.PegasusBoots)) ||
                World.On("canOneFrameClipOW")
                || (World.On("canOWYBA")
                    && items.HasABottle());
    }
}
