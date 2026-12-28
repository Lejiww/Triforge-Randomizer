// From the generator of alttpr.com (sporchia/alttp_vt_randomizer), MIT License, Copyright (c) 2016 sporchia.
namespace Randomizer.Alttpr.Open;

internal class HyruleCastleEscape : Standard.HyruleCastleEscape
{
    public HyruleCastleEscape(World world) : base(world) { }

    public override void Initialize()
    {
        Locations["Sewers - Secret Room - Left"].SetRequirements((locations, items) => items.CanLiftRocks() || (
                (items.Has(Id.Lamp, World.Number("item.require.Lamp", 1))
                    || (World.Text("itemPlacement") == "advanced" && items.Has(Id.FireRod)))
                && items.Has(Id.KeyH2) && items.CanKillMostThings(World)));

        Locations["Sewers - Secret Room - Middle"].SetRequirements((locations, items) => items.CanLiftRocks() || (
                (items.Has(Id.Lamp, World.Number("item.require.Lamp", 1))
                    || (World.Text("itemPlacement") == "advanced" && items.Has(Id.FireRod)))
                && items.Has(Id.KeyH2) && items.CanKillMostThings(World)));

        Locations["Sewers - Secret Room - Right"].SetRequirements((locations, items) => items.CanLiftRocks() || (
                (items.Has(Id.Lamp, World.Number("item.require.Lamp", 1))
                    || (World.Text("itemPlacement") == "advanced" && items.Has(Id.FireRod)))
                && items.Has(Id.KeyH2) && items.CanKillMostThings(World)));

        Locations["Sewers - Dark Cross"].SetRequirements((locations, items) => items.Has(Id.Lamp, World.Number("item.require.Lamp", 1))
                || (World.Text("itemPlacement") == "advanced" && items.Has(Id.FireRod)));

        Locations["Hyrule Castle - Boomerang Chest"].SetRequirements((locations, items) => items.Has(Id.KeyH2) && items.CanKillMostThings(World));

        Locations["Hyrule Castle - Zelda's Cell"].SetRequirements((locations, items) => items.Has(Id.KeyH2) && items.CanKillMostThings(World));

        Locations["Secret Passage"].SetFillRules((item, locations, items) => !((!World.On("region.wildKeys") && item.Is(Kind.Key))
                || (!World.On("region.wildBigKeys") && item.Is(Kind.BigKey))
                || (!World.On("region.wildMaps") && item.Is(Kind.Map))
                || (!World.On("region.wildCompasses") && item.Is(Kind.Compass))));

        Locations["Link's Uncle"].SetFillRules((item, locations, items) => Locations["Sanctuary"].CanAccess(World.CollectItems())
                && !((!World.On("region.wildKeys") && item.Is(Kind.Key))
                    || (!World.On("region.wildBigKeys") && item.Is(Kind.BigKey))
                    || (!World.On("region.wildMaps") && item.Is(Kind.Map))
                    || (!World.On("region.wildCompasses") && item.Is(Kind.Compass))));
    }
}
