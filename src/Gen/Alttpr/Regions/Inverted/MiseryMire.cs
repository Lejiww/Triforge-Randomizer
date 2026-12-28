// From the generator of alttpr.com (sporchia/alttp_vt_randomizer), MIT License, Copyright (c) 2016 sporchia.
namespace Randomizer.Alttpr.Inverted;

internal class MiseryMire : Standard.MiseryMire
{
    public MiseryMire(World world) : base(world) { }

    public override void Initialize()
    {
        base.Initialize();

        Entering = (locations, items) => (World.Text("itemPlacement") != "basic"
                || (
                    (World.Text("mode.weapons") == "swordless"
                        || items.HasSword(2))
                    && items.HasHealth(12)
                    && (items.HasBottle(2)
                        || items.HasArmor()))) && (
                (locations["Misery Mire Medallion"].HasItem(World.Item(Id.Bombos))
                    && items.Has(Id.Bombos)) || (locations["Misery Mire Medallion"].HasItem(World.Item(Id.Ether))
                    && items.Has(Id.Ether)) || (locations["Misery Mire Medallion"].HasItem(World.Item(Id.Quake))
                    && items.Has(Id.Quake))) && (World.Text("mode.weapons") == "swordless"
                || items.HasSword()) && (items.Has(Id.PegasusBoots)
                || items.Has(Id.Hookshot))
                && items.CanKillMostThings(World, 8)
                && World.GetRegion("Mire").CanEnter(locations, items);
    }
}
