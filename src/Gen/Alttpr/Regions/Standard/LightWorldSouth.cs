// From the generator of alttpr.com (sporchia/alttp_vt_randomizer), MIT License, Copyright (c) 2016 sporchia.
namespace Randomizer.Alttpr.Standard;

internal class LightWorldSouth : Region
{
    public LightWorldSouth(World world) : base(world)
    {
        Name = "Light World";
        Locations = new Places
        {
            new Location(Spot.Chest, "Floodgate Chest", this, 0xE98C),
            new Location(Spot.Chest, "Link's House", this, 0xE9BC),
            new Location(Spot.Chest, "Aginah's Cave", this, 0xE9F2),
            new Location(Spot.Chest, "Mini Moldorm Cave - Far Left", this, 0xEB42),
            new Location(Spot.Chest, "Mini Moldorm Cave - Left", this, 0xEB45),
            new Location(Spot.Chest, "Mini Moldorm Cave - Right", this, 0xEB48),
            new Location(Spot.Chest, "Mini Moldorm Cave - Far Right", this, 0xEB4B),
            new Location(Spot.Chest, "Ice Rod Cave", this, 0xEB4E),
            new Location(Spot.Npc, "Hobo", this, 0x33E7D),
            new Location(Spot.Bombos, "Bombos Tablet", this, 0x180017),
            new Location(Spot.Standing, "Cave 45", this, 0x180003),
            new Location(Spot.Standing, "Checkerboard Cave", this, 0x180005),
            new Location(Spot.Npc, "Mini Moldorm Cave - NPC", this, 0x180010),
            new Location(Spot.Dash, "Library", this, 0x180012),
            new Location(Spot.Standing, "Maze Race", this, 0x180142),
            new Location(Spot.Standing, "Desert Ledge", this, 0x180143),
            new Location(Spot.Standing, "Lake Hylia Island", this, 0x180144),
            new Location(Spot.Standing, "Sunken Treasure", this, 0x180145),
            new Location(Spot.HauntedGrove, "Flute Spot", this, 0x18014A),
        };
        Shops = new Shops
        {
            new Shop(ShopKind.Plain, "Light World Lake Hylia Shop", 0x03, 0xA0, 0x0112, 0x58, this),
            new Shop(ShopKind.Upgrade, "Capacity Upgrade", 0x12, 0x04, 0x0115, 0x5D, this),
            // Caves with one way in and no item.
            new Shop(ShopKind.TakeAny, "20 Rupee Cave", 0x83, 0xA0, 0x0112, 0x7B, this, (0xDBBED, [0x58])),
            new Shop(ShopKind.TakeAny, "50 Rupee Cave", 0x83, 0xA0, 0x0112, 0x79, this, (0xDBBEB, [0x58])),
            new Shop(ShopKind.TakeAny, "Bonk Fairy (Light)", 0x83, 0xA0, 0x0112, 0x77, this, (0xDBBE9, [0x58])),
            new Shop(ShopKind.TakeAny, "Desert Fairy", 0x83, 0xA0, 0x0112, 0x72, this, (0xDBBE4, [0x58])),
            new Shop(ShopKind.TakeAny, "Good Bee Cave", 0x83, 0xA0, 0x0112, 0x6B, this, (0xDBBDD, [0x58])),
            new Shop(ShopKind.TakeAny, "Lake Hylia Fortune Teller", 0x83, 0xA0, 0x011F, 0x73, this, (0xDBBE5, [0x46])),
            new Shop(ShopKind.TakeAny, "Light Hype Fairy", 0x83, 0xA0, 0x0112, 0x6C, this, (0xDBBDE, [0x58])),
            new Shop(ShopKind.TakeAny, "Kakariko Gamble Game", 0x83, 0xA0, 0x011F, 0x67, this, (0xDBBD9, [0x46])),
        };

        Shops["Capacity Upgrade"].ClearInventory()
            .AddInventory(0, World.Item(Id.BombUpgrade5), 100, 7)
            .AddInventory(1, World.Item(Id.ArrowUpgrade5), 100, 7);

        Shops["Light World Lake Hylia Shop"].ClearInventory()
            .AddInventory(0, World.Item(Id.RedPotion), 150)
            .AddInventory(1, World.Item(Id.Heart), 10)
            .AddInventory(2, World.Item(Id.TenBombs), 50);
    }

