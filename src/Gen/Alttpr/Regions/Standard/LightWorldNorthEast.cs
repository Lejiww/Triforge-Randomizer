// From the generator of alttpr.com (sporchia/alttp_vt_randomizer), MIT License, Copyright (c) 2016 sporchia.
namespace Randomizer.Alttpr.Standard;

internal class LightWorldNorthEast : Region
{
    public LightWorldNorthEast(World world) : base(world)
    {
        Name = "Light World";
        Locations = new Places
        {
            new Location(Spot.Chest, "Sahasrahla's Hut - Left", this, 0xEA82),
            new Location(Spot.Chest, "Sahasrahla's Hut - Middle", this, 0xEA85),
            new Location(Spot.Chest, "Sahasrahla's Hut - Right", this, 0xEA88),
            new Location(Spot.Npc, "Sahasrahla", this, 0x2F1FC),
            new Location(Spot.Zora, "King Zora", this, 0xEE1C3),
            new Location(Spot.Witch, "Potion Shop", this, 0x180014),
            new Location(Spot.Standing, "Zora's Ledge", this, 0x180149),
            new Location(Spot.Chest, "Waterfall Fairy - Left", this, 0xE9B0),
            new Location(Spot.Chest, "Waterfall Fairy - Right", this, 0xE9D1),
        };

        Shops = new Shops
        {
            new Shop(ShopKind.TakeAny, "Long Fairy Cave", 0x83, 0xA0, 0x0112, 0x55, this, (0xDBBC7, [0x58])),
            new Shop(ShopKind.TakeAny, "Lake Hylia Fairy", 0x83, 0xA0, 0x0112, 0x5E, this, (0xDBBD0, [0x58])),
        };
    }

    public override void Initialize()
    {
        Locations["Sahasrahla"].SetRequirements((locations, items) => items.Has(Id.PendantOfCourage));

        Locations["King Zora"].SetRequirements((locations, items) => World.On("canFakeFlipper")
                || ((World.On("canWaterWalk") || World.On("canBootsClip"))
                    && items.Has(Id.PegasusBoots))
                || World.On("canOneFrameClipOW")
                || items.CanLiftRocks() || items.Has(Id.Flippers));

        Locations["Potion Shop"].SetRequirements((locations, items) => items.Has(Id.Mushroom));

        Locations["Zora's Ledge"].SetRequirements((locations, items) => items.Has(Id.Flippers)
                || (items.Has(Id.PegasusBoots)
                    && (World.On("canWaterWalk")
                        && (World.On("canFakeFlipper")
                            || (World.On("canSuperSpeed") && items.CanSpinSpeed())
                            || World.On("canBootsClip")
                            || World.On("canOneFrameClipOW")))));

        Locations["Waterfall Fairy - Left"].SetRequirements((locations, items) => items.Has(Id.Flippers)
                || (World.On("canWaterWalk") && (items.Has(Id.PegasusBoots)
                    || (items.Has(Id.MoonPearl) && World.On("canFakeFlipper")))));

        Locations["Waterfall Fairy - Right"].SetRequirements((locations, items) => items.Has(Id.Flippers)
                || (World.On("canWaterWalk") && (items.Has(Id.PegasusBoots)
                    || (items.Has(Id.MoonPearl) && World.On("canFakeFlipper")))));

        Entering = (locations, items) => items.Has(Id.RescueZelda);
    }
}
