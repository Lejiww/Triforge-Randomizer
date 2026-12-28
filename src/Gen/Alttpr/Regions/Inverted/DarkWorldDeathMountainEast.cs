// From the generator of alttpr.com (sporchia/alttp_vt_randomizer), MIT License, Copyright (c) 2016 sporchia.
namespace Randomizer.Alttpr.Inverted;

internal class DarkWorldDeathMountainEast : Standard.DarkWorldDeathMountainEast
{
    public DarkWorldDeathMountainEast(World world) : base(world) { }

    public override void Initialize()
    {
        Locations["Hookshot Cave - Top Right"].SetRequirements((locations, items) => items.Has(Id.Hookshot)
                && (items.CanLiftRocks()
                    || (items.Has(Id.MagicMirror)
                        && items.CanBombThings()
                        && World.GetRegion("East Death Mountain").CanEnter(locations, items)) || (World.On("canBootsClip")
                        && items.Has(Id.PegasusBoots)) ||
                    World.On("canOneFrameClipOW")));

        Locations["Hookshot Cave - Top Left"].SetRequirements((locations, items) => items.Has(Id.Hookshot)
                && (items.CanLiftRocks()
                    || (items.Has(Id.MagicMirror)
                        && items.CanBombThings()
                        && World.GetRegion("East Death Mountain").CanEnter(locations, items)) || (World.On("canBootsClip")
                        && items.Has(Id.PegasusBoots)) ||
                    World.On("canOneFrameClipOW")));

        Locations["Hookshot Cave - Bottom Left"].SetRequirements((locations, items) => items.Has(Id.Hookshot)
                && (items.CanLiftRocks()
                    || (items.Has(Id.MagicMirror)
                        && items.CanBombThings()
                        && World.GetRegion("East Death Mountain").CanEnter(locations, items)) || (World.On("canBootsClip")
                        && items.Has(Id.PegasusBoots)) ||
                    World.On("canOneFrameClipOW")));

        Locations["Hookshot Cave - Bottom Right"].SetRequirements((locations, items) => (items.Has(Id.Hookshot)
                || items.Has(Id.PegasusBoots)) && (items.CanLiftRocks()
                || (items.Has(Id.MagicMirror)
                    && items.CanBombThings()
                    && World.GetRegion("East Death Mountain").CanEnter(locations, items)) || (World.On("canBootsClip")
                    && items.Has(Id.PegasusBoots)) ||
                World.On("canOneFrameClipOW")));

        Entering = (locations, items) => (World.GetRegion("West Dark World Death Mountain").CanEnter(locations, items)
                && (!World.On("region.cantTakeDamage")
                    || items.Has(Id.CaneOfByrna)
                    || items.Has(Id.Cape)
                    || (World.On("canBootsClip")
                        && items.Has(Id.PegasusBoots)) ||
                    World.On("canOneFrameClipOW"))) || (items.Has(Id.MagicMirror)
                && items.Has(Id.MoonPearl)
                && items.Has(Id.Hookshot)
                && World.GetRegion("West Death Mountain").CanEnter(locations, items));
    }
}
