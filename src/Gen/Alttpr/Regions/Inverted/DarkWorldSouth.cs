// From the generator of alttpr.com (sporchia/alttp_vt_randomizer), MIT License, Copyright (c) 2016 sporchia.
namespace Randomizer.Alttpr.Inverted;

internal class DarkWorldSouth : Standard.DarkWorldSouth
{
    public DarkWorldSouth(World world) : base(world)
    {
        Shops["Dark World Lake Hylia Shop"].ClearInventory()
            .AddInventory(0, World.Item(Id.BluePotion), 160)
            .AddInventory(1, World.Item(Id.BlueShield), 50)
            .AddInventory(2, World.Item(Id.TenBombs), 50);

        Locations.AddItem(new Location(Spot.Chest, "Link's House", this, 0xE9BC));
    }

    public override void Initialize()
    {
        Shops["Bonk Fairy (Dark)"].SetRequirements((locations, items) => items.Has(Id.PegasusBoots));

        Shops["Dark Lake Hylia Ledge Fairy"].SetRequirements((locations, items) => items.CanBombThings()
                && (items.Has(Id.Flippers)
                    || items.CanFly(World)
                    || (World.On("canOWYBA")
                        && items.HasABottle()) || (
                        (World.On("canBootsClip")
                            || World.On("canWaterWalk"))
                        && items.Has(Id.PegasusBoots)) ||
                    World.On("canOneFrameClipOW")
                    || (World.On("canFakeFlipper")
                        && (
                            (World.GetRegion("North East Dark World").CanEnter(locations, items)
                                && (items.Has(Id.Hammer)
                                    || items.CanLiftRocks()))
                            || (World.On("canBunnyRevive")
                                && items.CanBunnyRevive(World)))
                        || (World.GetRegion("North West Dark World").CanEnter(locations, items)
                            && World.On("region.cantTakeDamage")))));

        Shops["Dark Lake Hylia Ledge Hint"].SetRequirements((locations, items) => items.CanLiftRocks()
                && (items.Has(Id.Flippers)
                    || items.CanFly(World)
                    || (World.On("canOWYBA")
                        && items.HasABottle()) || (
                        (World.On("canBootsClip")
                            || World.On("canWaterWalk"))
                        && items.Has(Id.PegasusBoots)) ||
                    World.On("canOneFrameClipOW")
                    || (World.On("canFakeFlipper")
                        && (
                            (World.GetRegion("North East Dark World").CanEnter(locations, items)
                                && (items.Has(Id.Hammer)
                                    || items.CanLiftRocks()))
                            || (World.On("canBunnyRevive")
                                && items.CanBunnyRevive(World)))
                        || (World.GetRegion("North West Dark World").CanEnter(locations, items)
                            && World.On("region.cantTakeDamage")))));

        Shops["Dark Lake Hylia Ledge Spike Cave"].SetRequirements((locations, items) => items.CanLiftRocks()
                && (items.Has(Id.Flippers)
                    || items.CanFly(World)
                    || (World.On("canOWYBA")
                        && items.HasABottle()) || (
                        (World.On("canBootsClip")
                            || World.On("canWaterWalk"))
                        && items.Has(Id.PegasusBoots)) ||
                    World.On("canOneFrameClipOW")
                    || (World.On("canFakeFlipper")
                        && (
                            (World.GetRegion("North East Dark World").CanEnter(locations, items)
                                && (items.Has(Id.Hammer)
                                    || items.CanLiftRocks())) || (World.On("canBunnyRevive")
                                && items.CanBunnyRevive(World)))
                        || (World.GetRegion("North West Dark World").CanEnter(locations, items)
                            && World.On("region.cantTakeDamage")))));

        Locations["Hype Cave - Top"].SetRequirements((locations, items) => items.CanBombThings());

        Locations["Hype Cave - Middle Right"].SetRequirements((locations, items) => items.CanBombThings());

        Locations["Hype Cave - Middle Left"].SetRequirements((locations, items) => items.CanBombThings());

        Locations["Hype Cave - Bottom"].SetRequirements((locations, items) => items.CanBombThings());

        Locations["Hype Cave - NPC"].SetRequirements((locations, items) => items.CanBombThings());
    }
}
