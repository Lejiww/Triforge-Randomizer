using Triforge.Api;

namespace Randomizer;

/// <summary>
/// The pictures of the 32 items of the seed codes (<see cref="Gen.SeedCode.Items"/>, in their order): the item menu's
/// own, drawn from the game's data (they show on any screen, the file select included).
/// </summary>
internal static class CodeIcons
{
    private static ModImage[] s_icons;

    public static ModImage Of(int value)
    {
        s_icons ??= Make();
        return s_icons[Math.Clamp(value, 0, 31)];
    }

    private static ModImage[] s_rom;

    /// <summary>The 32 items of the ROMs' codes (their hash alphabet, in its order).</summary>
    public static ModImage OfRom(int value)
    {
        s_rom ??= MakeRom();
        return s_rom[Math.Clamp(value, 0, 31)];
    }

    private static ModImage[] MakeRom()
    {
        ModImage Y(ItemId item, int level = 1) => Game.Items[item].IconAt(level, fromGameData: true);
        ModImage E(Equipment e, int level = 1) => Game.Items[e].IconAt(level, fromGameData: true);
        ModImage M(MenuPicture picture) => Game.Items.MenuIcon(picture);
        return new[]
        {
            Y(ItemId.Bow, 2), Y(ItemId.Boomerang), Y(ItemId.Hookshot), Y(ItemId.Bombs), Y(ItemId.Mushroom), Y(ItemId.Mushroom, 2), Y(ItemId.IceRod), M(MenuPicture.GreenPendant),
            Y(ItemId.Bombos), Y(ItemId.Ether), Y(ItemId.Quake), Y(ItemId.Lamp), Y(ItemId.Hammer), Y(ItemId.Flute), Y(ItemId.Flute, 2), Y(ItemId.BugNet),
            Y(ItemId.Book), Y(ItemId.Bottle, 2), Y(ItemId.Bottle, 4), Y(ItemId.CaneOfSomaria), Y(ItemId.Cape), Y(ItemId.Mirror, 2), E(Equipment.Boots), E(Equipment.Gloves),
            E(Equipment.Flippers), E(Equipment.MoonPearl), E(Equipment.Shield, 3), E(Equipment.Armor, 0), M(MenuPicture.Heart), M(MenuPicture.Map), M(MenuPicture.Compass), M(MenuPicture.BigKey),
        };
    }

    private static ModImage[] Make()
    {
        ModImage Y(ItemId item, int level) => Game.Items[item].IconAt(level, fromGameData: true);
        ModImage E(Equipment e, int level) => Game.Items[e].IconAt(level, fromGameData: true);
        // the sword's picture without the level digit of the equipment box (its bottom right corner)
        var sword = E(Equipment.Sword, 2);
        var bareSword = ModImage.Compose(16, 16, (sword, 0, 0, 16, 8, 0, 0, false, false), (sword, 0, 8, 8, 8, 0, 8, false, false));
        return new[]
        {
            Y(ItemId.Bow, 2), Y(ItemId.Boomerang, 1), Y(ItemId.Hookshot, 1), Y(ItemId.Bombs, 1),
            Y(ItemId.Mushroom, 1), Y(ItemId.Mushroom, 2), Y(ItemId.FireRod, 1), Y(ItemId.IceRod, 1),
            Y(ItemId.Bombos, 1), Y(ItemId.Ether, 1), Y(ItemId.Quake, 1), Y(ItemId.Lamp, 1),
            Y(ItemId.Hammer, 1), Y(ItemId.Flute, 1), Y(ItemId.Flute, 2), Y(ItemId.BugNet, 1),
            Y(ItemId.Book, 1), Y(ItemId.Bottle, 2), Y(ItemId.Bottle, 3), Y(ItemId.Bottle, 6),
            Y(ItemId.Bottle, 7), Y(ItemId.CaneOfSomaria, 1), Y(ItemId.Cape, 1), Y(ItemId.Mirror, 2),
            E(Equipment.Gloves, 1), E(Equipment.Boots, 1), E(Equipment.Flippers, 1), Y(ItemId.CaneOfByrna, 1),
            bareSword, E(Equipment.Shield, 1), E(Equipment.Shield, 3), E(Equipment.Armor, 0),
        };
    }
}
