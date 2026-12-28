// From the generator of alttpr.com (sporchia/alttp_vt_randomizer), MIT License, Copyright (c) 2016 sporchia.
namespace Randomizer.Alttpr.Inverted;

internal class PalaceOfDarkness : Standard.PalaceOfDarkness
{
    public PalaceOfDarkness(World world) : base(world) { }

    public override void Initialize()
    {
        base.Initialize();

        Entering = (locations, items) => (World.Text("itemPlacement") != "basic"
                || (
                    (World.Text("mode.weapons") == "swordless"
                        || items.HasSword())
                    && items.HasHealth(7)
                    && items.HasABottle()))
                && (World.GetRegion("North East Dark World").CanEnter(locations, items)
                    || World.On("canOneFrameClipOW"));   // (from the mountain, but the site does not ask that it be reached)
    }
}
