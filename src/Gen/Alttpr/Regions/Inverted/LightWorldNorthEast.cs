// From the generator of alttpr.com (sporchia/alttp_vt_randomizer), MIT License, Copyright (c) 2016 sporchia.
namespace Randomizer.Alttpr.Inverted;

internal class LightWorldNorthEast : Standard.LightWorldNorthEast
{
    public LightWorldNorthEast(World world) : base(world)
    {
        Locations.AddItem(new Location(Spot.PrizeEvent, "Ganon", this));

        PrizeLocation = Locations["Ganon"];
        PrizeLocation.SetItem(World.Item(Id.DefeatGanon));
    }

    public override void Initialize()
    {
        Locations["Sahasrahla's Hut - Left"].SetRequirements((locations, items) => ((items.Has(Id.MoonPearl)
                || (World.On("canOWYBA")
                    && items.HasABottle()))
                && items.CanBombThings())
                || (World.On("canSuperBunny")
                    && items.Has(Id.PegasusBoots)
                    && (items.Has(Id.MagicMirror)
                        || !World.On("region.cantTakeDamage"))));

        Locations["Sahasrahla's Hut - Middle"].SetRequirements((locations, items) => ((items.Has(Id.MoonPearl)
                || (World.On("canOWYBA")
                    && items.HasABottle()))
                && items.CanBombThings())
                || (World.On("canSuperBunny")
                    && items.Has(Id.PegasusBoots)
                    && (items.Has(Id.MagicMirror)
                        || !World.On("region.cantTakeDamage"))));

        Locations["Sahasrahla's Hut - Right"].SetRequirements((locations, items) => ((items.Has(Id.MoonPearl)
                || (World.On("canOWYBA")
                    && items.HasABottle()))
                && items.CanBombThings())
                || (World.On("canSuperBunny")
                    && items.Has(Id.PegasusBoots)
                    && (items.Has(Id.MagicMirror)
                        || !World.On("region.cantTakeDamage"))));

        Locations["Sahasrahla"].SetRequirements((locations, items) => items.Has(Id.PendantOfCourage));

        Locations["King Zora"].SetRequirements((locations, items) => (items.Has(Id.MoonPearl)
                || (World.On("canOWYBA")
                    && items.HasABottle())) && (items.CanLiftRocks()
                || (World.On("canFakeFlipper")
                    || items.Has(Id.Flippers)) || (
                    (World.On("canBootsClip")
                        || World.On("canWaterWalk")) &&
                    items.Has(Id.PegasusBoots)) || (World.On("canSuperSpeed")
                    && items.CanSpinSpeed()
                    && World.GetRegion("East Death Mountain").CanEnter(locations, items))) ||
                World.On("canOneFrameClipOW"));

        Locations["Potion Shop"].SetRequirements((locations, items) => (items.Has(Id.MoonPearl)
                || (World.On("canOWYBA")
                    && items.HasABottle())
                || (World.On("canBunnyRevive")
                    && items.CanBunnyRevive(World))
                || World.On("canOneFrameClipOW")) &&
                items.Has(Id.Mushroom));

        Locations["Zora's Ledge"].SetRequirements((locations, items) => (items.Has(Id.MoonPearl)
                || (World.On("canBunnyRevive")
                    && items.CanBunnyRevive(World)) || (World.On("canOWYBA")
                    && items.HasABottle())) && (items.Has(Id.Flippers)
                    || (World.On("canWaterWalk")
                        && ((World.On("canFakeFlipper")
                            && World.On("canWaterWalk")
                            && items.Has(Id.MoonPearl)
                            && World.On("canOneFrameClipOW"))
                        || ((World.On("canBootsClip")
                            || World.On("canOneFrameClipOW")
                            || (World.On("canSuperSpeed")
                                && items.CanSpinSpeed()))
                                && items.Has(Id.PegasusBoots))))));

        Locations["Waterfall Fairy - Left"].SetRequirements((locations, items) => (items.Has(Id.MoonPearl)
                || (World.On("canBunnyRevive")
                    && items.CanBunnyRevive(World)) || (World.On("canOWYBA")
                    && items.HasABottle())) && (World.On("canFakeFlipper")
                || (World.On("canWaterWalk")
                    && (items.Has(Id.PegasusBoots)
                        || items.Has(Id.MoonPearl))) ||
                items.Has(Id.Flippers)
                || (World.GetRegion("East Death Mountain").CanEnter(locations, items)
                    && (
                        (World.On("canBootsClip")
                            && items.Has(Id.PegasusBoots)) || (World.On("canSuperSpeed")
                            && items.CanSpinSpeed()) ||
                        World.On("canOneFrameClipOW")))));

        Locations["Waterfall Fairy - Right"].SetRequirements((locations, items) => (items.Has(Id.MoonPearl)
                || (World.On("canBunnyRevive")
                    && items.CanBunnyRevive(World)) || (World.On("canOWYBA")
                    && items.HasABottle())) && (World.On("canFakeFlipper")
                || (World.On("canWaterWalk")
                    && (items.Has(Id.PegasusBoots)
                        || items.Has(Id.MoonPearl))) ||
                items.Has(Id.Flippers)
                || (World.GetRegion("East Death Mountain").CanEnter(locations, items)
                    && (
                        (World.On("canBootsClip")
                            && items.Has(Id.PegasusBoots)) || (World.On("canSuperSpeed")
                            && items.CanSpinSpeed()) ||
                        World.On("canOneFrameClipOW")))));

        PrizeLocation.SetRequirements((locations, items) => {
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

            return (items.Has(Id.MoonPearl)
                || (World.On("canBunnyRevive")
                    && items.CanBunnyRevive(World)) || (World.On("canOWYBA")
                    && items.HasABottle()) || (     // (or invisible, by the bunny beam kept from Ganon's Tower: a glitch)
                    World.On("canSuperBunny")
                    && World.On("canDungeonRevive")
                    && World.GetRegion("Ganons Tower").CanEnter(locations, items) // (the beam is taken there)
                    && items.Has(Id.CaneOfSomaria)
                    && items.Has(Id.MagicMirror)
                    && items.HasABottle() // (a bottle for the magic: Link cannot be seen, and it is easy to miss)
                )) && (items.Has(Id.DefeatAgahnim2)
                || World.Text("goal") == "fast_ganon")
                && (!World.On("region.requireBetterBow")
                    || items.CanShootArrows(World, 2)) && (
                    (World.Text("mode.weapons") == "swordless"
                        && items.Has(Id.Hammer) && (items.Has(Id.Lamp, World.Number("item.require.Lamp", 1))
                            || (items.Has(Id.FireRod) && ((items.CanExtendMagic(World, 2)
                                && items.Has(Id.MoonPearl)) || items.CanExtendMagic(World, 3)))))
                    || (!World.On("region.requireBetterSword")
                        && items.HasSword(2)
                            && (items.Has(Id.Lamp, World.Number("item.require.Lamp", 1))
                                || (items.Has(Id.FireRod)
                                    && ((items.CanExtendMagic(World, 3)
                                        && items.Has(Id.MoonPearl)) ||
                                    items.CanExtendMagic(World, 4))))) || (items.HasSword(3)
                        && (items.Has(Id.Lamp, World.Number("item.require.Lamp", 1))
                            || (items.Has(Id.FireRod)
                                && ((items.CanExtendMagic(World, 2)
                                    && items.Has(Id.MoonPearl)) ||
                                items.CanExtendMagic(World, 3))))));
        });

        Entering = (locations, items) => {
            return
                items.Has(Id.DefeatAgahnim)
                || (items.Has(Id.MoonPearl)
                    && ((items.Has(Id.Hammer)
                            && items.CanLiftRocks()) ||
                            items.CanLiftDarkRocks()))
                || (items.CanFly(World) && items.CanLiftDarkRocks())
                    // (from Death Mountain, by glitches)
                || (World.On("canOWYBA")
                    && items.HasABottle())
                || (World.GetRegion("West Death Mountain").CanEnter(locations, items)
                    && (items.Has(Id.MoonPearl) || items.Has(Id.MagicMirror))
                    && (
                        (World.On("canSuperSpeed")
                            && items.CanSpinSpeed()) || (World.On("canBootsClip")
                            && items.Has(Id.PegasusBoots))))
                || World.On("canOneFrameClipOW");
        };
    }
}
