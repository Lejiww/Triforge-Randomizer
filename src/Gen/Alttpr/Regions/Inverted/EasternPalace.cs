// From the generator of alttpr.com (sporchia/alttp_vt_randomizer), MIT License, Copyright (c) 2016 sporchia.
namespace Randomizer.Alttpr.Inverted;

internal class EasternPalace : Standard.EasternPalace
{
    public EasternPalace(World world) : base(world) { }

    public override void Initialize()
    {
        base.Initialize();

        Locations["Eastern Palace - Compass Chest"].SetRequirements((locations, items) => items.HasSword()
                || World.On("canDungeonRevive")
                || (World.On("canBunnyRevive")
                    && items.CanBunnyRevive(World)) || (World.On("canOWYBA")
                    && items.HasABottle()) ||
                items.Has(Id.MoonPearl));

        Locations["Eastern Palace - Big Chest"].SetRequirements((locations, items) => (items.HasSword()
                || World.On("canDungeonRevive")
                || (World.On("canBunnyRevive")
                    && items.CanBunnyRevive(World)) || (World.On("canOWYBA")
                    && items.HasABottle()) ||
                items.Has(Id.MoonPearl)) &&
                items.Has(Id.BigKeyP1));

        Locations["Eastern Palace - Big Key Chest"].SetRequirements((locations, items) => (items.HasSword()
                ||
                World.On("canDungeonRevive")
                || (World.On("canBunnyRevive")
                    && items.CanBunnyRevive(World)) || (World.On("canOWYBA")
                    && items.HasABottle()) ||
                items.Has(Id.MoonPearl)) && items.Has(Id.Lamp, World.Number("item.require.Lamp", 1)));

        Locations["Eastern Palace - Boss"].SetRequirements((locations, items) => items.CanShootArrows(World)
                && (World.On("canDungeonRevive")
                    || (World.On("canBunnyRevive")
                        && items.CanBunnyRevive(World)) || (World.On("canOWYBA")
                        && items.HasABottle()) ||
                    items.Has(Id.MoonPearl)) && (items.Has(Id.Lamp, World.Number("item.require.Lamp", 1))
                    || (World.Text("itemPlacement") == "advanced"
                        && items.Has(Id.FireRod))) && items.Has(Id.BigKeyP1)
                && Boss.CanBeat(items, locations)
                && (!World.On("region.wildCompasses")
                    || items.Has(Id.CompassP1)
                    || Locations["Eastern Palace - Boss"].HasItem(World.Item(Id.CompassP1))) && (!World.On("region.wildMaps")
                    || items.Has(Id.MapP1)
                    || Locations["Eastern Palace - Boss"].HasItem(World.Item(Id.MapP1))));

        Entering = (locations, items) => (World.On("canDungeonRevive")
                || (World.On("canSuperBunny")
                    && items.Has(Id.MagicMirror)) || (World.On("canBunnyRevive")
                    && items.CanBunnyRevive(World)) || (World.On("canOWYBA")
                    && items.HasABottle()) ||
                items.Has(Id.MoonPearl)) &&
                World.GetRegion("North East Light World").CanEnter(locations, items);
    }
}
