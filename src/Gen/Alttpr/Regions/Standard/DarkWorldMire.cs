// From the generator of alttpr.com (sporchia/alttp_vt_randomizer), MIT License, Copyright (c) 2016 sporchia.
namespace Randomizer.Alttpr.Standard;

internal class DarkWorldMire : Region
{
    public DarkWorldMire(World world) : base(world)
    {
        Name = "Dark World";
        Locations = new Places
        {
            new Location(Spot.Chest, "Mire Shed - Left", this, 0xEA73),
            new Location(Spot.Chest, "Mire Shed - Right", this, 0xEA76),
        };
        Shops = new Shops
        {
            new Shop(ShopKind.TakeAny, "Dark Desert Fairy", 0x83, 0xC1, 0x0112, 0x56, this, (0xDBBC8, [0x58])),
            new Shop(ShopKind.TakeAny, "Dark Desert Hint", 0x83, 0xC1, 0x0112, 0x62, this, (0xDBBD4, [0x58])),
        };
    }

    public override void Initialize()
    {
        Shops["Dark Desert Fairy"].SetRequirements((locations, items) => items.Has(Id.MoonPearl)
                || ((World.On("canOWYBA") && items.HasABottle())
                    && (World.On("canOneFrameClipOW") || items.HasBottle(2)
                        || (items.Has(Id.MagicMirror) && items.Has(Id.BugCatchingNet) && World.On("canBunnyRevive"))
                        || (World.On("canBootsClip") && items.Has(Id.PegasusBoots)))));

        Shops["Dark Desert Hint"].SetRequirements((locations, items) => items.Has(Id.MoonPearl)
                || ((World.On("canOWYBA") && items.HasABottle())
                    && (World.On("canOneFrameClipOW") || items.HasBottle(2)
                        || (items.Has(Id.MagicMirror) && items.Has(Id.BugCatchingNet) && World.On("canBunnyRevive"))
                        || (World.On("canBootsClip") && items.Has(Id.PegasusBoots)))));

        Locations["Mire Shed - Left"].SetRequirements((locations, items) => items.Has(Id.MoonPearl)
                || ((World.On("canOWYBA") && items.HasABottle())
                    && (World.On("canOneFrameClipOW") || items.HasBottle(2)
                        || (items.Has(Id.MagicMirror) && items.Has(Id.BugCatchingNet) && World.On("canBunnyRevive"))
                        || (World.On("canBootsClip") && items.Has(Id.PegasusBoots))))
                || (World.On("canSuperBunny")
                    && items.Has(Id.MagicMirror)));

        Locations["Mire Shed - Right"].SetRequirements((locations, items) => items.Has(Id.MoonPearl)
                || ((World.On("canOWYBA") && items.HasABottle())
                    && (World.On("canOneFrameClipOW") || items.HasBottle(2)
                        || (items.Has(Id.MagicMirror) && items.Has(Id.BugCatchingNet) && World.On("canBunnyRevive"))
                        || (World.On("canBootsClip") && items.Has(Id.PegasusBoots))))
                || (World.On("canSuperBunny")
                    && items.Has(Id.MagicMirror)));

        Entering = (locations, items) => items.Has(Id.RescueZelda)
                && ((items.CanLiftDarkRocks() && (items.CanFly(World)
                    || (World.On("canBootsClip") && items.Has(Id.PegasusBoots))))
                    || World.On("canOneFrameClipOW")
                    || ((((items.Has(Id.MoonPearl) || (World.On("canBunnyRevive") && items.CanBunnyRevive(World)))
                        && (World.On("canBootsClip") && items.Has(Id.PegasusBoots)))
                        || (World.On("canMirrorWrap") && items.Has(Id.MagicMirror)))
                        && World.GetRegion("South Dark World").CanEnter(locations, items))
                    || (World.On("canOWYBA") && items.HasABottle()));
    }
}
