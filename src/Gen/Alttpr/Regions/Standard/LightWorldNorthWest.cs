// From the generator of alttpr.com (sporchia/alttp_vt_randomizer), MIT License, Copyright (c) 2016 sporchia.
namespace Randomizer.Alttpr.Standard;

internal class LightWorldNorthWest : Region
{
    public LightWorldNorthWest(World world) : base(world)
    {
        Name = "Light World";
        Locations = new Places
        {
            new Location(Spot.Pedestal, "Master Sword Pedestal", this, 0x289B0),
            new Location(Spot.Chest, "King's Tomb", this, 0xE97A),
            new Location(Spot.Chest, "Kakariko Tavern", this, 0xE9CE),
            new Location(Spot.Chest, "Chicken House", this, 0xE9E9),
            new Location(Spot.Chest, "Kakariko Well - Top", this, 0xEA8E),
            new Location(Spot.Chest, "Kakariko Well - Left", this, 0xEA91),
            new Location(Spot.Chest, "Kakariko Well - Middle", this, 0xEA94),
            new Location(Spot.Chest, "Kakariko Well - Right", this, 0xEA97),
            new Location(Spot.Chest, "Kakariko Well - Bottom", this, 0xEA9A),
            new Location(Spot.Chest, "Blind's Hideout - Top", this, 0xEB0F),
            new Location(Spot.Chest, "Blind's Hideout - Left", this, 0xEB12),
            new Location(Spot.Chest, "Blind's Hideout - Right", this, 0xEB15),
            new Location(Spot.Chest, "Blind's Hideout - Far Left", this, 0xEB18),
            new Location(Spot.Chest, "Blind's Hideout - Far Right", this, 0xEB1B),
            new Location(Spot.Chest, "Pegasus Rocks", this, 0xEB3F),
            new Location(Spot.Npc, "Bottle Merchant", this, 0x2EB18),
            new Location(Spot.Npc, "Magic Bat", this, 0x180015),
            new Location(Spot.BugCatchingKid, "Sick Kid", this, 0x339CF),
            new Location(Spot.Standing, "Lost Woods Hideout", this, 0x180000),
            new Location(Spot.Standing, "Lumberjack Tree", this, 0x180001),
            new Location(Spot.Standing, "Graveyard Ledge", this, 0x180004),
            new Location(Spot.Standing, "Mushroom", this, 0x180013),
        };
        Shops = new Shops
        {
            new Shop(ShopKind.Plain, "Light World Kakariko Shop", 0x03, 0xA0, 0x011F, 0x46, this),
            // Caves with one way in and no item.
            new Shop(ShopKind.TakeAny, "Fortune Teller (Light)", 0x83, 0xA0, 0x011F, 0x65, this, (0xDBBD7, [0x46])),
            new Shop(ShopKind.TakeAny, "Bush Covered House", 0x83, 0xA0, 0x011F, 0x44, this, (0xDBBB6, [0x46])),
            new Shop(ShopKind.TakeAny, "Lost Woods Gamble", 0x83, 0xA0, 0x0112, 0x3C, this, (0xDBBAE, [0x58])),
            new Shop(ShopKind.TakeAny, "Lumberjack House", 0x83, 0xA0, 0x011F, 0x76, this, (0xDBBE8, [0x46])),
            new Shop(ShopKind.TakeAny, "Snitch Lady East", 0x83, 0xA0, 0x011F, 0x3E, this, (0xDBBB0, [0x46])),
            new Shop(ShopKind.TakeAny, "Snitch Lady West", 0x83, 0xA0, 0x011F, 0x3F, this, (0xDBBB1, [0x46])),
            new Shop(ShopKind.TakeAny, "Bomb Hut", 0x83, 0xA0, 0x011F, 0x4A, this, (0xDBBBC, [0x46])),
        };

        Shops["Light World Kakariko Shop"].ClearInventory()
            .AddInventory(0, World.Item(Id.RedPotion), 150)
            .AddInventory(1, World.Item(Id.Heart), 10)
            .AddInventory(2, World.Item(Id.TenBombs), 50);
    }

    public override void Initialize()
    {
        Shops["Bomb Hut"].SetRequirements((locations, items) => items.CanBombThings());

        Locations["Master Sword Pedestal"].SetRequirements((locations, items) => (World.Text("itemPlacement") != "basic" || items.Has(Id.BookOfMudora))
                && items.Has(Id.PendantOfPower)
                && items.Has(Id.PendantOfWisdom)
                && items.Has(Id.PendantOfCourage));

        Locations["King's Tomb"].SetRequirements((locations, items) => items.Has(Id.PegasusBoots)
                && (World.On("canBootsClip")
                    || items.CanLiftDarkRocks()
                    || World.On("canOneFrameClipOW")
                    || (World.On("canSuperSpeed") && items.CanSpinSpeed())
                    || (items.Has(Id.MagicMirror) && World.GetRegion("North West Dark World").CanEnter(locations, items)
                        && (items.Has(Id.MoonPearl) || (items.HasABottle() && World.On("canOWYBA"))
                            || (World.On("canBunnyRevive") && items.CanBunnyRevive(World))))));

        Locations["Pegasus Rocks"].SetRequirements((locations, items) => items.Has(Id.PegasusBoots));

        Locations["Magic Bat"].SetRequirements((locations, items) => items.Has(Id.Powder)
                && (items.Has(Id.Hammer)
                    || (((World.On("canBootsClip") && items.Has(Id.PegasusBoots))
                        || World.On("canOneFrameClipOW")) && World.On("canTransitionWrapped")
                        && (items.Has(Id.Flippers) || World.On("canFakeFlipper")))
                    || (items.Has(Id.MagicMirror)
                        && ((World.On("canMirrorWrap") && World.GetRegion("North West Dark World").CanEnter(locations, items))
                            || ((items.Has(Id.MoonPearl) || (items.HasABottle() && World.On("canOWYBA"))
                                || (World.On("canBunnyRevive") && items.CanBunnyRevive(World)))
                                && ((items.CanLiftDarkRocks() && World.GetRegion("North West Dark World").CanEnter(locations, items))
                                    || (World.On("canSuperSpeed") && items.CanSpinSpeed()
                                        && (items.Has(Id.Flippers) || World.On("canFakeFlipper"))
                                        && World.GetRegion("North East Dark World").CanEnter(locations, items))))))));

        Locations["Sick Kid"].SetRequirements((locations, items) => items.HasABottle());

        Locations["Lumberjack Tree"].SetRequirements((locations, items) => items.Has(Id.DefeatAgahnim) && items.Has(Id.PegasusBoots));

        Locations["Graveyard Ledge"].SetRequirements((locations, items) => (World.On("canBootsClip") && items.Has(Id.PegasusBoots))
                || (World.On("canSuperSpeed") && items.CanSpinSpeed())
                || World.On("canOneFrameClipOW")
                || (items.Has(Id.MagicMirror) && World.GetRegion("North West Dark World").CanEnter(locations, items)
                    && (items.Has(Id.MoonPearl) || (items.HasABottle() && World.On("canOWYBA"))
                        || (World.On("canBunnyRevive") && items.CanBunnyRevive(World)))));

        Entering = (locations, items) => items.Has(Id.RescueZelda);
    }
}
