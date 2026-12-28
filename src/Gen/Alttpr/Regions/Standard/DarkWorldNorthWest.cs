// From the generator of alttpr.com (sporchia/alttp_vt_randomizer), MIT License, Copyright (c) 2016 sporchia.
namespace Randomizer.Alttpr.Standard;

internal class DarkWorldNorthWest : Region
{
    public DarkWorldNorthWest(World world) : base(world)
    {
        Name = "Dark World";
        Locations = new Places
        {
            new Location(Spot.Chest, "Brewery", this, 0xE9EC),
            new Location(Spot.Chest, "C-Shaped House", this, 0xE9EF),
            new Location(Spot.Chest, "Chest Game", this, 0xEDA8),
            new Location(Spot.Standing, "Hammer Pegs", this, 0x180006),
            new Location(Spot.Standing, "Bumper Cave", this, 0x180146),
            new Location(Spot.Npc, "Blacksmith", this, world.On("region.swordsInPool", true) ? 0x18002A : 0x3355C),
            new Location(Spot.Npc, "Purple Chest", this, 0x33D68),
        };
        Shops = new Shops
        {
            new Shop(ShopKind.Plain, "Dark World Forest Shop", 0x03, 0xC1, 0x0110, 0x75, this),
            new Shop(ShopKind.Plain, "Dark World Lumberjack Hut Shop", 0x03, 0xC1, 0x010F, 0x57, this),
            new Shop(ShopKind.Plain, "Dark World Outcasts Shop", 0x03, 0xC1, 0x010F, 0x60, this),
            // Caves with one way in and no item.
            new Shop(ShopKind.TakeAny, "Dark Sanctuary Hint", 0x83, 0xC1, 0x0112, 0x5A, this, (0xDBBCC, [0x58])),
            new Shop(ShopKind.TakeAny, "Fortune Teller (Dark)", 0x83, 0xC1, 0x010F, 0x66, this, (0xDBBD8, [0x60])),
        };

        Shops["Dark World Forest Shop"].ClearInventory()
            .AddInventory(0, World.Item(Id.RedShield), 500)
            .AddInventory(1, World.Item(Id.Bee), 10)
            .AddInventory(2, World.Item(Id.TenArrows), 30);
        Shops["Dark World Lumberjack Hut Shop"].ClearInventory()
            .AddInventory(0, World.Item(Id.RedPotion), 150)
            .AddInventory(1, World.Item(Id.BlueShield), 50)
            .AddInventory(2, World.Item(Id.TenBombs), 50);
        Shops["Dark World Outcasts Shop"].ClearInventory()
            .AddInventory(0, World.Item(Id.RedPotion), 150)
            .AddInventory(1, World.Item(Id.BlueShield), 50)
            .AddInventory(2, World.Item(Id.TenBombs), 50);
    }

