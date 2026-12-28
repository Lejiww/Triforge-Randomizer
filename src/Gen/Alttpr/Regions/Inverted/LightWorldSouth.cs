// From the generator of alttpr.com (sporchia/alttp_vt_randomizer), MIT License, Copyright (c) 2016 sporchia.
namespace Randomizer.Alttpr.Inverted;

internal class LightWorldSouth : Standard.LightWorldSouth
{
    public LightWorldSouth(World world) : base(world)
    {
        Locations.RemoveItem("Link's House");
        Locations.AddItem(new Location(Spot.PrizeEvent, "Bomb Merchant", this));

        Locations["Bomb Merchant"].SetItem(World.Item(Id.BigRedBomb));
    }

    public override void Initialize()
    {
        Shops["20 Rupee Cave"].SetRequirements((locations, items) => (items.Has(Id.MoonPearl)
                || (World.On("canBunnyRevive")
                    && items.CanBunnyRevive(World)) || (World.On("canOWYBA")
                    && items.HasABottle())) &&
                items.CanLiftRocks());

        Shops["50 Rupee Cave"].SetRequirements((locations, items) => (items.Has(Id.MoonPearl)
                || (World.On("canBunnyRevive")
                    && items.CanBunnyRevive(World)) || (World.On("canOWYBA")
                    && items.HasABottle())) &&
                items.CanLiftRocks());

        Shops["Bonk Fairy (Light)"].SetRequirements((locations, items) => (items.Has(Id.MoonPearl)
                || (World.On("canBunnyRevive")
                    && items.CanBunnyRevive(World)) || (World.On("canOWYBA")
                    && items.HasABottle())) &&
                items.Has(Id.PegasusBoots));

        Shops["Light Hype Fairy"].SetRequirements((locations, items) => (items.Has(Id.MoonPearl)
                || (World.On("canBunnyRevive")
                    && items.CanBunnyRevive(World)) || (World.On("canOWYBA")
                    && items.HasABottle())) &&
                items.CanBombThings());

        Shops["Capacity Upgrade"].SetRequirements((locations, items) => (items.Has(Id.MoonPearl)
                || (World.On("canOWYBA")
                    && items.HasABottle())) && (
                (World.On("canFakeFlipper")
                    || items.Has(Id.Flippers)) || (World.On("canWaterWalk")
                    && items.Has(Id.PegasusBoots))) || (World.On("canBunnyRevive")
                && items.CanBunnyRevive(World)));

        Locations["Floodgate Chest"].SetRequirements((locations, items) => (items.Has(Id.MoonPearl)
                || (World.On("canSuperBunny")
                    && items.Has(Id.MagicMirror)) || (World.On("canBunnyRevive")
                    && items.CanBunnyRevive(World)) || (World.On("canOWYBA")
                    && items.HasABottle())));

        Locations["Bomb Merchant"].SetRequirements((locations, items) => (items.Has(Id.MoonPearl)
                || World.On("canSuperBunny")) &&
                items.Has(Id.Crystal5) && items.Has(Id.Crystal6));

        Locations["Aginah's Cave"].SetRequirements((locations, items) => (items.Has(Id.MoonPearl)
                || (World.On("canOWYBA")
                    && items.HasABottle()) || (World.On("canBunnyRevive")
                    && items.CanBunnyRevive(World))) &&
                items.CanBombThings());

        Locations["Mini Moldorm Cave - Far Left"].SetRequirements((locations, items) => (items.Has(Id.MoonPearl)
                || (World.On("canBunnyRevive")
                    && items.CanBunnyRevive(World)) || (World.On("canOWYBA")
                    && items.HasABottle())) &&
                items.CanBombThings() && items.CanKillMostThings(World));

        Locations["Mini Moldorm Cave - Left"].SetRequirements((locations, items) => (items.Has(Id.MoonPearl)
                || (World.On("canBunnyRevive")
                    && items.CanBunnyRevive(World)) || (World.On("canOWYBA")
                    && items.HasABottle())) &&
                items.CanBombThings() && items.CanKillMostThings(World));

        Locations["Mini Moldorm Cave - Right"].SetRequirements((locations, items) => (items.Has(Id.MoonPearl)
                || (World.On("canBunnyRevive")
                    && items.CanBunnyRevive(World)) || (World.On("canOWYBA")
                    && items.HasABottle())) &&
                items.CanBombThings() && items.CanKillMostThings(World));

        Locations["Mini Moldorm Cave - Far Right"].SetRequirements((locations, items) => (items.Has(Id.MoonPearl)
                || (World.On("canBunnyRevive")
                    && items.CanBunnyRevive(World)) || (World.On("canOWYBA")
                    && items.HasABottle())) &&
                items.CanBombThings() && items.CanKillMostThings(World));

        Locations["Ice Rod Cave"].SetRequirements((locations, items) => ((items.Has(Id.MoonPearl)
                || (World.On("canBunnyRevive")
                    && items.CanBunnyRevive(World)) || (World.On("canOWYBA")
                    && items.HasABottle())) &&
                items.CanBombThings()) || (items.Has(Id.BigRedBomb)
                && World.On("canSuperBunny")
                && items.Has(Id.MagicMirror)));

        Locations["Hobo"].SetRequirements((locations, items) => (items.Has(Id.MoonPearl)
                || (World.On("canBunnyRevive")
                    && items.CanBunnyRevive(World)) || (World.On("canOWYBA")
                    && items.HasABottle())) && (
                (World.On("canFakeFlipper")
                    || items.Has(Id.Flippers)) || (World.On("canWaterWalk")
                    && items.Has(Id.PegasusBoots))));

        Locations["Bombos Tablet"].SetRequirements((locations, items) => items.Has(Id.BookOfMudora)
                && (items.HasSword(2)
                    || (World.Text("mode.weapons") == "swordless"
                        && items.Has(Id.Hammer))));

        Locations["Cave 45"].SetRequirements((locations, items) => items.Has(Id.MoonPearl)
                || (World.On("canSuperBunny")
                    && items.Has(Id.MagicMirror)) || (World.On("canOWYBA")
                    && items.HasABottle()) || (World.On("canBunnyRevive")
                    && items.CanBunnyRevive(World)));

        Locations["Checkerboard Cave"].SetRequirements((locations, items) => (items.Has(Id.MoonPearl)
                || (World.On("canBunnyRevive")
                    && items.CanBunnyRevive(World)) || (World.On("canOWYBA")
                    && items.HasABottle()))
                && items.CanLiftRocks());

        Locations["Mini Moldorm Cave - NPC"].SetRequirements((locations, items) => (items.Has(Id.MoonPearl)
                || (World.On("canBunnyRevive")
                    && items.CanBunnyRevive(World)) || (World.On("canOWYBA")
                    && items.HasABottle())) &&
                items.CanBombThings() && items.CanKillMostThings(World));

        Locations["Library"].SetRequirements((locations, items) => (items.Has(Id.MoonPearl)
                || (World.On("canBunnyRevive")
                    && items.CanBunnyRevive(World)) || (World.On("canOWYBA")
                    && items.HasABottle()) || (World.On("canSuperBunny")
                    && items.Has(Id.MagicMirror)))
                && items.Has(Id.PegasusBoots));

        Locations["Maze Race"].SetRequirements((locations, items) => (items.Has(Id.MoonPearl)
                && (items.Has(Id.PegasusBoots)
                    || items.CanBombThings())) ||
                World.On("canOneFrameClipOW"));

        Locations["Desert Ledge"].SetRequirements((locations, items) => ((items.Has(Id.MoonPearl)
                || World.On("canDungeonRevive") || (World.On("canSuperBunny")
                    && items.Has(Id.MagicMirror)) || (World.On("canOWYBA")
                    && items.HasABottle())) && World.GetRegion("Desert Palace").CanEnter(locations, items))
                ||
                World.On("canOneFrameClipOW")
                || (World.On("canBootsClip")
                    && items.Has(Id.PegasusBoots)));

        Locations["Lake Hylia Island"].SetRequirements((locations, items) => ((items.Has(Id.MoonPearl)
                || (World.On("canBunnyRevive")
                    && items.CanBunnyRevive(World)) || (World.On("canOWYBA")
                    && items.HasABottle())) && (items.Has(Id.Flippers)
                    || (World.On("canBootsClip")
                        && items.Has(Id.PegasusBoots)) || (World.On("canSuperSpeed")
                        && items.CanSpinSpeed())))
                || World.On("canOneFrameClipOW"));

        Locations["Sunken Treasure"].SetRequirements((locations, items) => items.Has(Id.MoonPearl)
                || (World.On("canSuperBunny")
                    && items.Has(Id.MagicMirror)) || (World.On("canBunnyRevive")
                    && items.CanBunnyRevive(World)) || (World.On("canOWYBA")
                    && items.HasABottle()));

        Locations["Flute Spot"].SetRequirements((locations, items) => (items.Has(Id.MoonPearl)
                || (World.On("canOWYBA")
                    && items.HasABottle()) || (World.On("canBunnyRevive")
                    && items.CanBunnyRevive(World))) && items.Has(Id.Shovel));

        Entering = (locations, items) => World.GetRegion("North East Light World").CanEnter(locations, items);
    }
}
