// From the generator of alttpr.com (sporchia/alttp_vt_randomizer), MIT License, Copyright (c) 2016 sporchia.
namespace Randomizer.Alttpr;

internal sealed partial class RomWriter
{
    // What the Inverted world changes in the game: its doors, its exits, its flute's landings, its warps, its signs.
    private void SetInverted()
    {
        // everything an open world changes, first
        SetOpen();
        Write(Snes(0x30804A), 0x01);   // main toggle
        Write(Snes(0x0283E0), 0xF0);   // residual portal
        Write(Snes(0x02B34D), 0xF0);   // residual portal
        Write(Snes(0x06DB78), 0x8B);   // residual portal
        Write(Snes(0x05AF79), 0xF0);   // vortex
        Write(Snes(0x0DB3C5), 0xC6);   // vortex
        Write(Snes(0x07A3F4), 0xF0);   // duck
        Write(Snes(0x07A3F4), 0xF0);   // (written twice, as the site does)
        Words(Snes(0x02E849), 0x0043, 0x0056, 0x0058, 0x006C, 0x006F, 0x0070, 0x007B, 0x007F, 0x001B);   // Dark World Flute Spots
        Words(Snes(0x02E8D5), 0x07C8);   // nudge flute spot 3 out of gargoyle statue
        Words(Snes(0x02E8F7), 0x01F8);   // nudge flute spot 3 out of gargoyle statue
        Write(Snes(0x07A943), 0xF0);   // Dark to light world mirror
        Write(Snes(0x07A96D), 0xD0);   // residual portal
        Write(Snes(0x08D40C), 0xD0);   // morph poof
        Write(0x180174, 0x01);   // (the worlds are told apart by the area, not by the door taken)
        // remove diggable light world portals
        Write(Snes(0x1BC428), 0x00);
        Write(Snes(0x1BC43A), 0x00);
        Write(Snes(0x1BC590), 0x00);
        Write(Snes(0x1BC5A1), 0x00);
        Write(Snes(0x1BC5B1), 0x00);
        Write(Snes(0x1BC5C7), 0x00);
        Write(0x15B8C, 0x6C);   // update link's house exit to be dark world (All the other exit table values can be reused)
        Write(0xDBB73 + 0x00, 0x53);   // entering links house door leads to bomb shop
        Write(0xDBB73 + 0x52, 0x01);   // entering bomb shop leads to links house
        // swap GT and AT entrances
        Write(0xDBB73 + 0x23, 0x37);   // entering AT Door Leads to GT
        Write(0xDBB73 + 0x36, 0x24);   // entering GT Door Leads to AT
        Words(0x15AEE + 2 * 0x38, 0x00e0);   // exiting AT leads to GT
        Words(0x15AEE + 2 * 0x25, 0x000c);   // exiting GT leads to AT
        // Bumper Cave (Bottom) => Old Man Cave (West)
        Write(0xDBB73 + 0x15, 0x06);
        Words(0x15AEE + 2 * 0x17, 0x00F0);
        // Old Man Cave (West) => Bumper Cave (Bottom)
        Write(0xDBB73 + 0x05, 0x16);
        Words(0x15AEE + 2 * 0x07, 0x00FB);
        // Death Mountain Return Cave (West) => Bumper Cave (Top)
        Write(0xDBB73 + 0x2D, 0x17);
        Words(0x15AEE + 2 * 0x2F, 0x00EB);
        // Old Man Cave (East) => Death Mountain Return Cave (West)
        Write(0xDBB73 + 0x06, 0x2E);
        Words(0x15AEE + 2 * 0x08, 0x00e6);
        // Bumper Cave (Top) => Dark Death Mountain Fairy
        Write(0xDBB73 + 0x16, 0x5E);
        // fix trock doors for reverse entrances
        Write(0xFED31, 0x0E);   // preopen bombable exit
        Write(0xFEE41, 0x0E);   // preopen bombable exit
        // Dark Death Mountain Healer Fairy => Old Man Cave (East)
        Write(0xDBB73 + 0x6F, 0x07);
        Words(0x15AEE + 2 * 0x18, 0x00f1);
        Write(0x15B8C + 0x18, 0x43);
        Words(0x15BDB + 2 * 0x18, 0x1400);
        Words(0x15C79 + 2 * 0x18, 0x0294);
        Words(0x15D17 + 2 * 0x18, 0x0600);
        Words(0x15DB5 + 2 * 0x18, 0x02e8);
        Words(0x15E53 + 2 * 0x18, 0x0678);
        Words(0x15EF1 + 2 * 0x18, 0x0303);
        Words(0x15F8F + 2 * 0x18, 0x0685);
        Write(0x1602D + 0x18, 0x0a);
        Write(0x1607C + 0x18, 0xf6);
        Words(0x160CB + 2 * 0x18, 0x0000);
        Words(0x16169 + 2 * 0x18, 0x0000);
        // Pyramid Exit <= Houlihan
        Words(0x15AEE + 2 * 0x3D, 0x0003);
        Write(0x15B8C + 0x3D, 0x5b);
        Words(0x15BDB + 2 * 0x3D, 0x0b0e);
        Words(0x15C79 + 2 * 0x3D, 0x075a);
        Words(0x15D17 + 2 * 0x3D, 0x0674);
        Words(0x15DB5 + 2 * 0x3D, 0x07a8);
        Words(0x15E53 + 2 * 0x3D, 0x06e8);
        Words(0x15EF1 + 2 * 0x3D, 0x07c7);
        Words(0x15F8F + 2 * 0x3D, 0x06f3);
        Write(0x1602D + 0x3D, 0x06);
        Write(0x1607C + 0x3D, 0xfa);
        Words(0x160CB + 2 * 0x3D, 0x0000);
        Words(0x16169 + 2 * 0x3D, 0x0000);
        // Change sanc spawn point to dark sanc
        Words(Snes(0x02D8D4), 0x112);
        Write(Snes(0x02D8E8), 0x22, 0x22, 0x22, 0x23, 0x04, 0x04, 0x04, 0x05);
        Words(Snes(0x02D91A), 0x0400);
        Words(Snes(0x02D928), 0x222e);
        Words(Snes(0x02D936), 0x229a);
        Words(Snes(0x02D944), 0x0480);
        Words(Snes(0x02D952), 0x00a5);
        Words(Snes(0x02D960), 0x007F);
        Write(Snes(0x02D96D), 0x14);
        Write(Snes(0x02D974), 0x00);
        Write(Snes(0x02D97B), 0xFF);
        Write(Snes(0x02D982), 0x00);
        Write(Snes(0x02D989), 0x02);
        Write(Snes(0x02D990), 0x00);
        Words(Snes(0x02D998), 0x0000);
        Words(Snes(0x02D9A6), 0x005A);
        Write(Snes(0x02D9B3), 0x12);
        // Write dark sanc exit data to StartingAreaExitTable table
        Write(0x180250, 0x12, 0x01, 0x53, 0x1e, 0x00, 0x00, 0x04, 0xe2, 0x06, 0x46, 0x04, 0x58, 0x07, 0x6d, 0x04, 0x5f, 0x07, 0x00, 0x00, 0x00);
        // Write to StartingAreaExitOffset table to indicate that dark sanc spawn uses first row in table
        Write(0x180240, 0x00, 0x01, 0x00, 0x00, 0x00, 0x00, 0x00);
        Write(Snes(0x308350), 0x00, 0x00, 0x01);   // Death mountain cave should start on overworld
        // Change old man spawn point to End of old man cave
        Words(Snes(0x02D8DE), 0x00F1);
        Write(Snes(0x02D910), 0x1F, 0x1E, 0x1F, 0x1F, 0x03, 0x02, 0x03, 0x03);
        Words(Snes(0x02D924), 0x0300);
        Words(Snes(0x02D932), 0x1F10);
        Words(Snes(0x02D940), 0x1FC0);
        Words(Snes(0x02D94E), 0x0378);
        Words(Snes(0x02D95C), 0x0187);
        Words(Snes(0x02D96A), 0x017F);
        Write(Snes(0x02D972), 0x06);
        Write(Snes(0x02D979), 0x00);
        Write(Snes(0x02D980), 0xFF);
        Write(Snes(0x02D987), 0x00);
        Write(Snes(0x02D98E), 0x22);
        Write(Snes(0x02D995), 0x12);
        Words(Snes(0x02D9A2), 0x0000);
        Words(Snes(0x02D9B0), 0x0007);
        Write(Snes(0x02D9B8), 0x12);
        // Write to StartingAreaOverworldDoor table to indicate the overworld door being used for
        // the single entrance spawn point
        Write(0x180247, 0x00, 0x5A, 0x00, 0x00, 0x00, 0x00, 0x00);
        // aga tower exit/ pyramid spawn (now hyrule castle ledge spawn)
        Words(0x15AEE + 2 * 0x06, 0x0020);
        Write(0x15B8C + 0x06, 0x1B);
        Words(0x15BDB + 2 * 0x06, 0x00AE);
        Words(0x15C79 + 2 * 0x06, 0x0610);
        Words(0x15D17 + 2 * 0x06, 0x077E);
        Words(0x15DB5 + 2 * 0x06, 0x0672);
        Words(0x15E53 + 2 * 0x06, 0x07F8);
        Words(0x15EF1 + 2 * 0x06, 0x067D);
        Words(0x15F8F + 2 * 0x06, 0x0803);
        Write(0x1602D + 0x06, 0x00);
        Write(0x1607C + 0x06, 0xf2);
        Words(0x160CB + 2 * 0x06, 0x0000);
        Words(0x16169 + 2 * 0x06, 0x0000);
        // move flute spot 9 (notice that the values of this match the 2nd, 3rd etc value of hyrule castle spawn)
        Words(Snes(0x02E87B), 0x00ae);
        Words(Snes(0x02E89D), 0x0610);
        Words(Snes(0x02E8BF), 0x077e);
        Words(Snes(0x02E8E1), 0x0672);
        Words(Snes(0x02E903), 0x07f8);
        Words(Snes(0x02E925), 0x067d);
        Words(Snes(0x02E947), 0x0803);
        Words(Snes(0x02E969), 0x0000);
        Words(Snes(0x02E98B), 0xFFF2);
        Write(Snes(0x1AF696), 0xF0);   // Bat X position
        Write(Snes(0x1AF6B2), 0x33);   // Bat delay
        // New Hole Mask Position
        Write(Snes(0x1AF730), 
            0x6A, 0x9E, 0x0C, 0x00, 0x7A, 0x9E, 0x0C, 0x00, 0x8A, 0x9E, 0x0C, 0x00,
            0x6A, 0xAE, 0x0C, 0x00, 0x7A, 0xAE, 0x0C, 0x00, 0x8A, 0xAE, 0x0C, 0x00,
            0x67, 0x97, 0x0C, 0x00, 0x8D, 0x97, 0x0C, 0x00);
        // redefine some map16 tiles
        Words(Snes(0x0FF1C8), 
            0x190F, 0x190F, 0x190F, 0x194C, 0x190F, 0x194B, 0x190F, 0x195C, 0x594B, 0x194C, 0x19EE, 0x19EE,
            0x194B, 0x19EE, 0x19EE, 0x19EE, 0x594B, 0x190F, 0x595C, 0x190F, 0x190F, 0x195B, 0x190F, 0x190F,
            0x19EE, 0x19EE, 0x195C, 0x19EE, 0x19EE, 0x19EE, 0x19EE, 0x595C, 0x595B, 0x190F, 0x190F, 0x190F);
        // Redefine more map16 tiles
        Words(Snes(0x0FA480), 0x190F, 0x196B, 0x9D04, 0x9D04, 0x196B, 0x190F, 0x9D04, 0x9D04);
        // update pyramid hole entrances
        Words(Snes(0x1bb810), 0x00BE, 0x00C0, 0x013E);
        Words(Snes(0x1bb836), 0x001B, 0x001B, 0x001B);
        // add an extra pyramid hole entrance
        Words(Snes(0x308300), 0x0140);   // ExtraHole_Map16
        Words(Snes(0x308320), 0x001B);   // ExtraHole_Area
        Write(Snes(0x308340), 0x7B);   // ExtraHole_Entrance
        // prioritize retreat Bat and use 3rd sprite group
        Words(Snes(0x1af504), 0x148B);
        Words(Snes(0x1af50c), 0x149B);
        Words(Snes(0x1af514), 0x14A4);
        Words(Snes(0x1af51c), 0x1489);
        Words(Snes(0x1af524), 0x14AC);
        Words(Snes(0x1af52c), 0x54AC);
        Words(Snes(0x1af534), 0x148C);
        Words(Snes(0x1af53c), 0x548C);
        Words(Snes(0x1af544), 0x1484);
        Words(Snes(0x1af54c), 0x5484);
        Words(Snes(0x1af554), 0x14A2);
        Words(Snes(0x1af55c), 0x54A2);
        Words(Snes(0x1af564), 0x14A0);
        Words(Snes(0x1af56c), 0x54A0);
        Words(Snes(0x1af574), 0x148E);
        Words(Snes(0x1af57c), 0x548E);
        Words(Snes(0x1af584), 0x14AE);
        Words(Snes(0x1af58c), 0x54AE);
        // Make retreat bat gfx available in Hyrule castle.
        Write(Snes(0x00DB9D), 0x1A);   // sprite set 1, section 3
        Write(Snes(0x00DC09), 0x1A);   // sprite set 27, section 3
        // use new castle hole graphics (The values are the SNES address of the graphics: 31e000)
        Write(Snes(0x00D009), 0x31);
        Write(Snes(0x00D0e8), 0xE0);
        Write(Snes(0x00D1c7), 0x00);
        Words(Snes(0x1BE8DA), 0x39AD);   // add color for shading for castle hole
        Write(0x180169, 0x02);   // lock aga door
        Write(0xF6E58, 0x80);   // don't allow "whirlpool" under castle gate
        // Turtle rock tail
        Write(0x0086E, 0x5C, 0x00, 0xA0, 0xA1);   // JML.l $A1A000 (a.k.a. JML.l InvertedTileAttributeLookup)
        // Add warps under rocks, etc.
        Write(Snes(0x1BC67A), 0x2E, 0x0B, 0x82);   // Replace a rupee under bush to add a warp on map 80 (top of kak)
        Write(Snes(0x1BC81E), 0x94, 0x1D, 0x82);   // Replace a heart under bush to add a warp on map 120 (mire)
        Write(Snes(0x1BC655), 0x4A, 0x1D, 0x82);   // Replace a bomb under bush to add a warp on map 78 (Death Mountain)
        Write(Snes(0x1BC80D), 0xB2, 0x0B, 0x82);   // map 111
        Write(Snes(0x1BC3DF), 0xD8, 0xD1);   // new pointer for map 115 no items to replace
        Write(Snes(0x1BD1D8), 0xA8, 0x02, 0x82, 0xFF, 0xFF);   // new data for map115
        Write(Snes(0x1BC85A), 0x50, 0x0F, 0x82);
        // move pyramid exit overworld door
        Words(0xDB96F + 2 * 0x35, 0x001B);
        Words(0xDBA71 + 2 * 0x35, 0x06A4);
        Write(0xDBB73 + 0x35, 0x36);
        // Remove Hyrule Castle Gate warp
        Write(Snes(0x09D436), 0xF3);   // replace whirlpool with (harmless) SpritePositionTarget Overlord
        // Pyramid exits to new hyrule castle area
        Words(0x15AEE + 2 * 0x37, 0x0010);
        Write(0x15B8C + 0x37, 0x1B);
        Words(0x15BDB + 2 * 0x37, 0x0418);
        Words(0x15C79 + 2 * 0x37, 0x0679);
        Words(0x15D17 + 2 * 0x37, 0x06B4);
        Words(0x15DB5 + 2 * 0x37, 0x06C6);
        Words(0x15E53 + 2 * 0x37, 0x0728);
        Words(0x15EF1 + 2 * 0x37, 0x06E6);
        Words(0x15F8F + 2 * 0x37, 0x0733);
        Write(0x1602D + 0x37, 0x07);
        Write(0x1607C + 0x37, 0xf9);
        Words(0x160CB + 2 * 0x37, 0x0000);
        Words(0x16169 + 2 * 0x37, 0x0000);
        Write(Snes(0x1BC387), 0xDD, 0xD1);   // New pointer for map 71 no items to replace
        Write(Snes(0x1BD1DD), 0xA4, 0x06, 0x82, 0x9E, 0x06, 0x82, 0xFF, 0xFF);   // new data for map 71
        Write(0x180089, 0x01);   // open TR main entrance on exiting
        Write(Snes(0x0ABFBB), 0x90);   // move mirror portal indicator to correct map (0xB0 normally)
        Write(Snes(0x0280A6), 0xD0);   // Spawn logic
        Write(Snes(0x06B2AB), 0xF0, 0xE1, 0x05);   // frog pickup on contact
        Texts.Set("sign_path_to_death_mountain", "→ Bumper Cave\nYou need Cape and Mirror, but not Hookshot");
        Texts.Set("sign_bumper_cave", "Cave to lost, old man.\nGood luck.");
        Texts.Set("sign_east_of_bomb_shop", "\n← Your House");
        Texts.Set("sign_east_of_links_house", "\n← Bomb Shoppe");
        Texts.Set("kiki_leaving_screen", "{NOTEXT}", false);
        Texts.Set("dark_sanctuary", "{NOTEXT}", false);
        Texts.Set("dark_sanctuary_yes", "{NOTEXT}", false);
        Texts.Set("dark_sanctuary_no", "If you want that healing you're gonna need 20 rupees.");
        Texts.Set("menu_start_2", "{MENU}\n{SPEED0}\n≥@'s House\n Dark Chapel\n{CHOICE3}", false);
        Texts.Set("menu_start_3", "{MENU}\n{SPEED0}\n≥@'s House\n Dark Chapel\n Dark Mountain\n{CHOICE2}", false);
        Texts.Set("intro_main", "{INTRO}\n Episode  III\n{PAUSE3}\n A Link to\n   the Past\n"
            + "{PAUSE3}\nInverted\n  Randomizer\n{PAUSE3}\nAfter mostly disregarding what happened in the first two games,\n"
            + "{PAUSE3}\nLink has been transported to the Dark World\n{PAUSE3}\nWhile he was slumbering,\n"
            + "{PAUSE3}\nWhatever will happen?\n{PAUSE3}\n{CHANGEPIC}\nGanon has moved around all the items in Hyrule.\n"
            + "{PAUSE7}\nYou will have to find all the items necessary to beat Ganon.\n"
            + "{PAUSE7}\nThis is your chance to be a hero.\n{PAUSE3}\n{CHANGEPIC}\n"
            + "You must get the 7 crystals to beat Ganon.\n{PAUSE9}\n{CHANGEPIC}", false);
    }
}
