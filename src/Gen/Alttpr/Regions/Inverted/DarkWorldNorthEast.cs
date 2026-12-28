// From the generator of alttpr.com (sporchia/alttp_vt_randomizer), MIT License, Copyright (c) 2016 sporchia.
namespace Randomizer.Alttpr.Inverted;

internal class DarkWorldNorthEast : Standard.DarkWorldNorthEast
{
    public DarkWorldNorthEast(World world) : base(world)
    {
        Locations.RemoveItem("Ganon");
    }

    public override void Initialize()
    {
        Shops["Dark World Potion Shop"].SetRequirements((locations, items) => {
            return items.CanFly(World)
                || items.Has(Id.Hammer)
                || items.Has(Id.Flippers)
                || (items.Has(Id.MagicMirror)
                    && World.GetRegion("North East Light World").CanEnter(locations, items)
                    && items.Has(Id.MoonPearl)) || (World.On("canOWYBA")
                    && items.HasABottle()) || (World.On("canBootsClip")
                    && items.Has(Id.PegasusBoots)) || (World.On("canSuperSpeed")
                    && items.CanSpinSpeed()) || (World.On("canOneFrameClipOW")
                    || ( // (a jump into the water, for a little health)
                        !World.On("region.cantTakeDamage")
                        && World.On("canFakeFlipper")) || (World.On("canBunnyRevive")
                        && items.CanBunnyRevive(World))) || (World.On("canWaterWalk")
                    && items.Has(Id.PegasusBoots));
        });

        Locations["Catfish"].SetRequirements((locations, items) => items.CanLiftRocks()
                || (World.On("canBootsClip")
                    && items.Has(Id.PegasusBoots)) ||
                World.On("canOneFrameClipOW")
                || (items.Has(Id.MagicMirror) && World.GetRegion("South Light World").CanEnter(locations, items)
                    && (items.Has(Id.MoonPearl) ||
                        (World.On("canOWYBA") && items.HasABottle()))
                    && (items.Has(Id.Flippers) || World.On("canFakeFlipper")
                        || (World.On("canWaterWalk") && items.Has(Id.PegasusBoots)))));

        Locations["Pyramid Fairy - Sword"].SetRequirements((locations, items) => items.HasSword()
                && items.Has(Id.BigRedBomb)
                && items.Has(Id.MagicMirror));

        Locations["Pyramid Fairy - Bow"].SetRequirements((locations, items) => items.CanShootArrows(World)
                && items.Has(Id.BigRedBomb)
                && items.Has(Id.MagicMirror));

        if (World.On("region.swordsInPool", true)) {
            Locations["Pyramid Fairy - Left"].SetRequirements((locations, items) => items.Has(Id.BigRedBomb)
                    && items.Has(Id.MagicMirror));

            Locations["Pyramid Fairy - Right"].SetRequirements((locations, items) => items.Has(Id.BigRedBomb)
                    && items.Has(Id.MagicMirror));
        }

        Entering = (locations, items) => items.CanFly(World)
                || items.Has(Id.Hammer)
                || items.Has(Id.Flippers)
                || (items.Has(Id.MagicMirror)
                    && World.GetRegion("North East Light World").CanEnter(locations, items)) || (World.On("canOWYBA")
                    && items.HasABottle()) || (World.On("canBootsClip")
                    && items.Has(Id.PegasusBoots)) || (World.On("canWaterWalk")
                    && items.Has(Id.PegasusBoots)) || (World.On("canSuperSpeed")
                    && items.CanSpinSpeed()) || (!World.On("region.cantTakeDamage")
                    && World.On("canFakeFlipper")) || (World.On("canBunnyRevive")
                    && items.CanBunnyRevive(World)) ||
                World.On("canOneFrameClipOW");
    }
}
