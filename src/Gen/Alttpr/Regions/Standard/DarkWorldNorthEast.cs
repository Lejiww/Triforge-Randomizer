// From the generator of alttpr.com (sporchia/alttp_vt_randomizer), MIT License, Copyright (c) 2016 sporchia.
namespace Randomizer.Alttpr.Standard;

internal class DarkWorldNorthEast : Region
{
    public DarkWorldNorthEast(World world) : base(world)
    {
        Name = "Dark World";
        Locations = new Places
        {
            new Location(Spot.Standing, "Catfish", this, 0xEE185),
            new Location(Spot.Standing, "Pyramid", this, 0x180147),
            new Location(Spot.Trade, "Pyramid Fairy - Sword", this, 0x180028),
            new Location(Spot.Trade, "Pyramid Fairy - Bow", this, 0x34914),
            new Location(Spot.PrizeEvent, "Ganon", this),
        };

        if (World.On("region.swordsInPool", true)) {
            Locations.AddItem(new Location(Spot.Chest, "Pyramid Fairy - Left", this, 0xE980));
            Locations.AddItem(new Location(Spot.Chest, "Pyramid Fairy - Right", this, 0xE983));
        }

        Shops = new Shops
        {
            new Shop(ShopKind.Plain, "Dark World Potion Shop", 0x03, 0xC1, 0x010F, 0x6F, this),
            // Caves with one way in and no item.
            new Shop(ShopKind.TakeAny, "Dark Lake Hylia Fairy", 0x83, 0xC1, 0x0112, 0x6D, this, (0xDBBDF, [0x58])),
            new Shop(ShopKind.TakeAny, "East Dark World Hint", 0x83, 0xC1, 0x0112, 0x69, this, (0xDBBDB, [0x58])),
            new Shop(ShopKind.TakeAny, "Palace of Darkness Hint", 0x83, 0xC1, 0x010F, 0x68, this, (0xDBBDA, [0x60])),
        };

        Shops["Dark World Potion Shop"].ClearInventory()
            .AddInventory(0, World.Item(Id.RedPotion), 150)
            .AddInventory(1, World.Item(Id.BlueShield), 50)
            .AddInventory(2, World.Item(Id.TenBombs), 50);
        // (the fairy upgrades neither the sword nor the bow)
        Locations["Pyramid Fairy - Sword"].SetItem(World.Item(Id.L1Sword));
        Locations["Pyramid Fairy - Bow"].SetItem(World.Item(Id.Bow));

        PrizeLocation = Locations["Ganon"];
        PrizeLocation.SetItem(World.Item(Id.DefeatGanon));
    }

