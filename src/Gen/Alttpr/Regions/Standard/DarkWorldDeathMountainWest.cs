// From the generator of alttpr.com (sporchia/alttp_vt_randomizer), MIT License, Copyright (c) 2016 sporchia.
namespace Randomizer.Alttpr.Standard;

internal class DarkWorldDeathMountainWest : Region
{
    public DarkWorldDeathMountainWest(World world) : base(world)
    {
        Name = "Dark World";
        Locations = new Places
        {
            new Location(Spot.Chest, "Spike Cave", this, 0xEA8B),
        };
        Shops = new Shops
        {
            new Shop(ShopKind.TakeAny, "Dark Death Mountain Fairy", 0x83, 0xC1, 0x0112, 0x70, this, (0xDBBE2, [0x58])),
        };
    }

    public override void Initialize()
    {
        Shops["Dark Death Mountain Fairy"].SetRequirements((locations, items) => items.Has(Id.MoonPearl)
                || (World.On("canOWYBA") && items.HasABottle()
                    && ((items.Has(Id.PegasusBoots) && World.On("canBootsClip"))
                        || World.On("canOneFrameClipOW"))));

        Locations["Spike Cave"].SetRequirements((locations, items) => (items.Has(Id.MoonPearl)
                    || (World.On("canOWYBA") && items.HasABottle()
                        && ((items.Has(Id.PegasusBoots) && World.On("canBootsClip"))
                            || World.On("canOneFrameClipOW"))
                        && ((items.Has(Id.Cape) && items.CanExtendMagic(null, 3))
                            || ((!World.On("region.cantTakeDamage") || items.CanExtendMagic(null, 3))
                                && items.Has(Id.CaneOfByrna)))))
                && items.Has(Id.Hammer) && items.CanLiftRocks()
                && ((items.CanExtendMagic() && items.Has(Id.Cape))
                    || ((!World.On("region.cantTakeDamage") || items.CanExtendMagic()) && items.Has(Id.CaneOfByrna))));

        Entering = (locations, items) => (items.Has(Id.RescueZelda)
            && World.GetRegion("West Death Mountain").CanEnter(locations, items));
    }
}
