// From the generator of alttpr.com (sporchia/alttp_vt_randomizer), MIT License, Copyright (c) 2016 sporchia.
namespace Randomizer.Alttpr.Inverted;

internal class DarkWorldMire : Standard.DarkWorldMire
{
    public DarkWorldMire(World world) : base(world) { }

    public override void Initialize()
    {
        Entering = (locations, items) => items.CanFly(World)
                || (items.Has(Id.MagicMirror)
                    && World.GetRegion("South Light World").CanEnter(locations, items)) || (World.On("canBootsClip")
                    && items.Has(Id.PegasusBoots)) || (World.On("canOWYBA")
                    && items.HasABottle()) ||
                World.On("canOneFrameClipOW");
    }
}
