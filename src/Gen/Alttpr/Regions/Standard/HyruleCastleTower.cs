// From the generator of alttpr.com (sporchia/alttp_vt_randomizer), MIT License, Copyright (c) 2016 sporchia.
namespace Randomizer.Alttpr.Standard;

internal class HyruleCastleTower : Region
{
    public HyruleCastleTower(World world) : base(world)
    {
        Name = "Castle Tower";
        Own(Id.BigKey, Id.BigKeyA1, Id.Compass, Id.CompassA1, Id.Key, Id.KeyA1, Id.Map, Id.MapA1);
        Locations = new Places
        {
            new Location(Spot.Chest, "Castle Tower - Room 03", this, 0xEAB5),
            new Location(Spot.Chest, "Castle Tower - Dark Maze", this, 0xEAB2),
            new Location(Spot.PrizeEvent, "Agahnim", this),
        };
        PrizeLocation = Locations["Agahnim"];
        PrizeLocation.SetItem(World.Item(Id.DefeatAgahnim));
    }

    public override void Initialize()
    {
        Locations["Castle Tower - Dark Maze"].SetRequirements((locations, items) => items.Has(Id.Lamp, World.Number("item.require.Lamp", 1)) && items.Has(Id.KeyA1));

        Completing = (locations, items) => CanEnter(locations, items) && items.Has(Id.KeyA1, 2)
                && items.Has(Id.Lamp, World.Number("item.require.Lamp", 1)) && (items.HasSword()
                    || (World.Text("mode.weapons") == "swordless" && (items.Has(Id.Hammer) || items.Has(Id.BugCatchingNet))));

        PrizeLocation.SetRequirements(Completing);

        Entering = (locations, items) => items.CanKillMostThings(World, 8)
                && items.Has(Id.RescueZelda)
                && (items.Has(Id.Cape)
                    || items.HasSword(2)
                    || (World.Text("mode.weapons") == "swordless" && items.Has(Id.Hammer)));
    }
}
