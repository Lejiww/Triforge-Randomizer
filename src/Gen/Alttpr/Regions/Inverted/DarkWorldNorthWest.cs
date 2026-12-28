// From the generator of alttpr.com (sporchia/alttp_vt_randomizer), MIT License, Copyright (c) 2016 sporchia.
namespace Randomizer.Alttpr.Inverted;

internal class DarkWorldNorthWest : Standard.DarkWorldNorthWest
{
    public DarkWorldNorthWest(World world) : base(world) { }

    public override void Initialize()
    {
        Shops["Dark World Outcasts Shop"].SetRequirements((locations, items) => items.Has(Id.Hammer));

        Locations["Brewery"].SetRequirements((locations, items) => items.CanBombThings());

        Locations["Hammer Pegs"].SetRequirements((locations, items) => items.Has(Id.Hammer)
                && (items.CanLiftDarkRocks()
                    || (items.Has(Id.MagicMirror)
                        && World.GetRegion("North West Light World").CanEnter(locations, items))
                    || (World.On("canBootsClip")
                        && items.Has(Id.PegasusBoots)) || (
                        ((World.On("canFakeFlipper")
                            || items.Has(Id.Flippers))
                            && ((World.On("canSuperSpeed")
                                && items.CanSpinSpeed())
                                || World.On("canOneFrameClipOW"))))));

        Locations["Bumper Cave"].SetRequirements((locations, items) => (items.CanLiftRocks()
                && items.Has(Id.Cape)
                && items.Has(Id.MoonPearl)
                && items.Has(Id.MagicMirror)
                && World.GetRegion("North West Light World").CanEnter(locations, items))
                || (World.On("canBootsClip")
                    && items.Has(Id.PegasusBoots))
                || World.On("canOneFrameClipOW"));

        Locations["Blacksmith"].SetRequirements((locations, items) => (items.CanLiftDarkRocks()
                || (items.Has(Id.MagicMirror)
                || (
                    (World.On("canOWYBA")
                        && items.HasABottle()) && (World.On("canOneFrameClipOW")
                        || (World.On("canBootsClip")
                            && items.Has(Id.PegasusBoots))))))
                && World.GetRegion("North West Light World").CanEnter(locations, items));

        Locations["Purple Chest"].SetRequirements((locations, items) => (items.CanLiftDarkRocks()
                || (items.Has(Id.MagicMirror)
                || ((World.On("canOWYBA")
                    && items.HasABottle())
                    && ((World.On("canFakeFlipper")
                        || items.Has(Id.Flippers))
                        && ((World.On("canBootsClip")
                            && items.Has(Id.PegasusBoots))
                            || World.On("canOneFrameClipOW"))))
                && World.GetRegion("North West Light World").CanEnter(locations, items)))
                && World.GetRegion("South Light World").CanEnter(locations, items));
    }
}
