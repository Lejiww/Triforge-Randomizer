// From the generator of alttpr.com (sporchia/alttp_vt_randomizer), MIT License, Copyright (c) 2016 sporchia.
namespace Randomizer.Alttpr.Inverted;

internal class LightWorldNorthWest : Standard.LightWorldNorthWest
{
    public LightWorldNorthWest(World world) : base(world) { }

    public override void Initialize()
    {
        Shops["Bush Covered House"].SetRequirements((locations, items) => items.Has(Id.MoonPearl)
                || (World.On("canBunnyRevive")
                    && items.CanBunnyRevive(World)) || (World.On("canOWYBA")
                    && items.HasABottle()));

        Shops["Bomb Hut"].SetRequirements((locations, items) => items.Has(Id.MoonPearl)
                || (World.On("canBunnyRevive")
                    && items.CanBunnyRevive(World)) || (World.On("canOWYBA")
                    && items.HasABottle()) &&
                items.CanBombThings());

        // (the bunny can pull the pedestal's sword too)
        Locations["Master Sword Pedestal"].SetRequirements((locations, items) => items.Has(Id.PendantOfPower)
                && items.Has(Id.PendantOfWisdom)
                && items.Has(Id.PendantOfCourage));

        Locations["King's Tomb"].SetRequirements((locations, items) => items.Has(Id.PegasusBoots)
                && (items.Has(Id.MoonPearl)
                    || (World.On("canBunnyRevive")
                        && items.CanBunnyRevive(World)) || (World.On("canOWYBA")
                        && items.HasABottle())) && (items.CanLiftDarkRocks()
                    || (World.On("canMirrorClip")
                        && items.Has(Id.MagicMirror)
                        && items.Has(Id.MoonPearl)
                        && (World.On("canBootsClip")
                            && items.Has(Id.PegasusBoots)) ||
                        World.On("canOneFrameClipOW")
                        || (World.GetRegion("East Death Mountain").CanEnter(locations, items)
                            && (World.On("canSuperSpeed")
                                && items.CanSpinSpeed()
                                && (items.Has(Id.MoonPearl)
                                    || (World.On("canOWYBA")
                                        && items.HasABottle())))))));

        Locations["Kakariko Tavern"].SetRequirements((locations, items) => items.Has(Id.MoonPearl)
                || (World.On("canSuperBunny")
                    && (items.Has(Id.MagicMirror) || !World.On("cantTakeDamage")))   // (the site leaves out the beginning of the name: never on)
                    || (World.On("canOWYBA")
                    && items.HasABottle()) || (World.On("canBunnyRevive")
                    && items.CanBunnyRevive(World)));

        Locations["Chicken House"].SetRequirements((locations, items) => items.Has(Id.MoonPearl)
                || (World.On("canOWYBA")
                    && items.HasABottle()) || (World.On("canBunnyRevive")
                    && items.CanBunnyRevive(World)));

        Locations["Kakariko Well - Top"].SetRequirements((locations, items) => items.CanBombThings()
                && (items.Has(Id.MoonPearl)
                    || (World.On("canOWYBA")
                        && items.HasABottle()) || (World.On("canBunnyRevive")
                        && items.CanBunnyRevive(World))));

        Locations["Kakariko Well - Left"].SetRequirements((locations, items) => items.Has(Id.MoonPearl)
                || World.On("canSuperBunny")
                || (World.On("canOWYBA")
                    && items.HasABottle()) || (World.On("canBunnyRevive")
                    && items.CanBunnyRevive(World)));

        Locations["Kakariko Well - Middle"].SetRequirements((locations, items) => items.Has(Id.MoonPearl)
                || World.On("canSuperBunny")
                || (World.On("canOWYBA")
                    && items.HasABottle()) || (World.On("canBunnyRevive")
                    && items.CanBunnyRevive(World)));

        Locations["Kakariko Well - Right"].SetRequirements((locations, items) => items.Has(Id.MoonPearl)
                || World.On("canSuperBunny")
                || (World.On("canOWYBA")
                    && items.HasABottle()) || (World.On("canBunnyRevive")
                    && items.CanBunnyRevive(World)));

        Locations["Kakariko Well - Bottom"].SetRequirements((locations, items) => items.Has(Id.MoonPearl)
                || World.On("canSuperBunny")
                || (World.On("canOWYBA")
                    && items.HasABottle()) || (World.On("canBunnyRevive")
                    && items.CanBunnyRevive(World)));

        Locations["Blind's Hideout - Top"].SetRequirements((locations, items) => items.CanBombThings()
                && (items.Has(Id.MoonPearl)
                    || (World.On("canOWYBA")
                        && items.HasABottle()) || (World.On("canBunnyRevive")
                        && items.CanBunnyRevive(World))));

        Locations["Blind's Hideout - Left"].SetRequirements((locations, items) => items.Has(Id.MoonPearl)
                || (World.On("canSuperBunny")
                    && items.Has(Id.MagicMirror)) || (World.On("canOWYBA")
                    && items.HasABottle()) || (World.On("canBunnyRevive")
                    && items.CanBunnyRevive(World)));

        Locations["Blind's Hideout - Right"].SetRequirements((locations, items) => items.Has(Id.MoonPearl)
                || (World.On("canSuperBunny")
                    && items.Has(Id.MagicMirror)) || (World.On("canOWYBA")
                    && items.HasABottle()) || (World.On("canBunnyRevive")
                    && items.CanBunnyRevive(World)));

        Locations["Blind's Hideout - Far Left"].SetRequirements((locations, items) => items.Has(Id.MoonPearl)
                || (World.On("canSuperBunny")
                    && items.Has(Id.MagicMirror)) || (World.On("canOWYBA")
                    && items.HasABottle()) || (World.On("canBunnyRevive")
                    && items.CanBunnyRevive(World)));

        Locations["Blind's Hideout - Far Right"].SetRequirements((locations, items) => items.Has(Id.MoonPearl)
                || (World.On("canSuperBunny")
                    && items.Has(Id.MagicMirror)) || (World.On("canOWYBA")
                    && items.HasABottle()) || (World.On("canBunnyRevive")
                    && items.CanBunnyRevive(World)));

        Locations["Pegasus Rocks"].SetRequirements((locations, items) => items.Has(Id.PegasusBoots)
                && (items.Has(Id.MoonPearl)
                    || (World.On("canOWYBA")
                        && items.HasABottle()) || (World.On("canBunnyRevive")
                        && items.CanBunnyRevive(World))));

        Locations["Magic Bat"].SetRequirements((locations, items) => items.Has(Id.Powder)
                && (items.Has(Id.MoonPearl)
                    || (World.On("canOWYBA")
                        && items.HasABottle()) || (World.On("canBunnyRevive")
                        && items.CanBunnyRevive(World))) && (items.Has(Id.Hammer)
                    || (
                        (World.On("canBootsClip")
                            && items.Has(Id.PegasusBoots)) ||
                        World.On("canOneFrameClipOW")) && (World.On("canFakeFlipper")
                        || items.Has(Id.Flippers))));

        Locations["Sick Kid"].SetRequirements((locations, items) => items.HasABottle());

        Locations["Lumberjack Tree"].SetRequirements((locations, items) => items.Has(Id.DefeatAgahnim)
                && (items.Has(Id.PegasusBoots)
                    && (items.Has(Id.MoonPearl)
                        || (World.On("canBunnyRevive")
                            && items.CanBunnyRevive(World)) || (World.On("canOWYBA")
                            && items.HasABottle())) ||
                    World.On("canOneFrameClipOW")
                    || (World.On("canMirrorWrap")
                        && items.Has(Id.MagicMirror))));

        Locations["Graveyard Ledge"].SetRequirements((locations, items) => (items.Has(Id.MoonPearl)
                || (World.On("canBunnyRevive")
                    && items.CanBunnyRevive(World)) || (World.On("canOWYBA")
                    && items.HasABottle())) &&
                items.CanBombThings());

        Locations["Mushroom"].SetRequirements((locations, items) => items.Has(Id.MoonPearl)
                || (World.On("canBunnyRevive")
                    && items.CanBunnyRevive(World)) || (World.On("canOWYBA")
                    && items.HasABottle()));

        Locations["Lost Woods Hideout"].SetRequirements((locations, items) => items.Has(Id.MoonPearl)
                || (World.On("canBunnyRevive")
                    && items.CanBunnyRevive(World)) || (World.On("canOWYBA")
                    && items.HasABottle()));

        Entering = (locations, items) => World.GetRegion("North East Light World").CanEnter(locations, items);
    }
}
