// From the generator of alttpr.com (sporchia/alttp_vt_randomizer), MIT License, Copyright (c) 2016 sporchia.
namespace Randomizer.Alttpr.Standard;

internal class LightWorldDeathMountainEast : Region
{
    public LightWorldDeathMountainEast(World world) : base(world)
    {
        Name = "Death Mountain";
        Locations = new Places
        {
            new Location(Spot.Chest, "Spiral Cave", this, 0xE9BF),
            new Location(Spot.Chest, "Mimic Cave", this, 0xE9C5),
            new Location(Spot.Chest, "Paradox Cave Lower - Far Left", this, 0xEB2A),
            new Location(Spot.Chest, "Paradox Cave Lower - Left", this, 0xEB2D),
            new Location(Spot.Chest, "Paradox Cave Lower - Right", this, 0xEB30),
            new Location(Spot.Chest, "Paradox Cave Lower - Far Right", this, 0xEB33),
            new Location(Spot.Chest, "Paradox Cave Lower - Middle", this, 0xEB36),
            new Location(Spot.Chest, "Paradox Cave Upper - Left", this, 0xEB39),
            new Location(Spot.Chest, "Paradox Cave Upper - Right", this, 0xEB3C),
            new Location(Spot.Standing, "Floating Island", this, 0x180141),
        };
        Shops = new Shops
        {
            new Shop(ShopKind.Plain, "Light World Death Mountain Shop", 0x43, 0xA0, 0x00FF, 0x00, this),

            new Shop(ShopKind.TakeAny, "Hookshot Fairy", 0x83, 0xA0, 0x0112, 0x50, this, (0xDBBC2, [0x58])),
        };

        Shops["Light World Death Mountain Shop"].ClearInventory()
            .AddInventory(0, World.Item(Id.RedPotion), 150)
            .AddInventory(1, World.Item(Id.Heart), 10)
            .AddInventory(2, World.Item(Id.TenBombs), 50);
    }

    public override void Initialize()
    {
        Shops["Light World Death Mountain Shop"].SetRequirements((locations, items) => items.CanBombThings());

        Locations["Mimic Cave"].SetRequirements((locations, items) => items.Has(Id.Hammer) && items.Has(Id.MagicMirror)
                && (World.On("canMirrorClip")
                    || (World.On("canBootsClip") && items.Has(Id.PegasusBoots)
                        && (items.Has(Id.MoonPearl) || (World.On("canOWYBA") && items.Has(Id.Bottle))))
                    || (World.On("canSuperSpeed") && items.CanSpinSpeed() && items.Has(Id.MoonPearl)
                        && World.GetRegion("East Dark World Death Mountain").CanEnter(locations, items))
                    || World.On("canOneFrameClipOW")
                    || (items.Has(Id.KeyD7, 2) && World.GetRegion("Turtle Rock").CanEnter(locations, items))));

        Locations["Floating Island"].SetRequirements((locations, items) => (World.On("canBootsClip") && items.Has(Id.PegasusBoots))
                || (World.On("canOWYBA") && items.Has(Id.Bottle))
                || World.On("canOneFrameClipOW")
                || (items.Has(Id.MagicMirror)
                    && ((items.Has(Id.MoonPearl) && items.CanBombThings() && items.CanLiftRocks())
                        || World.On("canMirrorWrap"))
                    && World.GetRegion("East Dark World Death Mountain").CanEnter(locations, items)));

        Entering = (locations, items) => items.Has(Id.RescueZelda)
                && (World.On("canOneFrameClipOW")
                    || (World.On("canBootsClip") && items.Has(Id.PegasusBoots))
                    || (World.On("canSuperSpeed") && items.CanSpinSpeed())
                    || ((((World.On("canMirrorClip") || World.On("canMirrorWrap"))
                        && items.Has(Id.MagicMirror)) || items.Has(Id.Hookshot))
                        && World.GetRegion("West Death Mountain").CanEnter(locations, items))
                    || (items.Has(Id.Hammer) && World.GetRegion("Tower of Hera").CanEnter(locations, items)));
    }
}
