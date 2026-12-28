// Ported from the generator of alttpr.com (sporchia/alttp_vt_randomizer), MIT License, Copyright (c) 2016 sporchia.
namespace Randomizer.Alttpr;

/// <summary>A boss and what beats it.</summary>
internal sealed class Boss(string name, string enemizerName, Need beaten)
{
    public string Name { get; } = name;

    /// <summary>Its name for the program that shuffles the enemies.</summary>
    public string EnemizerName { get; } = enemizerName;

    public bool CanBeat(Items items, Places locations = null) => beaten(locations, items);

    /// <summary>The twelve, in the order the site draws from.</summary>
    public static Dictionary<string, Boss> All(World world)
    {
        var bosses = new Boss[]
        {
            new("Armos Knights", "Armos", (_, items) => items.HasSword() || items.Has(Id.Hammer) || items.CanShootArrows(world)
                || items.Has(Id.Boomerang) || items.Has(Id.RedBoomerang)
                || (items.CanExtendMagic(world, 4) && (items.Has(Id.FireRod) || items.Has(Id.IceRod)))
                || (items.CanExtendMagic(world, 2) && (items.Has(Id.CaneOfByrna) || items.Has(Id.CaneOfSomaria)))),
            new("Lanmolas", "Lanmola", (_, items) => items.HasSword() || items.Has(Id.Hammer)
                || items.CanShootArrows(world) || items.Has(Id.FireRod) || items.Has(Id.IceRod)
                || items.Has(Id.CaneOfByrna) || items.Has(Id.CaneOfSomaria)),
            new("Moldorm", "Moldorm", (_, items) => items.HasSword() || items.Has(Id.Hammer)),
            new("Agahnim", "Agahnim", (_, items) => items.HasSword() || items.Has(Id.Hammer) || items.Has(Id.BugCatchingNet)),
            new("Helmasaur King", "Helmasaur", (_, items) => (items.CanBombThings() || items.Has(Id.Hammer))
                && (items.HasSword(2) || items.CanShootArrows(world)
                    || (world.Text("itemPlacement") != "basic" && items.HasSword()))),
            new("Arrghus", "Arrghus", (_, items) => (world.Text("itemPlacement") != "basic" || world.Text("mode.weapons") == "swordless" || items.HasSword(2))
                && items.Has(Id.Hookshot) && (items.Has(Id.Hammer) || items.HasSword()
                    || ((items.CanExtendMagic(world, 2) || items.CanShootArrows(world)) && (items.Has(Id.FireRod) || items.Has(Id.IceRod))))),
            new("Mothula", "Mothula", (_, items) =>
                (world.Text("itemPlacement") != "basic" || items.HasSword(2) || (items.CanExtendMagic(world, 2) && items.Has(Id.FireRod)))
                && (items.HasSword() || items.Has(Id.Hammer)
                    || (items.CanExtendMagic(world, 2) && (items.Has(Id.FireRod) || items.Has(Id.CaneOfSomaria) || items.Has(Id.CaneOfByrna)))
                    || items.CanGetGoodBee())),
            new("Blind", "Blind", (_, items) => (world.Text("itemPlacement") != "basic" || world.Text("mode.weapons") == "swordless"
                    || (items.HasSword() && (items.Has(Id.Cape) || items.Has(Id.CaneOfByrna))))
                && (items.HasSword() || items.Has(Id.Hammer) || items.Has(Id.CaneOfSomaria) || items.Has(Id.CaneOfByrna))),
            new("Kholdstare", "Kholdstare", (_, items) =>
                (world.Text("itemPlacement") != "basic" || items.HasSword(2) || (items.CanExtendMagic(world, 3) && items.Has(Id.FireRod))
                    || (items.Has(Id.Bombos) && (world.Text("mode.weapons") == "swordless" || items.HasSword())
                        && items.CanExtendMagic(world, 2) && items.Has(Id.FireRod)))
                && items.CanMeltThings(world) && (items.Has(Id.Hammer) || items.HasSword()
                    || (items.CanExtendMagic(world, 3) && items.Has(Id.FireRod))
                    || (items.CanExtendMagic(world, 2) && items.Has(Id.FireRod) && items.Has(Id.Bombos) && world.Text("mode.weapons") == "swordless"))),
            new("Vitreous", "Vitreous", (_, items) => (world.Text("itemPlacement") != "basic" || items.HasSword(2) || items.CanShootArrows(world))
                && (items.Has(Id.Hammer) || items.HasSword() || items.CanShootArrows(world))),
            new("Trinexx", "Trinexx", (_, items) => items.Has(Id.FireRod) && items.Has(Id.IceRod)
                && (world.Text("itemPlacement") != "basic" || world.Text("mode.weapons") == "swordless" || items.HasSword(3)
                    || (items.CanExtendMagic(world, 2) && items.HasSword(2)))
                && (items.HasSword(3) || items.Has(Id.Hammer)
                    || (items.CanExtendMagic(world, 2) && items.HasSword(2))
                    || (items.CanExtendMagic(world, 4) && items.HasSword()))),
            new("Agahnim2", "Agahnim2", (_, items) => items.HasSword() || items.Has(Id.Hammer) || items.Has(Id.BugCatchingNet)),
        };
        return bosses.ToDictionary(b => b.Name);
    }
}
