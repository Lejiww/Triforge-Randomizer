// From the generator of alttpr.com (sporchia/alttp_vt_randomizer), MIT License, Copyright (c) 2016 sporchia.
namespace Randomizer.Alttpr.Standard;

internal class LightWorldDeathMountainWest : Region
{
    public LightWorldDeathMountainWest(World world) : base(world)
    {
        Name = "Death Mountain";
        Locations = new Places
        {
            new Location(Spot.Npc, "Old Man", this, 0xF69FA),
            new Location(Spot.Standing, "Spectacle Rock Cave", this, 0x180002),
            new Location(Spot.Ether, "Ether Tablet", this, 0x180016),
            new Location(Spot.Standing, "Spectacle Rock", this, 0x180140),
        };
    }

    public override void Initialize()
    {
        Locations["Old Man"].SetRequirements((locations, items) => items.Has(Id.Lamp, World.Number("item.require.Lamp", 1)));

        Locations["Ether Tablet"].SetRequirements((locations, items) => items.Has(Id.BookOfMudora) && (items.HasSword(2)
                || (World.Text("mode.weapons") == "swordless" && items.Has(Id.Hammer)))
                && World.GetRegion("Tower of Hera").CanEnter(locations, items));

        Locations["Spectacle Rock"].SetRequirements((locations, items) => items.Has(Id.MagicMirror)
                || (World.On("canBootsClip") && items.Has(Id.PegasusBoots))
                || World.On("canOneFrameClipOW"));

        Entering = (locations, items) => items.Has(Id.RescueZelda)
                && (items.CanFly(World)
                    || World.On("canOneFrameClipOW")
                    || (World.On("canOWYBA") &&  items.HasABottle())
                    || (World.On("canBootsClip") && items.Has(Id.PegasusBoots))
                    || (World.On("canSuperSpeed") && items.CanSpinSpeed())
                    || (items.CanLiftRocks() && items.Has(Id.Lamp, World.Number("item.require.Lamp", 1))));
    }
}
