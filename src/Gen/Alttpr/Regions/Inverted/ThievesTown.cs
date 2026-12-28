// From the generator of alttpr.com (sporchia/alttp_vt_randomizer), MIT License, Copyright (c) 2016 sporchia.
namespace Randomizer.Alttpr.Inverted;

internal class ThievesTown : Standard.ThievesTown
{
    public ThievesTown(World world) : base(world) { }

    public override void Initialize()
    {
        base.Initialize();

        Entering = (locations, items) => (World.Text("itemPlacement") != "basic"
                || (
                    (World.Text("mode.weapons") == "swordless"
                        || items.HasSword())
                    && items.HasHealth(7)
                    && items.HasABottle()))
                && World.GetRegion("North West Dark World").CanEnter(locations, items);
    }
}
