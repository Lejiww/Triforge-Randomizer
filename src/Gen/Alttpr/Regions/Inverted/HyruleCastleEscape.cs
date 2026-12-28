// From the generator of alttpr.com (sporchia/alttp_vt_randomizer), MIT License, Copyright (c) 2016 sporchia.
namespace Randomizer.Alttpr.Inverted;

internal class HyruleCastleEscape : Open.HyruleCastleEscape
{
    public HyruleCastleEscape(World world) : base(world) { }

    public override void Initialize()
    {
        base.Initialize();

        Locations["Sewers - Secret Room - Left"].SetRequirements((locations, items) => (items.CanLiftRocks() && (items.Has(Id.MoonPearl)
                || (World.On("canBunnyRevive") && items.CanBunnyRevive(World))
                || (World.On("canOWYBA") && items.HasABottle())))
                || (items.Has(Id.Lamp, World.Number("item.require.Lamp", 1)) && items.Has(Id.KeyH2)
                && (World.On("canDungeonRevive") || items.HasSword()
                    || (World.On("canBunnyRevive") && items.CanBunnyRevive(World))
                    || (World.On("canOWYBA") && items.HasABottle())
                    || items.Has(Id.MoonPearl))));

        Locations["Sewers - Secret Room - Middle"].SetRequirements((locations, items) => (items.CanLiftRocks() && (items.Has(Id.MoonPearl)
                || (World.On("canBunnyRevive") && items.CanBunnyRevive(World))
                || (World.On("canOWYBA") && items.HasABottle())))
                || (items.Has(Id.Lamp, World.Number("item.require.Lamp", 1)) && items.Has(Id.KeyH2)
                && (World.On("canDungeonRevive") || items.HasSword()
                    || (World.On("canBunnyRevive") && items.CanBunnyRevive(World))
                    || (World.On("canOWYBA") && items.HasABottle())
                    || items.Has(Id.MoonPearl))));

        Locations["Sewers - Secret Room - Right"].SetRequirements((locations, items) => (items.CanLiftRocks() && (items.Has(Id.MoonPearl)
                || (World.On("canBunnyRevive") && items.CanBunnyRevive(World))
                || (World.On("canOWYBA") && items.HasABottle())))
                || (items.Has(Id.Lamp, World.Number("item.require.Lamp", 1)) && items.Has(Id.KeyH2)
                && (World.On("canDungeonRevive") || items.HasSword()
                    || (World.On("canBunnyRevive") && items.CanBunnyRevive(World))
                    || (World.On("canOWYBA") && items.HasABottle())
                    || items.Has(Id.MoonPearl))));

        Locations["Hyrule Castle - Boomerang Chest"].SetRequirements((locations, items) => items.Has(Id.KeyH2) && (World.On("canDungeonRevive") || items.HasSword()
                || (World.On("canBunnyRevive") && items.CanBunnyRevive(World))
                || (World.On("canOWYBA") && items.HasABottle())
                || items.Has(Id.MoonPearl)));

        Locations["Hyrule Castle - Zelda's Cell"].SetRequirements((locations, items) => items.Has(Id.KeyH2) && (World.On("canDungeonRevive") || items.HasSword()
                || (World.On("canBunnyRevive") && items.CanBunnyRevive(World))
                || (World.On("canOWYBA") && items.HasABottle())
                || items.Has(Id.MoonPearl)));

        Locations["Sanctuary"].SetRequirements((locations, items) => (items.Has(Id.KeyH2) && items.Has(Id.Lamp, World.Number("item.require.Lamp", 1)))
                || ((items.Has(Id.MoonPearl)
                    || (World.On("canSuperBunny")
                        && items.Has(Id.MagicMirror))
                    || (World.On("canOWYBA")
                        && items.HasABottle())
                    || (World.On("canBunnyRevive")
                        && items.CanBunnyRevive(World)))
                    && World.GetRegion("North West Light World").CanEnter(locations, items)));

        Locations["Secret Passage"].SetRequirements((locations, items) => (
                (World.On("canMirrorClip")
                    && World.On("canSuperBunny")
                    && items.Has(Id.MagicMirror)
                    && (
                        (World.On("canBootsClip")
                            && Misspelled) || (World.On("canSuperSpeed")
                            && items.CanSpinSpeed()) ||
                        World.On("canOneFrameClipOW")) &&
                    World.GetRegion("West Death Mountain").CanEnter(locations, items)) || (World.On("canBunnyRevive")
                    && items.CanBunnyRevive(World)) || (World.On("canOWYBA")
                    && items.HasABottle()) ||
                items.Has(Id.MoonPearl)) &&
                World.GetRegion("North East Light World").CanEnter(locations, items))
            .SetFillRules((item, locations, items) => !((!World.On("region.wildKeys") && item.Is(Kind.Key))
                || (!World.On("region.wildBigKeys") && item.Is(Kind.BigKey))
                || (!World.On("region.wildMaps") && item.Is(Kind.Map))
                || (!World.On("region.wildCompasses") && item.Is(Kind.Compass))));

        Locations["Link's Uncle"].SetRequirements((locations, items) => (
                (World.On("canMirrorClip")
                    && items.Has(Id.MagicMirror)
                    && (
                        (World.On("canBootsClip")
                            && Misspelled) || (World.On("canSuperSpeed")
                            && items.CanSpinSpeed()) ||
                        World.On("canOneFrameClipOW")) &&
                    World.GetRegion("West Death Mountain").CanEnter(locations, items)) || (World.On("canBunnyRevive")
                    && items.CanBunnyRevive(World)) || (World.On("canOWYBA")
                    && items.HasABottle()) ||
                items.Has(Id.MoonPearl)) &&
                World.GetRegion("North East Light World").CanEnter(locations, items))
            .SetFillRules((item, locations, items) => Locations["Sanctuary"].CanAccess(World.CollectItems())
                && !((!World.On("region.wildKeys") && item.Is(Kind.Key))
                    || (!World.On("region.wildBigKeys") && item.Is(Kind.BigKey))
                    || (!World.On("region.wildMaps") && item.Is(Kind.Map))
                    || (!World.On("region.wildCompasses") && item.Is(Kind.Compass))));

        Entering = (locations, items) => (World.On("canDungeonRevive")
                || (World.On("canSuperBunny")
                    && items.Has(Id.MagicMirror)) || (World.On("canBunnyRevive")
                    && items.CanBunnyRevive(World)) || (World.On("canOWYBA")
                    && items.HasABottle()) ||
                items.Has(Id.MoonPearl)) &&
                World.GetRegion("North East Light World").CanEnter(locations, items);
    }
}
