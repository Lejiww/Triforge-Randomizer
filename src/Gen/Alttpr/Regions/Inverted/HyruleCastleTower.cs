// From the generator of alttpr.com (sporchia/alttp_vt_randomizer), MIT License, Copyright (c) 2016 sporchia.
namespace Randomizer.Alttpr.Inverted;

internal class HyruleCastleTower : Standard.HyruleCastleTower
{
    public HyruleCastleTower(World world) : base(world) { }

    public override void Initialize()
    {
        base.Initialize();

        Entering = (locations, items) => items.CanKillMostThings(World, 8)
                && World.GetRegion("West Dark World Death Mountain").CanEnter(locations, items);
    }
}
