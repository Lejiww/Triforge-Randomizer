// From the generator of alttpr.com (sporchia/alttp_vt_randomizer), MIT License, Copyright (c) 2016 sporchia.
namespace Randomizer.Alttpr.Inverted;

internal class IcePalace : Standard.IcePalace
{
    public IcePalace(World world) : base(world) { }

    public override void Initialize()
    {
        base.Initialize();

        Entering = (locations, items) => (World.Text("itemPlacement") != "basic"
                || (
                    (World.Text("mode.weapons") == "swordless"
                        || items.HasSword(2))
                    && items.HasHealth(12)
                    && (items.HasBottle(2)
                        || items.HasArmor()))) && (items.CanMeltThings(World)
                || World.On("canOneFrameClipUW")) && ((items.Has(Id.Flippers)
                || (World.On("canFakeFlipper")
                    && (World.On("canBunnyRevive")
                    || (!World.On("region.cantTakeDamage")
                        && World.GetRegion("North West Dark World").CanEnter(locations, items)) ||
                    items.CanFly(World)
                    || (World.GetRegion("North West Dark World").CanEnter(locations, items)
                        && (items.Has(Id.Hammer)
                            || items.CanLiftRocks()))))) || (World.On("canBootsClip")
                && items.Has(Id.PegasusBoots))
                ||
                World.On("canOneFrameClipOW")
                || (World.On("canSuperSpeed")
                    && items.CanSpinSpeed()));
    }
}