    public override void Initialize()
    {
        Shops["Dark World Outcasts Shop"].SetRequirements((locations, items) => items.Has(Id.Hammer) && (items.Has(Id.MoonPearl)
                || (World.On("canOWYBA") && items.HasABottle())
                || (World.On("canBunnyRevive") && items.CanBunnyRevive(World))));

        Locations["Brewery"].SetRequirements((locations, items) => items.CanBombThings() && (items.Has(Id.MoonPearl)
                || (World.On("canOWYBA") && items.HasABottle())
                || (World.On("canBunnyRevive") && items.CanBunnyRevive(World))));

        Locations["C-Shaped House"].SetRequirements((locations, items) => items.Has(Id.MoonPearl) || World.On("canSuperBunny")
                || (World.On("canOWYBA") && items.HasABottle())
                || (World.On("canBunnyRevive") && items.CanBunnyRevive(World)));

        Locations["Chest Game"].SetRequirements((locations, items) => items.Has(Id.MoonPearl) || World.On("canSuperBunny")
                || (World.On("canOWYBA") && items.HasABottle())
                || (World.On("canBunnyRevive") && items.CanBunnyRevive(World)));

        Locations["Hammer Pegs"].SetRequirements((locations, items) => items.Has(Id.Hammer) && (items.Has(Id.MoonPearl)
                || (World.On("canOWYBA") && items.HasABottle())
                || (World.On("canBunnyRevive") && items.CanBunnyRevive(World)))
                && (items.CanLiftDarkRocks()
                    || (items.Has(Id.MagicMirror) && World.On("canMirrorWrap"))
                    || ((World.On("canFakeFlipper") || items.Has(Id.Flippers))
                        && (World.On("canOneFrameClipOW")
                            || (World.On("canBootsClip") && items.Has(Id.PegasusBoots))
                            || (World.On("canSuperSpeed") && items.CanSpinSpeed())))));

        Locations["Bumper Cave"].SetRequirements((locations, items) => World.On("canOneFrameClipOW")
                || ((items.Has(Id.MoonPearl)
                    || (World.On("canOWYBA") && items.HasABottle())
                    || (World.On("canBunnyRevive") && items.CanBunnyRevive(World)))
                    && ((World.On("canBootsClip") && items.Has(Id.PegasusBoots))
                        || ((World.Text("itemPlacement") != "basic" || items.Has(Id.Hookshot))
                            && items.CanLiftRocks() && items.Has(Id.Cape)))));

        Locations["Blacksmith"].SetRequirements((locations, items) => (World.Text("itemPlacement") != "basic" || items.Has(Id.MagicMirror))
                && (((items.Has(Id.MoonPearl)
                    || (World.On("canOWYBA") && items.HasABottle())
                    || (World.On("canBunnyRevive") && items.CanBunnyRevive(World)))
                    && items.CanLiftDarkRocks())
                    || ((World.On("canOWYBA") && items.HasABottle())
                        && (World.On("canOneFrameClipOW")
                            || (World.On("canBootsClip") && items.Has(Id.PegasusBoots)
                                && (items.Has(Id.MoonPearl) || items.HasBottle(2)))))));

        Locations["Purple Chest"].SetRequirements((locations, items) => locations["Blacksmith"].CanAccess(items)
                && ((items.Has(Id.MagicMirror) && World.On("canMirrorWrap"))
                    || ((items.Has(Id.MoonPearl)
                        || (World.On("canOWYBA") && items.HasABottle())
                        || (World.On("canBunnyRevive") && items.CanBunnyRevive(World)))
                        && (items.CanLiftDarkRocks()
                            || ((World.On("canFakeFlipper") || items.Has(Id.Flippers))
                                && (World.On("canOneFrameClipOW")
                                    || (World.On("canBootsClip") && items.Has(Id.PegasusBoots))
                                    || (World.On("canSuperSpeed") && items.CanSpinSpeed())))))));

        Entering = (locations, items) => items.Has(Id.RescueZelda)
                && (World.On("canOneFrameClipOW")
                    || (World.On("canOWYBA") && items.HasABottle())
                    || (World.GetRegion("West Death Mountain").CanEnter(locations, items) && items.Has(Id.MagicMirror)
                        && (World.On("canMirrorClip")
                            || (World.On("canMirrorWrap")
                                && ((World.On("canBootsClip") && items.Has(Id.PegasusBoots))
                                    || (World.On("canSuperSpeed") && items.CanSpinSpeed())))))
                    || (World.On("canBunnySurf") && World.On("canMirrorWrap") && items.Has(Id.MagicMirror)
                        && items.Has(Id.Flippers) && items.Has(Id.DefeatAgahnim))
                    || (items.Has(Id.MoonPearl)
                        && ((World.GetRegion("North East Dark World").CanEnter(locations, items)
                            && ((items.Has(Id.Hookshot) || (World.On("canMirrorWrap") && items.Has(Id.MagicMirror)))
                                && (items.CanLiftRocks() || items.Has(Id.Hammer)
                                    || (items.Has(Id.Flippers)
                                        || (World.On("canBunnyRevive") && items.CanBunnyRevive(World))))))
                            || (items.Has(Id.Hammer) && items.CanLiftRocks())
                            || items.CanLiftDarkRocks()
                            || (World.On("canBootsClip") && items.Has(Id.PegasusBoots))
                            || (World.On("canSuperSpeed") && items.CanSpinSpeed()))));
    }
}