    public override void Initialize()
    {
        Shops["Dark World Potion Shop"].SetRequirements((locations, items) => (World.On("canBunnyRevive") && items.CanBunnyRevive(World))
                || ((items.Has(Id.MoonPearl) || (World.On("canOWYBA") && items.HasABottle()))
                    && (World.On("canOneFrameClipOW")
                        || (World.On("canBootsClip") && items.Has(Id.PegasusBoots))
                        || items.Has(Id.Hammer) || items.Has(Id.Flippers) || items.CanLiftRocks())));

        Shops["East Dark World Hint"].SetRequirements((locations, items) => items.Has(Id.MoonPearl)
                || (World.On("canOWYBA") && items.HasABottle())
                || (World.On("canBunnyRevive") && items.CanBunnyRevive(World)));

        Shops["Palace of Darkness Hint"].SetRequirements((locations, items) => items.Has(Id.MoonPearl)
                || (World.On("canOWYBA") && items.HasABottle())
                || (World.On("canBunnyRevive") && items.CanBunnyRevive(World)));

        Locations["Catfish"].SetRequirements((locations, items) => ((World.On("canBunnyRevive") && items.CanBunnyRevive(World))
                || items.Has(Id.MoonPearl) || (World.On("canOWYBA") && items.HasABottle()))
                && (World.On("canOneFrameClipOW")
                    || (World.On("canBootsClip") && items.Has(Id.PegasusBoots))
                    || items.CanLiftRocks()));

        Locations["Pyramid Fairy - Sword"].SetRequirements((locations, items) => items.HasSword()
                && ((items.Has(Id.Crystal5) && items.Has(Id.Crystal6)
                    && World.GetRegion("South Dark World").CanEnter(locations, items)
                    && ((items.Has(Id.MoonPearl) && items.Has(Id.Hammer))
                        || (World.On("canOWYBA") && items.HasABottle())
                        || (items.Has(Id.MagicMirror) && items.Has(Id.DefeatAgahnim))))
                    || (World.On("canMirrorClip") && items.Has(Id.MagicMirror)
                        && ((World.On("canSuperSpeed") && items.CanSpinSpeed())
                            || World.On("canOneFrameClipOW")
                            || (World.On("canBootsClip") && items.Has(Id.PegasusBoots))))));

        Locations["Pyramid Fairy - Bow"].SetRequirements((locations, items) => items.CanShootArrows(World)
                && ((items.Has(Id.Crystal5) && items.Has(Id.Crystal6)
                    && World.GetRegion("South Dark World").CanEnter(locations, items)
                    && ((items.Has(Id.MoonPearl) && items.Has(Id.Hammer))
                        || (World.On("canOWYBA") && items.HasABottle())
                        || (items.Has(Id.MagicMirror) && items.Has(Id.DefeatAgahnim))))
                    || (World.On("canMirrorClip") && items.Has(Id.MagicMirror)
                        && ((World.On("canSuperSpeed") && items.CanSpinSpeed())
                            || World.On("canOneFrameClipOW")
                            || (World.On("canBootsClip") && items.Has(Id.PegasusBoots))))));

        if (World.On("region.swordsInPool", true)) {
            Locations["Pyramid Fairy - Left"].SetRequirements((locations, items) => (items.Has(Id.Crystal5) && items.Has(Id.Crystal6)
                    && World.GetRegion("South Dark World").CanEnter(locations, items)
                    && ((items.Has(Id.MoonPearl) && items.Has(Id.Hammer))
                        || (World.On("canOWYBA") && items.HasABottle())
                        || (items.Has(Id.MagicMirror) && items.Has(Id.DefeatAgahnim))))
                    || (World.On("canMirrorClip") && items.Has(Id.MagicMirror)
                        && ((World.On("canSuperSpeed") && items.CanSpinSpeed())
                            || World.On("canOneFrameClipOW")
                            || (World.On("canBootsClip") && items.Has(Id.PegasusBoots)))));

            Locations["Pyramid Fairy - Right"].SetRequirements((locations, items) => (items.Has(Id.Crystal5) && items.Has(Id.Crystal6)
                    && World.GetRegion("South Dark World").CanEnter(locations, items)
                    && ((items.Has(Id.MoonPearl) && items.Has(Id.Hammer))
                        || (World.On("canOWYBA") && items.HasABottle())
                        || (items.Has(Id.MagicMirror) && items.Has(Id.DefeatAgahnim))))
                    || (World.On("canMirrorClip") && items.Has(Id.MagicMirror)
                        && ((World.On("canSuperSpeed") && items.CanSpinSpeed())
                            || World.On("canOneFrameClipOW")
                            || (World.On("canBootsClip") && items.Has(Id.PegasusBoots)))));
        }

        Entering = (locations, items) => items.Has(Id.RescueZelda)
                && ((World.On("canOWYBA") && items.HasABottle())
                    || World.On("canOneFrameClipOW")
                    || (items.Has(Id.MoonPearl) && (World.On("canBootsClip") && items.Has(Id.PegasusBoots)))
                    || (items.Has(Id.MagicMirror) && World.On("canMirrorClip")
                        && World.GetRegion("West Death Mountain").CanEnter(locations, items)
                        && ((World.On("canBootsClip") && items.Has(Id.PegasusBoots))
                            || (World.On("canBunnyRevive") && items.CanBunnyRevive(World))
                            || (World.On("canSuperSpeed") && items.CanSpinSpeed())
                            || (items.Has(Id.MoonPearl) && World.On("canFakeFlipper"))))
                    || items.Has(Id.DefeatAgahnim)
                    || (items.Has(Id.MagicMirror) && World.On("canMirrorWrap")
                        && World.On("canBunnyRevive") && items.CanBunnyRevive(World)
                        && ((World.On("canSuperSpeed") && items.CanSpinSpeed())
                            || (World.On("canBootsClip") && items.Has(Id.PegasusBoots))
                            || World.On("canMirrorClip"))
                        && World.GetRegion("West Death Mountain").CanEnter(locations, items))
                    || (items.Has(Id.Hammer) && items.CanLiftRocks() && items.Has(Id.MoonPearl))
                    || ((items.CanLiftDarkRocks() || (World.GetRegion("West Death Mountain").CanEnter(locations, items)
                        && (World.On("canSuperSpeed") && items.CanSpinSpeed()
                                || (items.Has(Id.MagicMirror) && World.On("canMirrorClip")))))
                        && items.Has(Id.MoonPearl)
                        && (items.Has(Id.Hammer) || items.Has(Id.Flippers)
                            || (items.Has(Id.MagicMirror) && World.On("canMirrorWrap") && items.CanLiftRocks())
                            || (World.On("canBunnyRevive") && items.CanBunnyRevive(World))
                            || (World.On("canWaterWalk") && items.Has(Id.PegasusBoots))
                            || (World.On("canFakeFlipper") && !World.On("region.cantTakeDamage")))));

        PrizeLocation.SetRequirements((locations, items) => {
            if (
                World.Text("goal") == "ganonhunt"
                && (!items.Has(Id.TriforcePiece, World.Number("item.Goal.Required")))
            ) {
                return false;
            }

            if (
                World.Text("goal") == "dungeons"
                && (!items.Has(Id.PendantOfCourage)
                    || !items.Has(Id.PendantOfWisdom)
                    || !items.Has(Id.PendantOfPower)
                    || !items.Has(Id.DefeatAgahnim)
                    || !items.Has(Id.Crystal1)
                    || !items.Has(Id.Crystal2)
                    || !items.Has(Id.Crystal3)
                    || !items.Has(Id.Crystal4)
                    || !items.Has(Id.Crystal5)
                    || !items.Has(Id.Crystal6)
                    || !items.Has(Id.Crystal7)
                    || !items.Has(Id.DefeatAgahnim2))
            ) {
                return false;
            }

            if (
                World.Text("goal") is "ganon" or "fast_ganon"
                && ((items.One(Id.Crystal1)
                    + items.One(Id.Crystal2)
                    + items.One(Id.Crystal3)
                    + items.One(Id.Crystal4)
                    + items.One(Id.Crystal5)
                    + items.One(Id.Crystal6)
                    + items.One(Id.Crystal7)) < World.Number("crystals.ganon", 7))
            ) {
                return false;
            }

            return (items.Has(Id.MoonPearl) || (World.On("canOWYBA") && items.HasABottle()))
                && (items.Has(Id.DefeatAgahnim2) || World.Text("goal") is "fast_ganon" or "ganonhunt")
                && (!World.On("region.requireBetterBow") || items.CanShootArrows(World, 2))
                && (
                    (World.Text("mode.weapons") == "swordless" && items.Has(Id.Hammer)
                        && (items.Has(Id.Lamp, World.Number("item.require.Lamp", 1)) || (
                            items.Has(Id.FireRod) && items.CanExtendMagic(World, 1))))
                    || (!World.On("region.requireBetterSword") && (items.HasSword(2) && (items.Has(Id.Lamp, World.Number("item.require.Lamp", 1)) || (items.Has(Id.FireRod) && items.CanExtendMagic(World, 3)))))
                    || (items.HasSword(3) && (items.Has(Id.Lamp, World.Number("item.require.Lamp", 1)) || (items.Has(Id.FireRod) && items.CanExtendMagic(World, 2)))));
        });
    }
}
