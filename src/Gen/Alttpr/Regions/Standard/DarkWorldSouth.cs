// From the generator of alttpr.com (sporchia/alttp_vt_randomizer), MIT License, Copyright (c) 2016 sporchia.
namespace Randomizer.Alttpr.Standard;

internal class DarkWorldSouth : Region
{
    public DarkWorldSouth(World world) : base(world)
    {
        Name = "Dark World";
        Locations = new Places
        {
            new Location(Spot.Chest, "Hype Cave - Top", this, 0xEB1E),
            new Location(Spot.Chest, "Hype Cave - Middle Right", this, 0xEB21),
            new Location(Spot.Chest, "Hype Cave - Middle Left", this, 0xEB24),
            new Location(Spot.Chest, "Hype Cave - Bottom", this, 0xEB27),
            new Location(Spot.Npc, "Stumpy", this, 0x330C7),
            new Location(Spot.Npc, "Hype Cave - NPC", this, 0x180011),
            new Location(Spot.Dig, "Digging Game", this, 0x180148),
        };
        Shops = new Shops
        {
            new Shop(ShopKind.Plain, "Dark World Lake Hylia Shop", 0x03, 0xC1, 0x010F, 0x74, this),
            // Caves with one way in and no item.
            new Shop(ShopKind.TakeAny, "Archery Game", 0x83, 0xC1, 0x010F, 0x59, this, (0xDBBCB, [0x60])),
            new Shop(ShopKind.TakeAny, "Bonk Fairy (Dark)", 0x83, 0xC1, 0x0112, 0x78, this, (0xDBBEA, [0x58])),
            new Shop(ShopKind.TakeAny, "Dark Lake Hylia Ledge Fairy", 0x83, 0xC1, 0x0112, 0x81, this, (0xDBBF3, [0x58])),
            new Shop(ShopKind.TakeAny, "Dark Lake Hylia Ledge Hint", 0x83, 0xC1, 0x0112, 0x6A, this, (0xDBBDC, [0x58])),
            new Shop(ShopKind.TakeAny, "Dark Lake Hylia Ledge Spike Cave", 0x83, 0xC1, 0x0112, 0x7C, this, (0xDBBEE, [0x58])),
        };

        Shops["Dark World Lake Hylia Shop"].ClearInventory()
            .AddInventory(0, World.Item(Id.RedPotion), 150)
            .AddInventory(1, World.Item(Id.BlueShield), 50)
            .AddInventory(2, World.Item(Id.TenBombs), 50);
    }

    public override void Initialize()
    {
        Locations["Hype Cave - Top"].SetRequirements((locations, items) => items.Has(Id.MoonPearl)
                || (World.On("canOWYBA") && items.HasABottle())
                || (World.On("canBunnyRevive") && items.CanBunnyRevive(World)));

        Locations["Hype Cave - Middle Right"].SetRequirements((locations, items) => items.Has(Id.MoonPearl)
                || (World.On("canOWYBA") && items.HasABottle())
                || (World.On("canBunnyRevive") && items.CanBunnyRevive(World)));

        Locations["Hype Cave - Middle Left"].SetRequirements((locations, items) => items.Has(Id.MoonPearl)
                || (World.On("canOWYBA") && items.HasABottle())
                || (World.On("canBunnyRevive") && items.CanBunnyRevive(World)));

        Locations["Hype Cave - Bottom"].SetRequirements((locations, items) => items.Has(Id.MoonPearl)
                || (World.On("canOWYBA") && items.HasABottle())
                || (World.On("canBunnyRevive") && items.CanBunnyRevive(World)));

        Locations["Hype Cave - NPC"].SetRequirements((locations, items) => items.Has(Id.MoonPearl)
                || (World.On("canOWYBA") && items.HasABottle())
                || (World.On("canBunnyRevive") && items.CanBunnyRevive(World)));

        Locations["Stumpy"].SetRequirements((locations, items) => items.Has(Id.MoonPearl)
                || (World.On("canOWYBA") && items.HasABottle())
                || (World.On("canBunnyRevive") && items.CanBunnyRevive(World))
                || (items.Has(Id.MagicMirror) && World.On("canMirrorWrap")));

        Locations["Digging Game"].SetRequirements((locations, items) => items.Has(Id.MoonPearl)
                || (World.On("canOWYBA") && items.HasABottle())
                || (World.On("canBunnyRevive") && items.CanBunnyRevive(World)));

        Shops["Bonk Fairy (Dark)"].SetRequirements((locations, items) => items.Has(Id.PegasusBoots)
                && (items.Has(Id.MoonPearl)
                    || (World.On("canOWYBA") && items.HasABottle())
                    || (World.On("canBunnyRevive") && items.CanBunnyRevive(World))));

        Shops["Dark Lake Hylia Ledge Fairy"].SetRequirements((locations, items) => (items.CanBombThings() || (items.Has(Id.PegasusBoots) && World.On("canBootsClip")))
                && (items.Has(Id.Flippers)
                    || (World.GetRegion("North West Dark World").CanEnter(locations, items)
                        && World.On("canFakeFlipper") && (!World.On("region.cantTakeDamage")))
                    || (World.On("canBunnyRevive") && items.CanBunnyRevive(World)))
                && (items.Has(Id.MoonPearl)
                    || (World.On("canOWYBA") && items.HasABottle())
                    || (World.On("canBunnyRevive") && items.CanBunnyRevive(World))));

        Shops["Dark Lake Hylia Ledge Hint"].SetRequirements((locations, items) => (items.Has(Id.Flippers)
                || (World.GetRegion("North West Dark World").CanEnter(locations, items)
                    && World.On("canFakeFlipper") && (!World.On("region.cantTakeDamage")))
                || (World.On("canBunnyRevive") && items.CanBunnyRevive(World)))
                && (items.Has(Id.MoonPearl)
                    || (World.On("canOWYBA") && items.HasABottle())
                    || (World.On("canBunnyRevive") && items.CanBunnyRevive(World))));

        Shops["Dark Lake Hylia Ledge Spike Cave"].SetRequirements((locations, items) => items.CanLiftRocks()
                && (items.Has(Id.Flippers)
                    || (World.GetRegion("North West Dark World").CanEnter(locations, items)
                        && World.On("canFakeFlipper") && (!World.On("region.cantTakeDamage")))
                    || (World.On("canBunnyRevive") && items.CanBunnyRevive(World)))
                && (items.Has(Id.MoonPearl)
                    || (World.On("canOWYBA") && items.HasABottle())
                    || (World.On("canBunnyRevive") && items.CanBunnyRevive(World))));

        Entering = (locations, items) => items.Has(Id.RescueZelda)
                && ((World.On("canOWYBA") && items.HasABottle())
                    || ((items.Has(Id.MoonPearl) || (World.On("canBunnyRevive") && items.CanBunnyRevive(World)))
                        && (World.GetRegion("North East Dark World").CanEnter(locations, items)
                            && (items.Has(Id.Hammer)
                                || (World.On("canSuperSpeed") && items.CanSpinSpeed()
                                    && (World.On("canFakeFlipper") || items.Has(Id.Flippers))))))
                    || World.GetRegion("North West Dark World").CanEnter(locations, items));
    }
}
