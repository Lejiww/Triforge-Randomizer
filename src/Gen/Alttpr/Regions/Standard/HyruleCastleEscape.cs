// From the generator of alttpr.com (sporchia/alttp_vt_randomizer), MIT License, Copyright (c) 2016 sporchia.
namespace Randomizer.Alttpr.Standard;

internal class HyruleCastleEscape : Region
{
    public HyruleCastleEscape(World world) : base(world)
    {
        Name = "Hyrule Castle";
        Own(Id.BigKey, Id.BigKeyH2, Id.Compass, Id.CompassH2, Id.Key, Id.KeyH2, Id.Map, Id.MapH2);
        Locations = new Places
        {
            new Location(Spot.Chest, "Sanctuary", this, 0xEA79),
            new Location(Spot.Chest, "Sewers - Secret Room - Left", this, 0xEB5D),
            new Location(Spot.Chest, "Sewers - Secret Room - Middle", this, 0xEB60),
            new Location(Spot.Chest, "Sewers - Secret Room - Right", this, 0xEB63),
            new Location(Spot.Chest, "Sewers - Dark Cross", this, 0xE96E),
            new Location(Spot.Chest, "Hyrule Castle - Boomerang Chest", this, 0xE974),
            new Location(Spot.Chest, "Hyrule Castle - Map Chest", this, 0xEB0C),
            new Location(Spot.Chest, "Hyrule Castle - Zelda's Cell", this, 0xEB09),
            new Location(Spot.Uncle, "Link's Uncle", this, 0x2DF45),
            new Location(Spot.Chest, "Secret Passage", this, 0xE971),
            new Location(Spot.PrizeEvent, "Zelda", this),
        };

        PrizeLocation = Locations["Zelda"];
        PrizeLocation.SetItem(World.Item(Id.RescueZelda));
    }

    public override void Initialize()
    {
        Locations["Sanctuary"].SetRequirements((locations, items) => items.CanKillEscapeThings(World) && items.Has(Id.KeyH2));

        Locations["Sewers - Secret Room - Left"].SetRequirements((locations, items) => items.CanKillEscapeThings(World) && items.Has(Id.KeyH2));

        Locations["Sewers - Secret Room - Middle"].SetRequirements((locations, items) => items.CanKillEscapeThings(World) && items.Has(Id.KeyH2));

        Locations["Sewers - Secret Room - Right"].SetRequirements((locations, items) => items.CanKillEscapeThings(World) && items.Has(Id.KeyH2));

        Locations["Sewers - Dark Cross"].SetRequirements((locations, items) => items.CanKillEscapeThings(World));

        Locations["Hyrule Castle - Boomerang Chest"].SetRequirements((locations, items) => items.CanKillEscapeThings(World));

        Locations["Hyrule Castle - Map Chest"].SetRequirements((locations, items) => items.CanKillEscapeThings(World));

        Locations["Hyrule Castle - Zelda's Cell"].SetRequirements((locations, items) => items.CanKillEscapeThings(World));

        Locations["Secret Passage"].SetRequirements((locations, items) => items.CanKillEscapeThings(World))
            .SetFillRules((item, locations, items) => !((!World.On("region.wildKeys") && item.Is(Kind.Key))
                || (!World.On("region.wildBigKeys") && item.Is(Kind.BigKey))
                || (!World.On("region.wildMaps") && item.Is(Kind.Map))
                || (!World.On("region.wildCompasses") && item.Is(Kind.Compass))));

        Locations["Link's Uncle"].SetFillRules((item, locations, items) => Locations["Sanctuary"].CanAccess(World.CollectItems())
                && !((!World.On("region.wildKeys") && item.Is(Kind.Key))
                    || (!World.On("region.wildBigKeys") && item.Is(Kind.BigKey))
                    || (!World.On("region.wildMaps") && item.Is(Kind.Map))
                    || (!World.On("region.wildCompasses") && item.Is(Kind.Compass))));

        Completing = (locations, items) => Locations["Sanctuary"].CanAccess(items);

        PrizeLocation.SetRequirements(Completing);
    }
}
