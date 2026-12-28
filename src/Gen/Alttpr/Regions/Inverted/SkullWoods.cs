// From the generator of alttpr.com (sporchia/alttp_vt_randomizer), MIT License, Copyright (c) 2016 sporchia.
namespace Randomizer.Alttpr.Inverted;

internal class SkullWoods : Standard.SkullWoods
{
    public SkullWoods(World world) : base(world) { }

    public override void Initialize()
    {
        base.Initialize();

        // (no Moon Pearl asked, unlike the standard world)
        Locations["Skull Woods - Bridge Room"].SetRequirements((locations, items) => items.Has(Id.FireRod));

        Locations["Skull Woods - Boss"].SetRequirements((locations, items) => CanEnter(locations, items)
                && items.Has(Id.FireRod)
                && (World.Text("mode.weapons") == "swordless"
                    || items.HasSword())
                && items.Has(Id.KeyD3, 3)
                && Boss.CanBeat(items, locations)
                && (!World.On("region.wildCompasses")
                    || items.Has(Id.CompassD3)
                    || Locations["Skull Woods - Boss"].HasItem(World.Item(Id.CompassD3))) && (!World.On("region.wildMaps")
                    || items.Has(Id.MapD3)
                    || Locations["Skull Woods - Boss"].HasItem(World.Item(Id.MapD3))));

        Entering = (locations, items) => (World.Text("itemPlacement") != "basic"
                || (
                    (World.Text("mode.weapons") == "swordless"
                        || items.HasSword())
                    && items.HasHealth(7)
                    && items.HasABottle()))
                && World.GetRegion("North West Dark World").CanEnter(locations, items);
    }
}
