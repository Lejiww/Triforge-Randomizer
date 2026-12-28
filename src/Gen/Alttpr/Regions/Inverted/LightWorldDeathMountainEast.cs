// From the generator of alttpr.com (sporchia/alttp_vt_randomizer), MIT License, Copyright (c) 2016 sporchia.
namespace Randomizer.Alttpr.Inverted;

internal class LightWorldDeathMountainEast : Standard.LightWorldDeathMountainEast
{
    public LightWorldDeathMountainEast(World world) : base(world)
    {
        Locations.AddItem(new Location(Spot.Ether, "Ether Tablet", this, 0x180016));
        Locations.AddItem(new Location(Spot.Standing, "Spectacle Rock", this, 0x180140));
    }

    public override void Initialize()
    {
        Shops["Light World Death Mountain Shop"].SetRequirements((locations, items) => ((items.Has(Id.MoonPearl)
                || (World.On("canOWYBA")
                    && items.HasABottle())) && (items.Has(Id.Hookshot)
                || (World.On("canSuperSpeed")
                    && items.CanSpinSpeed())) || (World.On("canOWYBA")
                && items.HasABottle()
                && (((World.On("canBootsClip")
                    && items.Has(Id.PegasusBoots)) ||
                    World.On("canOneFrameClipOW")))))
                && items.CanBombThings());

        Locations["Spiral Cave"].SetRequirements((locations, items) => (items.Has(Id.MoonPearl)) || (World.On("canOWYBA")
                && items.HasABottle() && (items.Has(Id.Hookshot)
                    || World.On("canSuperSpeed")
                    && items.CanSpinSpeed()))
                || (World.On("canSuperBunny") && items.Has(Id.MagicMirror)
                && items.HasSword())
                || ((World.On("canOWYBA")
                    && items.HasABottle())
                && ((World.On("canBootsClip")
                    && items.Has(Id.PegasusBoots))
                    || World.On("canOneFrameClipOW"))));

        Locations["Mimic Cave"].SetRequirements((locations, items) => items.Has(Id.Hammer)
                && (items.Has(Id.MoonPearl)
                    || ((World.On("canOWYBA")
                        && items.HasABottle()) && (
                        (World.On("canBootsClip")
                            && items.Has(Id.PegasusBoots)) ||
                        World.On("canOneFrameClipOW")))));

        Locations["Paradox Cave Lower - Far Left"].SetRequirements((locations, items) => items.Has(Id.MoonPearl)
                || (World.On("canOWYBA")
                    && items.HasABottle() && (items.Has(Id.Hookshot)
                        || (World.On("canSuperSpeed")
                        && items.CanSpinSpeed()))) || (World.On("canOWYBA")
                && items.HasABottle()
                && ((World.On("canBootsClip")
                    && items.Has(Id.PegasusBoots))
                    || World.On("canOneFrameClipOW"))));

        Locations["Paradox Cave Lower - Left"].SetRequirements((locations, items) => items.Has(Id.MoonPearl)
                || (World.On("canOWYBA")
                    && items.HasABottle() && (items.Has(Id.Hookshot)
                        || (World.On("canSuperSpeed")
                        && items.CanSpinSpeed()))) || (World.On("canOWYBA")
                && items.HasABottle()
                && ((World.On("canBootsClip")
                    && items.Has(Id.PegasusBoots))
                    || World.On("canOneFrameClipOW"))));

        Locations["Paradox Cave Lower - Right"].SetRequirements((locations, items) => items.Has(Id.MoonPearl)
                || (World.On("canOWYBA")
                    && items.HasABottle() && (items.Has(Id.Hookshot)
                        || (World.On("canSuperSpeed")
                        && items.CanSpinSpeed()))) || (World.On("canOWYBA")
                && items.HasABottle()
                && ((World.On("canBootsClip")
                    && items.Has(Id.PegasusBoots))
                    || World.On("canOneFrameClipOW"))));

        Locations["Paradox Cave Lower - Far Right"].SetRequirements((locations, items) => items.Has(Id.MoonPearl)
                || (World.On("canOWYBA")
                    && items.HasABottle() && (items.Has(Id.Hookshot)
                        || (World.On("canSuperSpeed")
                        && items.CanSpinSpeed()))) || (World.On("canOWYBA")
                && items.HasABottle()
                && ((World.On("canBootsClip")
                    && items.Has(Id.PegasusBoots))
                    || World.On("canOneFrameClipOW"))));

        Locations["Paradox Cave Lower - Middle"].SetRequirements((locations, items) => items.Has(Id.MoonPearl)
                || (World.On("canOWYBA")
                    && items.HasABottle() && (items.Has(Id.Hookshot)
                        || (World.On("canSuperSpeed")
                        && items.CanSpinSpeed()))) || (World.On("canOWYBA")
                && items.HasABottle()
                && ((World.On("canBootsClip")
                    && items.Has(Id.PegasusBoots))
                    || World.On("canOneFrameClipOW"))));

        Locations["Paradox Cave Upper - Left"].SetRequirements((locations, items) => items.CanBombThings()
                && (items.Has(Id.MoonPearl)
                    || (World.On("canOWYBA")
                        && items.HasABottle() && (items.Has(Id.Hookshot)
                            || (World.On("canSuperSpeed")
                                && items.CanSpinSpeed())))
                    || (World.On("canOWYBA") && items.HasABottle()
                    && ((World.On("canBootsClip")
                        && items.Has(Id.PegasusBoots))
                        || World.On("canOneFrameClipOW")))));

        Locations["Paradox Cave Upper - Right"].SetRequirements((locations, items) => items.CanBombThings()
                && (items.Has(Id.MoonPearl)
                    || (World.On("canOWYBA")
                        && items.HasABottle() && (items.Has(Id.Hookshot)
                            || (World.On("canSuperSpeed")
                                && items.CanSpinSpeed())))
                    || (World.On("canOWYBA") && items.HasABottle()
                    && ((World.On("canBootsClip")
                        && items.Has(Id.PegasusBoots))
                        || World.On("canOneFrameClipOW")))));

        Locations["Ether Tablet"].SetRequirements((locations, items) => items.Has(Id.BookOfMudora)
                && ((World.Text("mode.weapons") == "swordless"
                    && items.Has(Id.Hammer))
                    || items.HasSword(2)) && ((items.Has(Id.MoonPearl)
                    && (items.Has(Id.Hammer)
                    || (World.On("canBootsClip")
                        && items.Has(Id.PegasusBoots)) || (World.On("canSuperSpeed")
                        && items.CanSpinSpeed())
                        || (World.On("canOWYBA")
                            && items.HasABottle()
                            && World.On("canBootsClip")
                            && items.Has(Id.PegasusBoots))))
                    || World.On("canOneFrameClipOW")
                ));

        Locations["Spectacle Rock"].SetRequirements((locations, items) => (items.Has(Id.MoonPearl)
                && (items.Has(Id.Hammer)
                    || (World.On("canSuperSpeed")
                        && items.CanSpinSpeed()) || (World.On("canBootsClip")
                        && items.Has(Id.PegasusBoots)))) || (World.On("canOWYBA")
                && items.HasABottle()
                && World.On("canBootsClip")
                && items.Has(Id.PegasusBoots)) ||
                World.On("canOneFrameClipOW"));

        Entering = (locations, items) => (items.CanLiftDarkRocks()
                && World.GetRegion("East Dark World Death Mountain").CanEnter(locations, items)) || (World.GetRegion("West Death Mountain").CanEnter(locations, items)
                && (
                    ((items.Has(Id.MoonPearl)
                        || (World.On("canOWYBA")
                            && items.HasABottle())) && (items.Has(Id.Hookshot)
                        || (World.On("canBootsClip")
                            && items.Has(Id.PegasusBoots)) || (World.On("canSuperSpeed")
                            && items.CanSpinSpeed())))
                    || (World.On("canMirrorWrap")
                        && items.Has(Id.MagicMirror)) ||
                    World.On("canOneFrameClipOW")));
    }
}
