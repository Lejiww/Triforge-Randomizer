// From the generator of alttpr.com (sporchia/alttp_vt_randomizer), MIT License, Copyright (c) 2016 sporchia.
namespace Randomizer.Alttpr.Standard;

internal class DarkWorldDeathMountainEast : Region
{
    public DarkWorldDeathMountainEast(World world) : base(world)
    {
        Name = "Dark World";
        Locations = new Places
        {
            new Location(Spot.Chest, "Superbunny Cave - Top", this, 0xEA7C),
            new Location(Spot.Chest, "Superbunny Cave - Bottom", this, 0xEA7F),
            new Location(Spot.Chest, "Hookshot Cave - Top Right", this, 0xEB51),
            new Location(Spot.Chest, "Hookshot Cave - Top Left", this, 0xEB54),
            new Location(Spot.Chest, "Hookshot Cave - Bottom Left", this, 0xEB57),
            new Location(Spot.Chest, "Hookshot Cave - Bottom Right", this, 0xEB5A),
        };
        Shops = new Shops
        {
            new Shop(ShopKind.Plain, "Dark World Death Mountain Shop", 0x03, 0xC1, 0x0112, 0x6E, this),
        };

        Shops["Dark World Death Mountain Shop"].ClearInventory()
            .AddInventory(0, World.Item(Id.RedPotion), 150)
            .AddInventory(1, World.Item(Id.Heart), 10)
            .AddInventory(2, World.Item(Id.TenBombs), 50);
    }

    public override void Initialize()
    {
        Locations["Superbunny Cave - Top"].SetRequirements((locations, items) => World.On("canSuperBunny") || items.Has(Id.MoonPearl)
                || ((World.On("canOWYBA") && items.HasABottle())
                    && ((World.On("canBootsClip") && items.Has(Id.PegasusBoots))
                        || World.On("canOneFrameClipOW"))));

        Locations["Superbunny Cave - Bottom"].SetRequirements((locations, items) => World.On("canSuperBunny") || items.Has(Id.MoonPearl)
                || ((World.On("canOWYBA") && items.HasABottle())
                    && ((World.On("canBootsClip") && items.Has(Id.PegasusBoots))
                        || World.On("canOneFrameClipOW"))));

        Locations["Hookshot Cave - Top Right"].SetRequirements((locations, items) => items.Has(Id.Hookshot)
                && ((items.Has(Id.MoonPearl) || (World.On("canOWYBA") && items.HasABottle()))
                    && (items.CanLiftRocks() || World.On("canOneFrameClipOW")
                        || (World.On("canBootsClip") && items.Has(Id.PegasusBoots)))));

        Locations["Hookshot Cave - Top Left"].SetRequirements((locations, items) => items.Has(Id.Hookshot)
                && ((items.Has(Id.MoonPearl) || (World.On("canOWYBA") && items.HasABottle()))
                    && (items.CanLiftRocks() || World.On("canOneFrameClipOW")
                        || (World.On("canBootsClip") && items.Has(Id.PegasusBoots)))));

        Locations["Hookshot Cave - Bottom Left"].SetRequirements((locations, items) => items.Has(Id.Hookshot)
                && ((items.Has(Id.MoonPearl) || (World.On("canOWYBA") && items.HasABottle()))
                    && (items.CanLiftRocks() || World.On("canOneFrameClipOW")
                        || (World.On("canBootsClip") && items.Has(Id.PegasusBoots)))));

        Locations["Hookshot Cave - Bottom Right"].SetRequirements((locations, items) => (items.Has(Id.Hookshot) || (World.Text("itemPlacement") != "basic" && items.Has(Id.PegasusBoots)))
                && ((items.Has(Id.MoonPearl) || (World.On("canOWYBA") && items.HasABottle()))
                    && (items.CanLiftRocks() || World.On("canOneFrameClipOW")
                        || (World.On("canBootsClip") && items.Has(Id.PegasusBoots)))));

        Entering = (locations, items) => items.Has(Id.RescueZelda)
                && ((items.CanLiftDarkRocks()
                    && World.GetRegion("East Death Mountain").CanEnter(locations, items))
                    || (World.On("canBootsClip") && items.Has(Id.PegasusBoots)
                        && (items.Has(Id.MoonPearl) || items.Has(Id.Hammer)
                            || (World.On("canOWYBA") && items.HasABottle())))
                    || World.On("canOneFrameClipOW")
                    || (World.GetRegion("West Death Mountain").CanEnter(locations, items)
                        && (World.On("canMirrorClip") || World.On("canMirrorWrap"))
                        && items.Has(Id.MagicMirror)));
    }
}