    public override void Initialize()
    {
        Shops["20 Rupee Cave"].SetRequirements((locations, items) => items.CanLiftRocks());

        Shops["50 Rupee Cave"].SetRequirements((locations, items) => items.CanLiftRocks());

        Shops["Bonk Fairy (Light)"].SetRequirements((locations, items) => items.Has(Id.PegasusBoots));

        Shops["Light Hype Fairy"].SetRequirements((locations, items) => items.CanBombThings());

        Shops["Capacity Upgrade"].SetRequirements((locations, items) => (World.On("canWaterWalk") && items.Has(Id.PegasusBoots))
                || World.On("canFakeFlipper") || items.Has(Id.Flippers));

        Locations["Aginah's Cave"].SetRequirements((locations, items) => items.CanBombThings());

        Locations["Mini Moldorm Cave - Far Left"].SetRequirements((locations, items) => items.CanBombThings() && items.CanKillMostThings(World));

        Locations["Mini Moldorm Cave - Left"].SetRequirements((locations, items) => items.CanBombThings() && items.CanKillMostThings(World));

        Locations["Mini Moldorm Cave - Right"].SetRequirements((locations, items) => items.CanBombThings() && items.CanKillMostThings(World));

        Locations["Mini Moldorm Cave - Far Right"].SetRequirements((locations, items) => items.CanBombThings() && items.CanKillMostThings(World));

        Locations["Mini Moldorm Cave - NPC"].SetRequirements((locations, items) => items.CanBombThings() && items.CanKillMostThings(World));

        Locations["Hobo"].SetRequirements((locations, items) => (World.On("canWaterWalk") && items.Has(Id.PegasusBoots))
                || World.On("canFakeFlipper") || items.Has(Id.Flippers));

        Locations["Bombos Tablet"].SetRequirements((locations, items) => items.Has(Id.BookOfMudora) && (items.HasSword(2)
                || (World.Text("mode.weapons") == "swordless" && items.Has(Id.Hammer)))
                && (World.On("canOneFrameClipOW")
                    || (World.On("canBootsClip") && items.Has(Id.PegasusBoots))
                    || (items.Has(Id.MagicMirror) && World.GetRegion("South Dark World").CanEnter(locations, items))));

        Locations["Cave 45"].SetRequirements((locations, items) => World.On("canOneFrameClipOW")
                || (World.On("canBootsClip") && items.Has(Id.PegasusBoots))
                || (items.Has(Id.MagicMirror) && World.GetRegion("South Dark World").CanEnter(locations, items)));

        Locations["Checkerboard Cave"].SetRequirements((locations, items) => items.CanLiftRocks()
                && (World.On("canOneFrameClipOW")
                    || (World.On("canBootsClip") && items.Has(Id.PegasusBoots))
                    || (items.Has(Id.MagicMirror) && World.GetRegion("Mire").CanEnter(locations, items))));

        Locations["Library"].SetRequirements((locations, items) => items.Has(Id.PegasusBoots));

        Locations["Desert Ledge"].SetRequirements((locations, items) => World.GetRegion("Desert Palace").CanEnter(locations, items));

        Locations["Lake Hylia Island"].SetRequirements((locations, items) => World.On("canOneFrameClipOW")
                || (World.On("canBootsClip") && items.Has(Id.PegasusBoots))
                || (items.Has(Id.MagicMirror) && World.On("canWaterWalk") && items.Has(Id.PegasusBoots)
                    && (items.Has(Id.MoonPearl) || (World.On("canOWYBA") && items.HasABottle()))
                    && World.GetRegion("North West Dark World").CanEnter(locations, items))
                || (items.Has(Id.Flippers) && items.Has(Id.MagicMirror)
                    && (World.On("canBunnySurf")
                        || items.Has(Id.MoonPearl) || (World.On("canOWYBA") && items.HasABottle()))
                    && World.GetRegion("North East Dark World").CanEnter(locations, items)));

        Locations["Flute Spot"].SetRequirements((locations, items) => items.Has(Id.Shovel));

        Entering = (locations, items) => items.Has(Id.RescueZelda);
    }
}
