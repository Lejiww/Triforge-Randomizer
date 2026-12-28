// From Enemizer, MIT License, Copyright (c) 2023 Zarby89.
// Its tables, not to be changed by hand.
namespace Randomizer.Alttpr.Foes;

internal static partial class Tables
{
    private static readonly int[] s_not1 =
        [210, 268];
    private static readonly int[] s_not2 =
        [11, 22, 25, 30, 38, 39, 54, 63, 66, 64, 70, 73, 75, 78, 85, 87, 95, 101, 106, 116, 118, 125, 127, 131, 132, 133, 140, 141, 146, 149, 152, 155, 156, 157, 158, 160, 170,
        175, 179, 186, 187, 188, 198, 203, 206, 208, 210, 213, 216, 220, 223, 228, 231, 238, 249, 253, 268];

    /// <summary>Every kind (those over 0x100 are not seen: they make others come), the pictures it is drawn with, where it can be.</summary>
    public static readonly Foe[] All =
    [
        new(0x00, Traits.NoKey | Traits.Enemy) { Sheet3 = [17, 25], NotIn = s_not1 },   // Raven
        new(0x01, Traits.NoKey | Traits.Enemy) { Sheet2 = [18], NotIn = s_not1 },   // Vulture
        new(0x03, Traits.NeverInside | Traits.NeverOutside | Traits.Enemy),   // Empty
        new(0x04, Traits.Stays | Traits.NeverInside | Traits.NeverOutside | Traits.Thing) { Sheet3 = [82, 83] },   // Pull Switch (Good)
        new(0x06, Traits.Stays | Traits.NeverInside | Traits.NeverOutside | Traits.Thing) { Sheet3 = [82, 83] },   // Pull Switch (Trap)
        new(0x08, Traits.Killable | Traits.Enemy) { Sheet2 = [12, 24] },   // Octorok (One Way)
        new(0x09, Traits.Boss | Traits.Stays | Traits.Enemy) { Sheet2 = [48] },   // Moldorm (Boss)
        new(0x0a, Traits.Killable | Traits.Enemy) { Sheet2 = [12] },   // Octorok (Four Way)
        new(0x0b, Traits.Enemy) { Sheet3 = [21, 80], NotIn = s_not1 },   // Chicken
        new(0x0d, Traits.Killable | Traits.NoKey | Traits.Enemy) { Sheet3 = [17], NotIn = [268] },   // Buzzblob
        new(0x0e, Traits.Killable | Traits.Enemy) { Sheet0 = [22], Sheet2 = [23] },   // Snapdragon
        new(0x0f, Traits.NoKey | Traits.Enemy) { Sheet2 = [12], NotIn = s_not1 },   // Octoballoon
        new(0x10, Traits.NeverInside | Traits.NeverOutside | Traits.Enemy) { Sheet2 = [12] },   // Octoballoon Hatchlings
        new(0x11, Traits.Killable | Traits.Enemy) { Sheet0 = [22] },   // Hinox
        new(0x12, Traits.Killable | Traits.Enemy) { Sheet2 = [23] },   // Moblin
        new(0x13, Traits.Killable | Traits.Enemy) { Sheet1 = [30] },   // Mini Helmasaur
        new(0x14, Traits.Stays | Traits.NeverInside | Traits.NeverOutside | Traits.Thing),   // Gargoyle's Domain Gate
        new(0x15, Traits.Enemy) { Sheet3 = [82, 83], NotIn = [64, 210, 268] },   // Antifairy
        new(0x16, Traits.Stays | Traits.Person) { Sheet2 = [76] },   // Sahasrahla / Aginah
        new(0x17, Traits.Killable | Traits.NoKey | Traits.Enemy) { Sheet3 = [17], NotIn = [268] },   // Bush Hoarder
        new(0x18, Traits.Killable | Traits.Enemy) { Sheet1 = [30] },   // Mini Moldorm
        new(0x19, Traits.NoKey | Traits.Enemy) { Sheet3 = [14, 21], NotIn = s_not1 },   // Poe
        new(0x1a, Traits.Stays | Traits.Person) { Sheet1 = [77], Sheet3 = [21] },   // Dwarves
        new(0x1b, Traits.Stays | Traits.NeverInside | Traits.NeverOutside | Traits.Enemy),   // Arrow
        new(0x1c, Traits.Stays | Traits.Thing) { Sheet3 = [82, 83], NotIn = [11, 22, 25, 30, 38, 39, 54, 63, 66, 64, 70, 73, 75, 78, 85, 87, 95, 101, 106, 116, 118, 125,
            127, 131, 132, 133, 140, 141, 146, 149, 152, 155, 156, 157, 158, 160, 170, 175, 179, 186, 187, 188, 198, 203, 206, 208, 210, 213, 216, 220, 223, 228, 231, 238, 249, 253,
            268, 63] },   // Statue
        new(0x1d, Traits.Stays | Traits.NeverInside | Traits.NeverOutside | Traits.Enemy),   // Weathervane
        new(0x1e, Traits.Stays | Traits.NeverInside | Traits.NeverOutside | Traits.Thing) { Sheet3 = [82, 83] },   // Crystal Switch
        new(0x1f, Traits.Stays | Traits.Person) { Sheet0 = [81] },   // Bug-Catching Kid
        new(0x20, Traits.Enemy) { Sheet2 = [37] },   // Sluggula
        new(0x21, Traits.Stays | Traits.NeverInside | Traits.NeverOutside | Traits.Thing) { Sheet3 = [83] },   // Push Switch
        new(0x22, Traits.Killable | Traits.Enemy) { Sheet0 = [22] },   // Ropa
        new(0x23, Traits.Killable | Traits.NoKey | Traits.Enemy) { Sheet0 = [31] },   // Red Bari
        new(0x24, Traits.Killable | Traits.Enemy) { Sheet0 = [31] },   // Blue Bari
        new(0x25, Traits.Stays | Traits.Person) { Sheet0 = [21] },   // Talking Tree
        new(0x26, Traits.Enemy) { Sheet1 = [30] },   // Hardhat Beetle
        new(0x27, Traits.Enemy) { Sheet3 = [16], NotIn = [127, 268] },   // Deadrock
        new(0x28, Traits.Stays | Traits.Person),   // Storytellers
        new(0x29, Traits.Stays | Traits.Person) { Sheet0 = [14, 79] },   // Blind Hideout attendant
        new(0x2a, Traits.Stays | Traits.Person) { Groups = [6] },   // Sweeping Lady
        new(0x2b, Traits.Stays | Traits.NeverInside | Traits.NeverOutside | Traits.Enemy),   // Multipurpose Sprite
        new(0x2c, Traits.Stays | Traits.Person) { Sheet2 = [74] },   // Lumberjacks
        new(0x2d, Traits.Stays | Traits.NeverInside | Traits.NeverOutside | Traits.Thing),   // Telepathic tile
        new(0x2e, Traits.Stays | Traits.NeverInside | Traits.NeverOutside | Traits.Enemy),   // Flute Boy's Notes
        new(0x2f, Traits.Stays | Traits.Person) { Groups = [6] },   // Race HP NPCs
        new(0x30, Traits.Stays | Traits.Person) { Groups = [6] },   // Person
        new(0x31, Traits.Stays | Traits.Person) { Sheet0 = [75] },   // Fortune Teller
        new(0x32, Traits.Stays | Traits.Person) { Sheet0 = [79] },   // Angry Brothers
        new(0x33, Traits.Stays | Traits.NeverInside | Traits.NeverOutside | Traits.Thing),   // Pull For Rupees Sprite
        new(0x34, Traits.Stays | Traits.Person) { Groups = [6] },   // Scared Girl 2
        new(0x35, Traits.Stays | Traits.Person),   // Innkeeper
        new(0x36, Traits.Stays | Traits.Person) { Sheet2 = [76] },   // Witch
        new(0x37, Traits.Stays | Traits.NeverInside | Traits.NeverOutside | Traits.Thing),   // Waterfall
        new(0x38, Traits.Stays | Traits.NeverInside | Traits.NeverOutside | Traits.Enemy),   // Arrow Target (Eye Statue in PoD)
        new(0x39, Traits.Stays | Traits.Person) { Sheet3 = [17] },   // Average Middle-Aged Man
        new(0x3a, Traits.Stays | Traits.Person) { Sheet3 = [29] },   // Half Magic Bat
        new(0x3b, Traits.Stays | Traits.NeverInside | Traits.NeverOutside | Traits.Enemy),   // Dash Item
        new(0x3c, Traits.Stays | Traits.Person) { Groups = [6] },   // Village Kid
        new(0x3d, Traits.Stays | Traits.Person) { Groups = [6] },   // Scared ladies outside houses, the chickens' lady
        new(0x3e, Traits.Enemy) { Sheet3 = [17], NotIn = [268] },   // Rock Hoarder
        new(0x3f, Traits.Stays | Traits.Person | Traits.NeverInside | Traits.NeverOutside),   // Tutorial Soldier
        new(0x40, Traits.Stays | Traits.NeverInside | Traits.NeverOutside | Traits.Enemy) { Sheet3 = [63] },   // Lightning Lock
        new(0x41, Traits.Killable | Traits.Enemy) { Sheet1 = [13, 73] },   // Blue Sword Soldier / Used by guards to detect player
        new(0x42, Traits.Killable | Traits.Enemy) { Sheet1 = [73] },   // Green Sword Soldier
        new(0x43, Traits.Killable | Traits.Enemy) { Sheet1 = [13, 73] },   // Red Spear Soldier
        new(0x44, Traits.Killable | Traits.Enemy) { Sheet0 = [70], Sheet1 = [73] },   // Assault Sword Soldier
        new(0x45, Traits.Killable | Traits.Enemy) { Sheet1 = [13, 73] },   // Green Spear Soldier
        new(0x46, Traits.Killable | Traits.Enemy) { Sheet0 = [72], Sheet1 = [73] },   // Blue Archer
        new(0x47, Traits.Killable | Traits.Enemy) { Sheet0 = [72], Sheet1 = [73] },   // Green Archer
        new(0x48, Traits.Killable | Traits.Enemy) { Sheet0 = [70], Sheet1 = [73] },   // Red Javelin Soldier
        new(0x49, Traits.Killable | Traits.Enemy) { Sheet0 = [70], Sheet1 = [73] },   // Red Javelin Soldier 2
        new(0x4a, Traits.Killable | Traits.Enemy) { Sheet0 = [70], Sheet1 = [73] },   // Red Bomb Soldiers
        new(0x4b, Traits.Killable | Traits.Enemy) { Sheet1 = [73], Sheet2 = [19] },   // Green Soldier Recruits
        new(0x4c, Traits.Killable | Traits.NoKey | Traits.Enemy) { Sheet2 = [18], NotIn = [268] },   // Geldman
        new(0x4d, Traits.Enemy) { Sheet3 = [17] },   // Rabbit
        new(0x4e, Traits.Killable | Traits.Enemy) { Sheet1 = [44] },   // Popo
        new(0x4f, Traits.Killable | Traits.Enemy) { Sheet1 = [44] },   // Popo 2
        new(0x50, Traits.Stays | Traits.NeverInside | Traits.NeverOutside | Traits.Enemy) { Sheet2 = [46] },   // Cannon Balls
        new(0x51, Traits.Killable | Traits.Enemy) { Sheet3 = [16], NotIn = [268] },   // Armos
        new(0x52, Traits.Stays | Traits.Person) { Sheet3 = [68] },   // Giant Zora
        new(0x53, Traits.Boss | Traits.Stays | Traits.Enemy) { Sheet3 = [29] },   // Armos Knights (Boss)
        new(0x54, Traits.Boss | Traits.Stays | Traits.Enemy) { Sheet3 = [49] },   // Lanmolas (Boss)
        new(0x55, Traits.NoKey | Traits.Swims | Traits.Enemy) { Sheet2 = [12, 24] },   // Fireball Zora
        new(0x56, Traits.Killable | Traits.NoKey | Traits.Swims | Traits.Enemy) { Sheet2 = [12], Sheet3 = [68] },   // Walking Zora
        new(0x57, Traits.Stays | Traits.NeverInside | Traits.NeverOutside | Traits.Enemy) { Sheet2 = [18] },   // Desert Palace Barriers
        new(0x58, Traits.Killable | Traits.Enemy) { Sheet2 = [12] },   // Crab
        new(0x59, Traits.Stays | Traits.NeverInside | Traits.NeverOutside | Traits.Enemy) { Sheet2 = [55], Sheet3 = [54] },   // Bird
        new(0x5a, Traits.Stays | Traits.NeverInside | Traits.NeverOutside | Traits.Enemy) { Sheet2 = [55], Sheet3 = [54] },   // Squirrel
        new(0x5b, Traits.Enemy) { Sheet0 = [31] },   // Spark (Left to Right)
        new(0x5c, Traits.Enemy) { Sheet0 = [31] },   // Spark (Right to Left)
        new(0x5d, Traits.Enemy) { Sheet2 = [39], NotIn = s_not2 },   // Roller (vertical moving)
        new(0x5e, Traits.Enemy) { Sheet2 = [39], NotIn = s_not2 },   // Roller (vertical moving)
        new(0x5f, Traits.Enemy) { Sheet2 = [39], NotIn = s_not2 },   // Roller
        new(0x60, Traits.Enemy) { Sheet2 = [39], NotIn = s_not2 },   // Roller (horizontal moving)
        new(0x61, Traits.Enemy) { Sheet1 = [44], NotIn = s_not2 },   // Beamos
        new(0x62, Traits.Stays | Traits.NeverInside | Traits.NeverOutside | Traits.Thing) { Sheet2 = [55], Sheet3 = [54] },   // Master Sword
        new(0x63, Traits.Killable | Traits.NeverInside | Traits.NeverOutside | Traits.Enemy) { Sheet0 = [47] },   // Devalant (Non-shooter)
        new(0x64, Traits.Killable | Traits.NeverInside | Traits.NeverOutside | Traits.Enemy) { Sheet0 = [47] },   // Devalant (Shooter)
        new(0x65, Traits.Stays | Traits.Person) { Sheet0 = [75] },   // Shooting Gallery Proprietor
        new(0x66, Traits.Stays | Traits.NeverInside | Traits.NeverOutside | Traits.Thing) { Sheet0 = [47] },   // Moving Cannon Ball Shooters (Right)
        new(0x67, Traits.Stays | Traits.NeverInside | Traits.NeverOutside | Traits.Thing) { Sheet0 = [47] },   // Moving Cannon Ball Shooters (Left)
        new(0x68, Traits.Stays | Traits.NeverInside | Traits.NeverOutside | Traits.Thing) { Sheet0 = [47] },   // Moving Cannon Ball Shooters (Down)
        new(0x69, Traits.Stays | Traits.NeverInside | Traits.NeverOutside | Traits.Thing) { Sheet0 = [47] },   // Moving Cannon Ball Shooters (Up)
        new(0x6a, Traits.Killable | Traits.Enemy) { Sheet0 = [70], Sheet1 = [73] },   // Ball N' Chain Trooper
        new(0x6b, Traits.Killable | Traits.Enemy) { Sheet0 = [70], Sheet1 = [73] },   // Cannon Soldier
        new(0x6c, Traits.Stays | Traits.NeverInside | Traits.NeverOutside | Traits.Enemy),   // Mirror Portal
        new(0x6d, Traits.Killable | Traits.Enemy) { Sheet2 = [28, 36] },   // Rat
        new(0x6e, Traits.Killable | Traits.Enemy) { Sheet2 = [28, 36] },   // Rope
        new(0x6f, Traits.Killable | Traits.NoKey | Traits.Enemy) { Sheet2 = [28, 36] },   // Keese
        new(0x71, Traits.Killable | Traits.Enemy) { Sheet0 = [47] },   // Leever
        new(0x72, Traits.Stays | Traits.NeverInside | Traits.NeverOutside | Traits.Enemy) { Sheet3 = [54] },   // Activator for the ponds (where you throw in items)
        new(0x73, Traits.Stays | Traits.Person) { Sheet0 = [71, 81] },   // Uncle / Priest
        new(0x74, Traits.Stays | Traits.Person) { Groups = [6] },   // Running Man
        new(0x75, Traits.Stays | Traits.Person) { Groups = [6] },   // Bottle Salesman
        new(0x76, Traits.Stays | Traits.Person),   // Princess Zelda
        new(0x78, Traits.Stays | Traits.Person) { Sheet0 = [75], Sheet1 = [77], Sheet2 = [74] },   // Village Elder
        new(0x7a, Traits.Boss | Traits.Stays | Traits.NeverInside | Traits.NeverOutside | Traits.Enemy) { Sheet0 = [85], Sheet1 = [26, 61], Sheet2 = [66], Sheet3 = [67] },   // Agahnim
        new(0x7b, Traits.NeverInside | Traits.NeverOutside | Traits.Enemy),   // Agahnim Energy Ball
        new(0x7c, Traits.Enemy) { Sheet0 = [31], NotIn = s_not1 },   // Floating Stalfos Head Sprite
        new(0x7d, Traits.Enemy) { Sheet3 = [82, 83], NotIn = s_not2 },   // Big Spike Trap
        new(0x7e, Traits.Enemy) { Sheet0 = [31] },   // Guruguru Bar (Clockwise)
        new(0x7f, Traits.Enemy) { Sheet0 = [31] },   // Guruguru Bar (Counter Clockwise)
        new(0x80, Traits.Enemy) { Sheet0 = [31] },   // Winder
        new(0x81, Traits.NoKey | Traits.Swims | Traits.Enemy) { Sheet2 = [34], NotIn = s_not1 },   // Water Tektite (Hover, Water Bug)
        new(0x82, Traits.NeverInside | Traits.NeverOutside | Traits.Enemy) { Sheet3 = [82, 83] },   // Antifairy Circle
        new(0x83, Traits.Killable | Traits.Enemy) { Sheet2 = [46], NotIn = [268] },   // Green Eyegore/Mimic
        new(0x84, Traits.Enemy) { Sheet2 = [46] },   // Red Eyegore/Mimic
        new(0x86, Traits.NeverInside | Traits.NeverOutside | Traits.Enemy) { Sheet2 = [42] },   // Kodongos
        new(0x88, Traits.Boss | Traits.Stays | Traits.Enemy) { Sheet2 = [56], Sheet3 = [82] },   // Mothula (Boss)
        new(0x89, Traits.NeverInside | Traits.NeverOutside | Traits.Enemy) { Sheet2 = [56] },   // Mothula's Beam
        new(0x8a, Traits.Enemy) { Sheet3 = [82, 83], NotIn = [40, 11, 22, 25, 30, 38, 39, 54, 63, 66, 64, 70, 73, 75, 78, 85, 87, 95, 101, 106, 116, 118, 125, 127, 131,
            132, 133, 140, 141, 146, 149, 152, 155, 156, 157, 158, 160, 170, 175, 179, 186, 187, 188, 198, 203, 206, 208, 210, 213, 216, 220, 223, 228, 231, 238, 249, 253, 268] },   // Spike Trap
        new(0x8b, Traits.Killable | Traits.Enemy) { Sheet2 = [35] },   // Gibdo
        new(0x8c, Traits.Boss | Traits.Stays | Traits.Enemy) { Sheet2 = [57] },   // Arrghus (Boss)
        new(0x8d, Traits.Boss | Traits.Stays | Traits.Enemy) { Sheet2 = [57] },   // Arrghus spawn
        new(0x8e, Traits.Enemy) { Sheet2 = [42], NotIn = [268] },   // Terrorpin
        new(0x8f, Traits.Enemy) { Sheet1 = [32] },   // Slime
        new(0x90, Traits.Stays | Traits.NeverOutside | Traits.Enemy) { Sheet2 = [35], OnlyIn = [1, 2, 17, 33, 34, 50, 65, 66, 80, 81, 82, 96, 97, 98, 112, 113, 114, 128,
            129, 130, 137, 153, 168, 169, 170, 184, 185, 186, 200, 201, 216, 217, 218, 51, 67, 83, 99, 115, 116, 117, 131, 132, 133, 7, 23, 39, 49, 119, 135, 167, 32, 48, 64, 176,
            192, 208, 224, 9, 10, 11, 25, 26, 27, 42, 43, 58, 59, 74, 75, 90, 106, 6, 22, 38, 40, 52, 53, 54, 55, 56, 70, 84, 102, 118, 41, 57, 73, 86, 87, 88, 89, 103, 104, 68, 69,
            100, 101, 171, 172, 187, 188, 203, 204, 219, 220, 14, 30, 31, 46, 62, 63, 78, 79, 94, 95, 110, 126, 127, 142, 158, 159, 174, 175, 190, 191, 206, 222, 144, 145, 146, 147,
            151, 152, 160, 161, 162, 163, 177, 178, 179, 193, 194, 195, 209, 210, 4, 19, 20, 21, 35, 36, 164, 180, 181, 182, 183, 196, 197, 198, 199, 213, 214, 12, 13, 28, 29, 61, 76,
            77, 91, 92, 93, 107, 108, 109, 123, 124, 125, 139, 140, 141, 149, 150, 155, 156, 157, 165, 166] },   // Wallmaster
        new(0x91, Traits.Enemy) { Sheet1 = [32], NotIn = [268] },   // Stalfos Knight
        new(0x92, Traits.Boss | Traits.Stays | Traits.Enemy) { Sheet2 = [58], Sheet3 = [62] },   // Helmasaur King
        new(0x93, Traits.Stays | Traits.NeverInside | Traits.NeverOutside | Traits.Thing) { Sheet3 = [82, 83] },   // Bumper
        new(0x94, Traits.Stays | Traits.NeverInside | Traits.NeverOutside | Traits.NoKey | Traits.Swims | Traits.Enemy),   // Swimmers ('Evil')
        new(0x95, Traits.Stays | Traits.NeverInside | Traits.NeverOutside | Traits.Thing) { Sheet3 = [82, 83] },   // Eye Laser (Right)
        new(0x96, Traits.Stays | Traits.NeverInside | Traits.NeverOutside | Traits.Thing) { Sheet3 = [82, 83] },   // Eye Laser (Left)
        new(0x97, Traits.Stays | Traits.NeverInside | Traits.NeverOutside | Traits.Thing) { Sheet3 = [82, 83] },   // Eye Laser (Down)
        new(0x98, Traits.Stays | Traits.NeverInside | Traits.NeverOutside | Traits.Thing) { Sheet3 = [82, 83] },   // Eye Laser (Up)
        new(0x99, Traits.Killable | Traits.Enemy) { Sheet2 = [38] },   // Pengator
        new(0x9a, Traits.NoKey | Traits.Swims | Traits.Enemy) { Sheet2 = [34], NotIn = [268] },   // Kyameron (Water Splash)
        new(0x9b, Traits.Enemy) { Sheet2 = [37, 41] },   // Wizzrobe
        new(0x9c, Traits.Stays | Traits.Killable | Traits.NoKey | Traits.Enemy) { Sheet1 = [32] },   // Vermin Horizontal (Pirogusu)
        new(0x9d, Traits.Stays | Traits.Killable | Traits.NoKey | Traits.Enemy) { Sheet1 = [32] },   // Vermin Vertical (Pirogusu)
        new(0x9e, Traits.Stays | Traits.NeverInside | Traits.NeverOutside | Traits.Enemy) { Sheet2 = [78] },   // Ostrich (Haunted Grove)
        new(0x9f, Traits.Stays | Traits.NeverInside | Traits.NeverOutside | Traits.Enemy),   // Flute
        new(0xa0, Traits.Stays | Traits.NeverInside | Traits.NeverOutside | Traits.Enemy) { Sheet2 = [78] },   // Birds (Haunted Grove)
        new(0xa1, Traits.Stays | Traits.NeverInside | Traits.NeverOutside | Traits.Enemy) { Sheet2 = [38] },   // Freezor
        new(0xa2, Traits.Boss | Traits.Stays | Traits.Enemy) { Sheet2 = [60] },   // Kholdstare (Boss)
        new(0xa3, Traits.Boss | Traits.Stays | Traits.Enemy),   // Kholdstare's Shell
        new(0xa4, Traits.Boss | Traits.Stays | Traits.Enemy) { Sheet2 = [60] },   // Falling Ice
        new(0xa5, Traits.Killable | Traits.Enemy) { Sheet2 = [40] },   // Blue Zazak
        new(0xa6, Traits.Killable | Traits.Enemy) { Sheet2 = [40] },   // Red Zazak
        new(0xa7, Traits.Killable | Traits.Enemy) { Sheet0 = [31] },   // Stalfos
        new(0xa8, Traits.NoKey | Traits.Enemy) { Sheet3 = [27], NotIn = s_not1 },   // Bomber Flying Creatures from Darkworld
        new(0xa9, Traits.NoKey | Traits.Enemy) { Sheet3 = [27], NotIn = s_not1 },   // Bomber Flying Creatures from Darkworld
        new(0xaa, Traits.Killable | Traits.NoKey | Traits.Enemy) { Sheet3 = [27] },   // Pikit
        new(0xab, Traits.Stays | Traits.Person),   // Maiden
        new(0xac, Traits.Stays | Traits.NoKey | Traits.Taken | Traits.Enemy),   // Apple
        new(0xad, Traits.Stays | Traits.Person) { Sheet0 = [70], Sheet1 = [73], Sheet2 = [28] },   // Lost Old Man
        new(0xae, Traits.Stays | Traits.NeverInside | Traits.NeverOutside | Traits.Thing),   // Down Pipe
        new(0xaf, Traits.Stays | Traits.NeverInside | Traits.NeverOutside | Traits.Thing),   // Up Pipe
        new(0xb0, Traits.Stays | Traits.NeverInside | Traits.NeverOutside | Traits.Thing),   // Right Pipe
        new(0xb1, Traits.Stays | Traits.NeverInside | Traits.NeverOutside | Traits.Thing),   // Left Pipe
        new(0xb2, Traits.Stays | Traits.NeverInside | Traits.NeverOutside | Traits.Enemy) { Sheet0 = [31] },   // Good bee
        new(0xb3, Traits.Stays | Traits.NeverInside | Traits.NeverOutside | Traits.Thing),   // Hylian Inscription
        new(0xb4, Traits.Stays | Traits.NeverInside | Traits.NeverOutside | Traits.Thing) { Sheet3 = [21] },   // Thief's chest (not the one that follows you, the one that you grab from the DW smithy house)
        new(0xb5, Traits.Stays | Traits.Person) { Sheet1 = [77] },   // Bomb Salesman
        new(0xb6, Traits.Stays | Traits.Person) { Sheet3 = [25] },   // Kiki
        new(0xb7, Traits.Stays | Traits.Person),   // Maiden following you in Blind Dungeon
        new(0xb8, Traits.Enemy) { Sheet1 = [44] },   // Mimic
        new(0xb9, Traits.Stays | Traits.Person) { Sheet3 = [20] },   // Feuding Friends on Death Mountain
        new(0xba, Traits.Stays | Traits.NeverInside | Traits.NeverOutside | Traits.Enemy),   // Whirlpool
        new(0xbb, Traits.Stays | Traits.Person) { Sheet0 = [75], Sheet2 = [74], Sheet3 = [90], OnlyIn = [255, 274, 287] },   // Salesman, keeper of the chest game, giver of 300 rupees, thief of the chest game
        new(0xbb, Traits.Stays | Traits.Person) { Sheet0 = [75], Sheet1 = [77], Sheet2 = [74], Sheet3 = [90], OnlyIn = [271, 272] },   // Salesman, keeper of the chest game, giver of 300 rupees, thief of the chest game
        new(0xbb, Traits.Stays | Traits.Person) { Sheet1 = [77], Sheet2 = [74], Sheet3 = [90], OnlyIn = [272] },   // Salesman, keeper of the chest game, giver of 300 rupees, thief of the chest game
        new(0xbb, Traits.Stays | Traits.Person) { Sheet0 = [79], Sheet2 = [74], Sheet3 = [90], OnlyIn = [280] },   // Salesman, keeper of the chest game, giver of 300 rupees, thief of the chest game
        new(0xbb, Traits.Stays | Traits.Person) { Sheet0 = [14], OnlyIn = [291, 292] },   // Salesman, keeper of the chest game, giver of 300 rupees, thief of the chest game
        new(0xbb, Traits.Stays | Traits.Person) { Sheet0 = [14], Sheet2 = [74], Sheet3 = [90], OnlyIn = [291, 292] },   // Salesman, keeper of the chest game, giver of 300 rupees, thief of the chest game
        new(0xbb, Traits.Stays | Traits.Person) { Sheet0 = [14], Sheet2 = [74], Sheet3 = [80], OnlyIn = [293] },   // Salesman, keeper of the chest game, giver of 300 rupees, thief of the chest game
        new(0xbb, Traits.Stays | Traits.Person) { Sheet0 = [21], OnlyIn = [286] },   // Salesman, keeper of the chest game, giver of 300 rupees, thief of the chest game
        new(0xbc, Traits.Stays | Traits.Person) { Sheet0 = [79], Sheet1 = [77], Sheet2 = [74], Sheet3 = [80] },   // Drunk in the inn
        new(0xbd, Traits.Boss | Traits.Stays | Traits.Enemy) { Sheet3 = [61] },   // Vitreous (Large Eyeball)
        new(0xbe, Traits.Boss | Traits.Stays | Traits.Enemy) { Sheet3 = [61] },   // Vitreous (Small Eyeball)
        new(0xbf, Traits.Boss | Traits.Stays | Traits.Enemy) { Sheet3 = [61] },   // Vitreous' Lightning
        new(0xc0, Traits.Stays | Traits.Person) { Sheet2 = [24] },   // Monster in Lake of Ill Omen / Quake Medallion
        new(0xc1, Traits.Boss | Traits.Stays | Traits.Enemy) { Sheet0 = [85], Sheet1 = [61], Sheet2 = [66], Sheet3 = [67] },   // Agahnim teleporting Zelda to dark world
        new(0xc2, Traits.NeverInside | Traits.NeverOutside | Traits.Enemy) { Sheet3 = [16] },   // Boulders
        new(0xc3, Traits.Killable | Traits.Enemy) { Sheet2 = [40] },   // Gibo
        new(0xc4, Traits.NoKey | Traits.Enemy) { Sheet0 = [14, 21] },   // Thief
        new(0xc5, Traits.Stays | Traits.NeverInside | Traits.NeverOutside | Traits.Thing),   // Medusa
        new(0xc6, Traits.Stays | Traits.NeverInside | Traits.NeverOutside | Traits.Thing),   // Four Way Fireball Spitters (spit when you use your sword)
        new(0xc7, Traits.Enemy) { Sheet2 = [39] },   // Hokku-Bokku
        new(0xc8, Traits.Stays | Traits.Person) { Sheet2 = [57], Sheet3 = [54] },   // Big Fairy who heals you
        new(0xc9, Traits.Killable | Traits.Enemy) { Sheet3 = [16] },   // Tektite
        new(0xca, Traits.Enemy) { Sheet2 = [39] },   // Chain Chomp
        new(0xcb, Traits.Boss | Traits.Stays | Traits.Enemy) { Sheet0 = [64], Sheet3 = [63] },   // Trinexx
        new(0xcc, Traits.Boss | Traits.Stays | Traits.Enemy) { Sheet0 = [64], Sheet3 = [63] },   // Trinexx (one side head)
        new(0xcd, Traits.Boss | Traits.Stays | Traits.Enemy) { Sheet0 = [64], Sheet3 = [63] },   // Trinexx (the other side head)
        new(0xce, Traits.Boss | Traits.Stays | Traits.Enemy) { Sheet1 = [44], Sheet2 = [59] },   // Blind The Thief (Boss)
        new(0xcf, Traits.NoKey | Traits.Swims | Traits.Enemy) { Sheet3 = [25] },   // Swamola
        new(0xd0, Traits.Enemy) { Sheet3 = [20] },   // Lynel
        new(0xd1, Traits.Stays | Traits.NeverInside | Traits.NeverOutside | Traits.Enemy),   // Bunny Beam
        new(0xd2, Traits.Stays | Traits.NeverInside | Traits.Enemy),   // Flopping fish
        new(0xd3, Traits.Stays | Traits.NeverInside | Traits.NeverOutside | Traits.Enemy),   // Stal
        new(0xd4, Traits.Stays | Traits.NeverInside | Traits.NeverOutside | Traits.Enemy) { NotIn = s_not2 },   // Landmine
        new(0xd5, Traits.Stays | Traits.Person) { Sheet1 = [42] },   // Digging Game Proprietor
        new(0xd6, Traits.Boss | Traits.Stays | Traits.NeverInside | Traits.NeverOutside | Traits.Enemy) { Sheet0 = [33], Sheet1 = [65], Sheet2 = [69], Sheet3 = [51] },   // Ganon
        new(0xd7, Traits.Stays | Traits.NeverInside | Traits.NeverOutside | Traits.Enemy),   // Copy of Ganon
        new(0xd8, Traits.Stays | Traits.NeverOutside | Traits.NoKey | Traits.Taken | Traits.Enemy),   // Heart
        new(0xd9, Traits.Stays | Traits.NeverOutside | Traits.NoKey | Traits.Taken | Traits.Enemy),   // Green Rupee
        new(0xda, Traits.Stays | Traits.NeverOutside | Traits.NoKey | Traits.Taken | Traits.Enemy),   // Blue Rupee
        new(0xdb, Traits.Stays | Traits.NeverOutside | Traits.NoKey | Traits.Taken | Traits.Enemy),   // Red Rupee
        new(0xdc, Traits.Stays | Traits.NeverOutside | Traits.NoKey | Traits.Taken | Traits.Enemy),   // Bomb Refill (1)
        new(0xdd, Traits.Stays | Traits.NeverOutside | Traits.NoKey | Traits.Taken | Traits.Enemy),   // Bomb Refill (4)
        new(0xde, Traits.Stays | Traits.NeverOutside | Traits.NoKey | Traits.Taken | Traits.Enemy),   // Bomb Refill (8)
        new(0xdf, Traits.Stays | Traits.NeverOutside | Traits.NoKey | Traits.Taken | Traits.Enemy),   // Small Magic Refill
        new(0xe0, Traits.Stays | Traits.NeverOutside | Traits.NoKey | Traits.Taken | Traits.Enemy),   // Full Magic Refill
        new(0xe1, Traits.Stays | Traits.NeverOutside | Traits.NoKey | Traits.Taken | Traits.Enemy),   // Arrow Refill (5)
        new(0xe2, Traits.Stays | Traits.NeverOutside | Traits.NoKey | Traits.Taken | Traits.Enemy),   // Arrow Refill (10)
        new(0xe3, Traits.Stays | Traits.NeverOutside | Traits.NoKey | Traits.Taken | Traits.Enemy),   // Fairy
        new(0xe4, Traits.Stays | Traits.NeverOutside | Traits.NoKey | Traits.Taken | Traits.Enemy),   // Key
        new(0xe5, Traits.Stays | Traits.NeverInside | Traits.NeverOutside | Traits.Enemy),   // Big Key
        new(0xe6, Traits.Stays | Traits.NeverInside | Traits.NeverOutside | Traits.Enemy) { Sheet3 = [27] },   // Shield
        new(0xe7, Traits.Stays | Traits.NeverInside | Traits.NeverOutside | Traits.Enemy) { Sheet3 = [17] },   // Mushroom
        new(0xe8, Traits.Enemy) { Sheet3 = [17] },   // Fake Master Sword
        new(0xe9, Traits.Stays | Traits.Person) { Sheet0 = [75], Sheet3 = [90] },   // Keeper of the magic shop, and what he sells
        new(0xea, Traits.Stays | Traits.NeverInside | Traits.NeverOutside | Traits.Enemy),   // Heart Container
        new(0xeb, Traits.Stays | Traits.NeverInside | Traits.NeverOutside | Traits.Enemy),   // Heart Piece
        new(0xec, Traits.Stays | Traits.NeverInside | Traits.NeverOutside | Traits.Enemy),   // Bushes
        new(0xed, Traits.Stays | Traits.NeverInside | Traits.NeverOutside | Traits.Thing) { Sheet2 = [39] },   // Cane Of Somaria Platform
        new(0xee, Traits.Stays | Traits.NeverInside | Traits.NeverOutside | Traits.Thing) { Sheet0 = [93] },   // Mantle
        new(0xef, Traits.Stays | Traits.NeverInside | Traits.NeverOutside | Traits.Thing),   // Cane of Somaria Platform (Unused)
        new(0xf0, Traits.Stays | Traits.NeverInside | Traits.NeverOutside | Traits.Thing),   // Cane of Somaria Platform (Unused)
        new(0xf1, Traits.Stays | Traits.NeverInside | Traits.NeverOutside | Traits.Thing),   // Cane of Somaria Platform (Unused)
        new(0xf2, Traits.Stays | Traits.NeverInside | Traits.NeverOutside | Traits.Thing) { Sheet2 = [18] },   // Medallion Tablet
        new(0xf4, Traits.Overlord | Traits.Stays | Traits.NeverInside | Traits.Enemy) { Sheet3 = [16] },   // Falling Rocks (OW Overlord)
        new(0x102, Traits.Overlord | Traits.Stays | Traits.NeverInside | Traits.NeverOutside | Traits.Enemy) { Sheet2 = [46] },   // Cannon Balls (Eastern Palace, from the four walls)
        new(0x103, Traits.Overlord | Traits.Stays | Traits.NeverInside | Traits.NeverOutside | Traits.Enemy) { Sheet2 = [46] },   // Cannon Balls (Eastern Palace, first rooms)
        new(0x105, Traits.Overlord | Traits.Stays | Traits.NeverInside | Traits.NeverOutside | Traits.Enemy) { Sheet0 = [31] },   // Stalfos Head Trap
        new(0x106, Traits.Overlord | Traits.Stays | Traits.NeverInside | Traits.NeverOutside | Traits.Enemy) { Sheet2 = [28, 36] },   // 'Bomb drop' (Ropes) trap
        new(0x107, Traits.Overlord | Traits.Stays | Traits.NeverInside | Traits.NeverOutside | Traits.Enemy),   // Moving Floor
        new(0x108, Traits.Overlord | Traits.Stays | Traits.Enemy) { Sheet1 = [32] },   // 'Transformer' bunny beam
        new(0x109, Traits.Overlord | Traits.Stays | Traits.Enemy) { Sheet2 = [35] },   // Wallmaster
        new(0x10a, Traits.Overlord | Traits.Stays | Traits.NeverInside | Traits.NeverOutside | Traits.Enemy) { Sheet3 = [82] },   // Floor Drop (Square)
        new(0x10b, Traits.Overlord | Traits.Stays | Traits.NeverInside | Traits.NeverOutside | Traits.Enemy) { Sheet3 = [82] },   // Floor Drop (Path)
        new(0x110, Traits.Overlord | Traits.Stays | Traits.NeverInside | Traits.NeverOutside | Traits.Enemy) { Sheet2 = [34] },   // 'Right Evil' Pirogusu spawner in Swamp (9C/9D is Pirogusu)
        new(0x111, Traits.Overlord | Traits.Stays | Traits.NeverInside | Traits.NeverOutside | Traits.Enemy) { Sheet2 = [34] },   // 'Left Evil' Pirogusu spawner in Swamp (9C/9D is Pirogusu)
        new(0x112, Traits.Overlord | Traits.Stays | Traits.NeverInside | Traits.NeverOutside | Traits.Enemy) { Sheet2 = [34] },   // 'Down Evil' Pirogusu spawner in Swamp (9C/9D is Pirogusu)
        new(0x113, Traits.Overlord | Traits.Stays | Traits.NeverInside | Traits.NeverOutside | Traits.Enemy) { Sheet2 = [34] },   // 'Up Evil' Pirogusu spawner in Swamp (9C/9D is Pirogusu)
        new(0x114, Traits.Overlord | Traits.Stays | Traits.Enemy) { Sheet3 = [82] },   // Flying Floor Tile Trap
        new(0x115, Traits.Overlord | Traits.Stays | Traits.Enemy) { Sheet2 = [37, 41] },   // Wizzrobe Spawner
        new(0x116, Traits.Overlord | Traits.Stays | Traits.NeverInside | Traits.NeverOutside | Traits.Enemy) { Sheet1 = [32] },   // Black spawn (Zoro) from bomb hole
        new(0x117, Traits.Overlord | Traits.Stays | Traits.NeverInside | Traits.NeverOutside | Traits.Enemy) { Sheet0 = [31] },   // 4 Skull Trap in PoD (Under pot)
        new(0x118, Traits.Overlord | Traits.Stays | Traits.NeverInside | Traits.NeverOutside | Traits.Enemy) { Sheet0 = [31] },   // Stalfos Spawn Trap
        new(0x119, Traits.Overlord | Traits.Stays | Traits.NeverInside | Traits.NeverOutside | Traits.Enemy),   // Armos Knights trigger
        new(0x11a, Traits.Overlord | Traits.Stays | Traits.NeverInside | Traits.NeverOutside | Traits.Enemy),   // Bomb drop (Bombs) trap
    ];

    /// <summary>The pictures some rooms want: which group (-1: any), its four sheets (-1: any), the rooms.</summary>
    public static readonly (int Group, int[] Sheets, int[] Rooms)[] Rooms =
    [
        (1, [70, 73, 28, 82], [228, 240]),
        (5, [75, 77, 74, 90], [243, 265, 270, 271, 272, 273, 282, 284, 290]),
        (-1, [75, -1, -1, -1], [255, 274, 287]),
        (-1, [-1, 77, -1, 21], [289]),
        (7, [75, 77, 57, 54], [8, 44, 276, 277]),
        (13, [81, -1, -1, -1], [85, 258, 260]),
        (14, [71, 73, 76, 80], [18, 261, 266]),
        (-1, [-1, -1, -1, 80], [264]),
        (15, [79, 77, 74, 80], [244, 245, 257, 259, 262, 280, 281]),
        (18, [85, 61, 66, 67], [32, 48]),
        (24, [85, 26, 66, 67], [13]),
        (34, [33, 65, 69, 51], [0]),
        (40, [14, -1, 74, 80], [225, 256, 293, 292, 294]),
        (-1, [14, 30, -1, -1], [291]),
        (23, [64, -1, -1, 63], []),
        (9, [-1, -1, -1, 29], [227]),
        (11, [-1, -1, -1, 61], []),
        (22, [-1, -1, -1, 49], []),
        (22, [-1, -1, 60, -1], []),
        (21, [-1, -1, 58, 62], []),
        (28, [-1, -1, 38, 82], [14, 126, 142, 158, 190]),
        (12, [-1, -1, 48, -1], []),
        (26, [-1, -1, 56, -1], []),
        (20, [-1, -1, 57, -1], []),
        (32, [-1, 44, 59, -1], []),
        (3, [93, -1, -1, -1], [81]),
        (42, [21, -1, -1, -1], [286]),
        (10, [47, -1, 46, -1], [92, 117, 185, 217]),
        (-1, [-1, -1, 34, -1], [54, 70, 102, 118]),
        (-1, [-1, 32, -1, -1], [62, 159]),
        (-1, [31, -1, -1, -1], [127]),
        (-1, [-1, -1, 35, -1], [57, 73, 86, 87, 104, 141]),
        (37, [31, -1, 39, 82], [36, 180, 181, 198, 199, 214]),
        (-1, [-1, -1, -1, 82], [23, 42, 68, 76, 86, 88, 89, 103, 104, 126, 139, 235, 251]),
        (-1, [-1, -1, -1, 83], [23, 42, 76, 89, 103, 104, 126, 139, 235, 251]),
        (-1, [-1, -1, -1, 82], [11, 19, 27, 30, 42, 43, 49, 61, 62, 91, 107, 119, 135, 139, 145, 146, 155, 157, 161, 171, 182, 191, 193, 196, 239]),
        (-1, [-1, -1, -1, 83], [11, 19, 27, 30, 42, 43, 49, 53, 62, 91, 107, 119, 135, 139, 145, 146, 155, 157, 161, 171, 182, 191, 193, 196, 239]),
        (-1, [-1, -1, -1, 82], [19, 35, 150, 165, 195, 197, 213]),
        (-1, [-1, -1, -1, 83], [19, 35, 150, 165, 197, 213]),
        (-1, [-1, -1, -1, 82], [26, 38, 43, 64, 74, 87, 107, 123]),
        (-1, [-1, -1, -1, 83], [38, 43, 64, 74, 87, 107, 123, 206]),
        (-1, [-1, -1, -1, 82], [2, 88, 100, 140, 267]),
        (-1, [-1, -1, -1, 82], [26, 61, 68, 86, 94, 124, 149, 195]),
        (-1, [-1, -1, -1, 83], [4, 63, 206]),
        (-1, [-1, -1, -1, 83], [53, 55, 118]),
        (-1, [-1, -1, 34, -1], [40]),
        (-1, [-1, -1, 37, -1], [151]),
    ];

    /// <summary>The same of the areas outside.</summary>
    public static readonly (int Group, int[] Sheets, int[] Areas)[] Areas =
    [
        (7, [-1, -1, 74, -1], [0x02]),
        (16, [-1, -1, 18, 16], [0x03, 0x93]),
        (7, [-1, -1, -1, 17], [0x0a, 0x9a]),
        (4, [-1, -1, -1, -1], [0x0f, 0x9f]),
        (3, [-1, -1, -1, 14], [0x14, 0xa4]),
        (1, [-1, -1, 76, 63], [0x1b, 0xab]),
        (6, [-1, -1, -1, -1], [0x22, 0x28, 0xb2, 0xb8]),
        (8, [-1, -1, 18, -1], [0x30, 0xc0]),
        (10, [-1, -1, -1, -1], [0x3a, 0xca]),
        (22, [-1, -1, 24, -1], [0x4f, 0xdf]),
        (21, [21, -1, -1, 21], [0x62, 0xf2]),
        (27, [-1, 42, -1, -1], [0x68, 0xf8]),
        (13, [-1, -1, 76, -1], [0x16, 0xa6]),
        (29, [-1, 77, -1, 21], [0x69, 0xf9]),
        (15, [-1, -1, 78, -1], [0x2a, 0xba]),
        (17, [-1, -1, -1, 76], [0x6a, 0xfa]),
        (12, [-1, -1, 55, 54], [0x80, 0x110]),
        (14, [-1, -1, 12, 68], [0x81, 0x111]),
        (26, [15, -1, -1, -1], [0x92]),
        (23, [-1, -1, -1, 25], [0x5e, 0xee]),
    ];

    /// <summary>The rooms left as they are.</summary>
    public static readonly int[] RoomsKept =
        [0, 1, 3, 13, 20, 32, 48, 127];
    /// <summary>The rooms whose doors open once all in it are beaten.</summary>
    public static readonly int[] Shutters =
        [184, 11, 27, 75, 36, 182, 40, 46, 62, 110, 49, 135, 68, 69, 83, 117, 133, 93, 107, 109, 123, 125, 141, 165, 113, 168, 216, 176, 224, 178, 210, 239, 268, 291];
    /// <summary>The rooms of water.</summary>
    public static readonly int[] Waters =
        [22, 40, 52, 54, 56, 70, 102];
    /// <summary>The areas left as they are.</summary>
    public static readonly int[] AreasKept =
        [1, 4, 6, 8, 9, 11, 12, 13, 14, 25, 28, 31, 32, 33, 35, 36, 38, 39, 49, 54, 56, 57, 61, 62, 65, 68, 70, 72, 73, 75, 76, 77, 78, 89, 92, 95, 96, 97, 99, 100, 102, 103, 113,
        118, 120, 121, 125, 126, 42, 106, 130, 131, 132, 133, 134, 135, 136, 137, 138, 139, 140, 141, 142, 143, 186, 250, 145, 148, 150, 152, 153, 155, 156, 158, 169, 172, 175,
        176, 177, 179, 180, 182, 183, 193, 198, 200, 274, 275, 276, 277, 278, 279, 281, 288];

    /// <summary>The bosses: where the list of what is in their room is, the pictures, the kind, that list where it has to be written again.</summary>
    public static readonly Dictionary<string, (int List, int Group, int Kind, byte[] All)> Bosses = new()
    {
        ["Armos"] = (0xe887, 9, 0x53, [0x05, 0x04, 0x53, 0x05, 0x07, 0x53, 0x05, 0x0a, 0x53, 0x08, 0x0a, 0x53, 0x08, 0x07, 0x53, 0x08, 0x04, 0x53, 0x08, 0xe7, 0x19]),
        ["Lanmola"] = (0xdccb, 11, 0x54, [0x07, 0x06, 0x54, 0x07, 0x09, 0x54, 0x09, 0x07, 0x54]),
        ["Moldorm"] = (0xd9c3, 12, 0x09, [0x09, 0x09, 0x09]),
        ["Helmasaur"] = (0xe049, 21, 0x92, [0x06, 0x07, 0x92]),
        ["Arrghus"] = (0xd997, 20, 0x8c, [0x07, 0x07, 0x8c, 0x07, 0x07, 0x8d, 0x07, 0x07, 0x8d, 0x07, 0x07, 0x8d, 0x07, 0x07, 0x8d, 0x07, 0x07, 0x8d, 0x07, 0x07, 0x8d, 0x07, 0x07, 0x8d, 0x07, 0x07, 0x8d, 0x07, 0x07, 0x8d, 0x07, 0x07, 0x8d, 0x07, 0x07, 0x8d, 0x07, 0x07, 0x8d, 0x07, 0x07, 0x8d]),
        ["Mothula"] = (0xdc31, 26, 0x88, [0x06, 0x08, 0x88]),
        ["Blind"] = (0xe654, 32, 0xce, [0x05, 0x09, 0xce]),
        ["Kholdstare"] = (0xea01, 22, 0xa2, [0x05, 0x07, 0xa3, 0x05, 0x07, 0xa4, 0x05, 0x07, 0xa2]),
        ["Vitreous"] = (0xe457, 22, 0xbd, [0x05, 0x07, 0xbd]),
        ["Trinexx"] = (0xe5ba, 23, 0xcb, [0x05, 0x07, 0xcb, 0x05, 0x07, 0xcc, 0x05, 0x07, 0xcd]),
    };

    /// <summary>The bosses' rooms, in the order they are written: where the room's list is said, where a shell is put, whether the room's second layer goes, what else is there.</summary>
    public static readonly (string Dungeon, int Room, int Said, int X, int Y, bool Clear, byte[] More)[] Lairs =
    [
        ("EasternPalace", 200, 0x4d7be, 0x2b, 0x28, false, []),
        ("DesertPalace", 51, 0x4d694, 0x0b, 0x28, false, []),
        ("TowerOfHera", 7, 0x4d63c, 0x18, 0x16, false, []),
        ("PalaceOfDarkness", 90, 0x4d6e2, 0x2b, 0x28, false, []),
        ("SwampPalace", 6, 0x4d63a, 0x0b, 0x28, false, []),
        ("SkullWoods", 41, 0x4d680, 0x2b, 0x28, false, []),
        ("ThievesTown", 172, 0x4d786, 0x2b, 0x28, true, []),
        ("IcePalace", 222, 0x4d7ea, 0x2b, 0x08, true, []),
        ("MiseryMire", 144, 0x4d74e, 0x0b, 0x28, true, []),
        ("TurtleRock", 164, 0x4d776, 0x0b, 0x28, true, []),
        ("GanonsTower1", 28, 0x4d666, 0x2b, 0x28, false, [0x07, 0x07, 0xe3, 0x07, 0x08, 0xe3, 0x08, 0x07, 0xe3, 0x08, 0x08, 0xe3]),
        ("GanonsTower2", 108, 0x4d706, 0x0b, 0x28, false, [0x18, 0x17, 0xd1, 0x1c, 0x03, 0xc5]),
        ("GanonsTower3", 77, 0x4d6c8, 0x18, 0x16, false, []),
    ];

    /// <summary>The pots of each room (what may be in one: 1 the key only, 2 the switch only, 3 nothing else than its hole) and what is hidden there.</summary>
    public static readonly (int Room, (byte X, byte Y, byte For)[] Pots, byte[] Hidden)[] Pots =
    [
        (4, [(0xa2,0x19,0), (0x98,0x19,0), (0x98,0x16,0), (0xa2,0x16,0), (0xf0,0x13,0), (0xcc,0x13,0)], [0x0a, 0x0a]),
        (9, [(0x0c,0x04,0), (0x30,0x04,0), (0x0c,0x0c,0)], [0x01, 0x0b, 0x88]),
        (10, [(0xcc,0x0b,0), (0x9c,0x11,0), (0x60,0x08,0), (0x64,0x07,0), (0xa0,0x11,0), (0x68,0x08,0), (0x64,0x09,0)], [0x0b, 0x0b, 0x88]),
        (17, [(0x98,0x13,0), (0x98,0x0f,0), (0x90,0x0f,0), (0x0a,0x0f,0), (0x90,0x13,0), (0xa0,0x13,0)], [0x0b, 0x0b, 0x0b, 0x0b]),
        (21, [(0x60,0x04,0), (0x64,0x04,0), (0x68,0x04,0), (0x6c,0x04,0), (0x70,0x04,0), (0x0c,0x06,0), (0x10,0x06,0), (0x14,0x06,0), (0x46,0x0b,0)], [0x01, 0x07, 0x09, 0x09,
            0x0a, 0x0b, 0x0c, 0x0c, 0x0d]),
        (22, [(0xbc,0x03,0), (0xc0,0x03,0), (0xbc,0x04,0), (0xc0,0x04,0), (0xbc,0x05,0), (0xc0,0x05,0), (0xbc,0x06,0), (0xc0,0x06,0), (0xf0,0x13,0)], [0x08, 0x09, 0x09, 0x0a,
            0x0a, 0x0b, 0x0b, 0x0c, 0x0c]),
        (26, [(0xe8,0x13,0), (0xd4,0x13,0), (0x1c,0x05,0), (0x20,0x05,0), (0x1c,0x1b,0), (0x20,0x1b,0)], [0x0a, 0x0a, 0x0a, 0x0a]),
        (33, [(0x64,0x1c,0), (0xa8,0x18,0), (0x30,0x1c,0), (0x52,0x1c,0), (0xa0,0x14,0), (0x68,0x1c,0)], [0x0b, 0x0c, 0x0c]),
        (35, [(0x56,0x1a,0), (0x5a,0x1a,0), (0x5e,0x1a,0), (0x62,0x1a,0), (0x66,0x1a,0)], [0x01, 0x0a, 0x0b]),
        (36, [(0x0c,0x04,0), (0x30,0x04,0), (0x0c,0x0c,0), (0x30,0x0c,0)], [0x01, 0x0b, 0x0c, 0x07]),
        (38, [(0x1c,0x04,0), (0x0c,0x08,0), (0x96,0x13,2), (0x16,0x1a,2), (0xdc,0x1a,0)], [0x07, 0x09, 0x0a, 0x0c, 0x88]),
        (39, [(0xd6,0x13,0), (0xd6,0x14,0), (0xa6,0x14,0), (0xd6,0x15,0), (0x28,0x1c,0), (0x2c,0x1c,0), (0x50,0x1c,0), (0x54,0x1c,0), (0x66,0x11,0), (0x62,0x11,0), (0x6a,0x11,0),
            (0xa6,0x15,0), (0xa6,0x13,0), (0x5c,0x0c,0), (0xa0,0x0c,0)], [0x01, 0x01, 0x0a, 0x0b, 0x07, 0x07]),
        (43, [(0x10,0x05,2), (0x2c,0x05,2), (0x10,0x06,2), (0x2c,0x06,2), (0x10,0x07,2), (0x2c,0x07,2), (0x92,0x15,0), (0xaa,0x15,0), (0x92,0x16,0), (0xaa,0x16,0)], [0x09, 0x09,
            0x0a, 0x0a, 0x0a, 0x0a, 0x0b, 0x0b, 0x0b, 0x88]),
        (47, [(0x1c,0x07,0), (0x20,0x07,0), (0x1c,0x09,0), (0x20,0x09,0), (0xac,0x13,0), (0xb4,0x13,0), (0x68,0x1b,0), (0x68,0x1c,0)], [0x07, 0x07, 0x07, 0x07, 0x0b, 0x0b, 0x0b,
            0x0b]),
        (53, [(0x3c,0x06,1), (0x14,0x08,0), (0x18,0x08,0), (0x1c,0x08,0), (0x20,0x08,0), (0x24,0x08,0), (0x30,0x14,0), (0x4c,0x17,1), (0x58,0x17,1), (0x64,0x1b,1), (0xf2,0x1c,1),
            (0xf0,0x16,1), (0x4c,0x1c,1)], [0x07, 0x07, 0x07, 0x07, 0x07, 0x08, 0x0b]),
        (54, [(0x6c,0x04,0), (0x70,0x04,0), (0x0a,0x10,0), (0x72,0x10,0)], [0x08, 0x0a, 0x0b]),
        (55, [(0x30,0x14,0), (0x3c,0x06,0)], [0x08]),
        (56, [(0xa4,0x0c,0), (0xa4,0x0d,0), (0xa4,0x12,0), (0xa4,0x13,0)], [0x08, 0x07, 0x0a, 0x0a]),
        (57, [(0x0c,0x14,0), (0x64,0x16,0), (0x64,0x1a,0), (0x30,0x1c,0)], [0x09, 0x09, 0x0b, 0x0c]),
        (60, [(0x18,0x08,0), (0x40,0x0c,0), (0x14,0x0e,0), (0x44,0x12,0), (0x60,0x13,0), (0x40,0x14,0), (0x40,0x1a,0)], [0x01, 0x07, 0x07, 0x07, 0x07, 0x0b, 0x0c]),
        (61, [(0x4c,0x0c,0), (0x70,0x0c,0), (0x18,0x16,0), (0x28,0x16,0), (0x20,0x18,0), (0x14,0x1a,0), (0x24,0x1a,0)], [0x09, 0x07, 0x0a, 0x0a, 0x0b, 0x0b, 0x0d]),
        (62, [(0x60,0x06,0), (0x64,0x06,0), (0x58,0x0a,0), (0x5c,0x0a,0)], [0x0a, 0x0b, 0x0c, 0x0c]),
        (63, [(0x0c,0x19,0), (0x14,0x19,0), (0x0c,0x1a,0), (0x14,0x1a,0), (0x0c,0x1b,0), (0x14,0x1b,0), (0x1c,0x17,0)], [0x01, 0x01, 0x08, 0x0a, 0x0a, 0x0b, 0x88]),
        (65, [(0x64,0x0a,0), (0x34,0x0f,0), (0x34,0x10,0), (0x94,0x16,0)], [0x01, 0x0b, 0x0c, 0x0c]),
        (67, [(0x70,0x1c,1), (0x4c,0x1c,1), (0x4c,0x14,1), (0x42,0x04,0), (0x4e,0x04,0), (0x42,0x09,0), (0x4e,0x09,0), (0x70,0x14,1)], [0x08, 0x09, 0x0b, 0x0b, 0x0c]),
        (69, [(0x0c,0x04,0), (0x6c,0x0b,0), (0x30,0x0c,0), (0xdc,0x10,0), (0xec,0x10,0)], [0x09, 0x09, 0x0b, 0x0b, 0x0c]),
        (73, [(0x9c,0x1b,0), (0xac,0x18,0), (0xac,0x17,0), (0x90,0x14,0), (0x68,0x0f,0), (0x68,0x10,0), (0x90,0x13,0), (0xac,0x14,0), (0x90,0x1b,0), (0xac,0x1c,0), (0xa0,0x1b,0)],
            [0x0b, 0x0b, 0x0c, 0x0c, 0x0c, 0x0c]),
        (78, [(0x30,0x0a,2), (0x8c,0x0b,2), (0x1c,0x0c,2), (0x70,0x0c,0)], [0x88, 0x0b, 0x0c]),
        (83, [(0x5c,0x0b,0), (0x60,0x0b,0), (0x64,0x0b,0), (0x68,0x0b,0)], [0x08, 0x0b, 0x0b, 0x0c]),
        (84, [(0xba,0x19,0), (0xba,0x1a,0), (0xba,0x1b,0), (0xba,0x1c,0)], [0x07, 0x0b, 0x0b, 0x0b]),
        (86, [(0x64,0x06,1), (0x60,0x0a,1), (0x5c,0x0a,1), (0x30,0x14,1), (0x14,0x06,0), (0x28,0x06,0), (0x18,0x07,0), (0x24,0x07,0), (0x0c,0x08,0), (0x30,0x08,0), (0x18,0x09,0),
            (0x24,0x09,0), (0x14,0x0a,0), (0x28,0x0a,0), (0x0c,0x14,1)], [0x07, 0x07, 0x0b, 0x0b, 0x08, 0x0c, 0x0c, 0x0c, 0x0c, 0x0c, 0x0c]),
        (87, [(0x5c,0x07,0), (0x0c,0x14,2), (0x5c,0x17,0), (0x64,0x17,0), (0x54,0x19,0), (0x4c,0x1b,0), (0x30,0x14,2), (0x1e,0x16,2)], [0x07, 0x0a, 0x0b, 0x0c, 0x0c, 0x0c, 0x0d,
            0x88]),
        (88, [(0x60,0x09,0), (0x5c,0x08,0), (0x6c,0x08,0), (0x6c,0x06,0), (0x68,0x05,0), (0x5c,0x06,0), (0x0c,0x0c,0), (0x10,0x07,0), (0x60,0x05,0), (0x64,0x05,0), (0x0c,0x07,0),
            (0x5c,0x07,0), (0x6c,0x07,0), (0x10,0x08,0), (0x64,0x09,0), (0x68,0x09,0)], [0x0a, 0x0a, 0x0b, 0x0b, 0x0c, 0x0c, 0x0c, 0x0c]),
        (91, [(0xda,0x25,0), (0xde,0x25,0), (0xe2,0x25,0)], [0x88]),
        (92, [(0xe4,0x19,0), (0x68,0x18,0), (0xe4,0x16,0), (0xd8,0x19,0), (0x54,0x18,0), (0xd8,0x16,0), (0x5e,0x16,0), (0x5e,0x1a,0)], [0x0a, 0x0d]),
        (93, [(0x10,0x05,0), (0x2c,0x05,0), (0x10,0x0b,0), (0x2c,0x0b,0), (0x0c,0x14,0), (0x30,0x14,0), (0x0c,0x1c,0), (0x30,0x1c,0)], [0x01, 0x07, 0x09, 0x09, 0x0a, 0x0a, 0x0a,
            0x0c]),
        (94, [(0x5c,0x04,0), (0x60,0x04,0), (0x4c,0x08,0), (0x70,0x08,0)], [0x0b, 0x0b, 0x0c, 0x0c]),
        (99, [(0x30,0x04,0), (0x0c,0x04,0), (0x0c,0x08,0), (0x30,0x0c,0), (0x30,0x08,0), (0x0c,0x0c,0)], [0x08, 0x0b]),
        (100, [(0x0c,0x16,0), (0x10,0x16,0), (0x14,0x16,0), (0x24,0x1c,0), (0x28,0x1c,0), (0x2c,0x1c,0), (0x30,0x1c,0)], [0x0a, 0x0a, 0x0a, 0x0a, 0x0c, 0x0c, 0x88]),
        (102, [(0x30,0x25,0), (0x34,0x25,0), (0x38,0x25,0), (0x54,0x05,0), (0x68,0x05,0), (0x30,0x26,0), (0x34,0x26,0), (0x38,0x26,0), (0x54,0x06,0), (0x68,0x06,0)], [0x07, 0x07,
            0x09, 0x09, 0x09, 0x0a, 0x0a, 0x0a, 0x0b, 0x0b]),
        (103, [(0x16,0x1a,0), (0x12,0x16,0), (0x5c,0x09,0), (0x54,0x1c,0), (0x0c,0x07,0), (0x30,0x07,0), (0x60,0x13,0), (0x4a,0x14,0), (0x12,0x17,0), (0x12,0x1a,0),
            (0x68,0x1c,0)], [0x09, 0x0b, 0x0b, 0x0b, 0x0c, 0x0c, 0x0c]),
        (104, [(0x54,0x0e,0), (0x54,0x0d,0), (0x58,0x0c,0), (0x58,0x06,0), (0x58,0x05,0), (0x58,0x04,0), (0x40,0x11,0), (0x40,0x0f,0), (0x40,0x07,0), (0x58,0x07,0), (0x40,0x10,0),
            (0x40,0x18,0), (0x40,0x19,0)], [0x0b, 0x0b, 0x0b, 0x0c, 0x0c]),
        (115, [(0x9a,0x15,0), (0x9e,0x15,0), (0x14,0x17,0), (0x24,0x17,0), (0x90,0x18,0), (0xa8,0x18,0), (0x14,0x1a,0), (0x24,0x1a,0), (0x9a,0x1b,0), (0x9e,0x1b,0)], [0x01, 0x01,
            0x0b, 0x0b, 0x07, 0x07, 0x09, 0x09, 0x0c, 0x88]),
        (116, [(0x1e,0x05,0), (0x3e,0x05,0), (0x5e,0x05,0), (0x0e,0x0b,0), (0x2e,0x0b,0), (0x4e,0x0b,0), (0x6e,0x0b,0)], [0x09, 0x09, 0x0b, 0x0b, 0x0c, 0x0c, 0x88]),
        (117, [(0x94,0x16,0), (0xa0,0x16,0), (0xac,0x16,0)], [0x09, 0x0b, 0x0c]),
        (123, [(0x30,0x0a,0), (0x58,0x0a,0), (0x4c,0x07,0), (0x3c,0x04,0), (0x40,0x04,0)], [0x0b, 0x08]),
        (124, [(0x24,0x15,0), (0x18,0x0b,0), (0x1c,0x04,0), (0x20,0x04,0)], [0x0b, 0x0b]),
        (125, [(0x2c,0x0c,0), (0x2c,0x06,0), (0x70,0x06,0), (0x6c,0x14,0), (0x72,0x14,0), (0x4c,0x1c,0)], [0x09, 0x0a, 0x0a, 0x0b]),
        (126, [(0x56,0x0f,0), (0x52,0x1a,0), (0x64,0x1a,0), (0x68,0x1a,0)], [0x0b, 0x0c, 0x88]),
        (130, [(0x32,0x05,0), (0x32,0x0a,0), (0x4c,0x32,0)], [0x0b]),
        (131, [(0x4c,0x04,0), (0x50,0x04,0), (0x4c,0x1c,0), (0x50,0x1c,0)], [0x01, 0x07, 0x09, 0x09]),
        (132, [(0x40,0x11,0), (0x3c,0x11,0), (0x50,0x0e,0), (0x2c,0x0e,0), (0x64,0x06,0), (0x18,0x06,0), (0x18,0x07,0), (0x64,0x07,0)], [0x09, 0x09]),
        (135, [(0x0c,0x0b,0), (0x4c,0x14,0), (0x70,0x14,0), (0x10,0x0c,0), (0x28,0x0c,0), (0x20,0x0c,0), (0x18,0x0c,0), (0x10,0x0b,0)], [0x0c, 0x0d]),
        (139, [(0x4c,0x14,0), (0x4c,0x0c,1), (0x20,0x17,1), (0x1c,0x17,1), (0x70,0x0c,1), (0x20,0x09,1), (0x4c,0x1c,0)], [0x08, 0x0b, 0x0c]),
        (140, [(0x4c,0x0c,2), (0x70,0x0c,2), (0x4c,0x14,0), (0x5c,0x14,0), (0x64,0x15,0), (0x68,0x1a,0), (0x58,0x1b,0)], [0x09, 0x0a, 0x0a, 0x0a, 0x0a, 0x0c, 0x88]),
        (145, [(0x54,0x04,0), (0x68,0x04,0)], [0x0b, 0x0c]),
        (150, [(0x0e,0x12,0), (0x20,0x05,0), (0x20,0x11,0), (0x20,0x18,0), (0x4c,0x15,0), (0x70,0x15,0), (0x0e,0x18,0)], [0x0b, 0x0c, 0x0c, 0x0d]),
        (155, [(0x30,0x04,0), (0x30,0x0c,0)], [0x08, 0x0c]),
        (157, [(0x20,0x07,0), (0x28,0x09,0), (0x4c,0x04,0), (0x54,0x04,0)], [0x0a, 0x0c]),
        (159, [(0x8a,0x14,0), (0x8a,0x13,0), (0xb2,0x13,0), (0x28,0x15,0), (0x8a,0x15,0), (0x14,0x1b,0), (0x8a,0x1b,0), (0xb2,0x1c,0), (0xb2,0x15,0), (0xb2,0x14,0), (0x28,0x1b,0),
            (0xb2,0x1b,0), (0xb2,0x1a,0), (0x8a,0x1c,0), (0x8a,0x1a,0), (0x14,0x15,0)], [0x08, 0x0b, 0x0b, 0x0b, 0x0b, 0x0b, 0x88]),
        (161, [(0x60,0x1b,0), (0x5c,0x15,0), (0x96,0x06,0), (0x64,0x0b,0), (0x68,0x0c,0), (0x6c,0x0d,0), (0x70,0x0e,0), (0x60,0x17,0), (0x4c,0x1c,0), (0x70,0x1c,0)], [0x08, 0x0b,
            0x0b, 0x0b, 0x0c, 0x0c]),
        (168, [(0x8a,0x1c,0), (0xb2,0x1c,0), (0xb2,0x13,0), (0x8a,0x13,0), (0x1e,0x18,0)], [0x01, 0x0b]),
        (169, [(0x0c,0x13,0), (0x70,0x13,0), (0x90,0x2b,0), (0xec,0x2b,0), (0x90,0x2c,0), (0xec,0x2c,0), (0x10,0x14,0), (0x6c,0x14,0)], [0x0b, 0x0b, 0x0b, 0x09, 0x09, 0x09]),
        (170, [(0xd4,0x0a,2), (0xe8,0x0a,2), (0xe8,0x05,2), (0xd4,0x05,2), (0x5e,0x08,2), (0x6c,0x37,0), (0x6c,0x38,0), (0x6c,0x39,0)], [0x0b, 0x0b, 0x0b, 0x0b, 0x88]),
        (176, [(0x14,0x1b,0), (0x18,0x18,0), (0x2c,0x19,0), (0x14,0x15,0), (0x1c,0x15,0), (0x20,0x15,0), (0x28,0x15,0), (0x10,0x17,0), (0x2c,0x17,0), (0x24,0x18,0), (0x10,0x19,0),
            (0x1c,0x1b,0), (0x28,0x1b,0), (0x20,0x1b,0)], [0x01, 0x01, 0x07, 0x07, 0x09, 0x09, 0x0a, 0x0a, 0x0b, 0x0b]),
        (179, [(0x0c,0x14,0), (0x30,0x14,0), (0x30,0x1c,0)], [0x08, 0x0c, 0x88]),
        (180, [(0x2c,0x1c,0), (0x30,0x1c,0)], [0x0b, 0x0d]),
        (181, [(0x70,0x04,0), (0x70,0x0f,0), (0x4c,0x10,0), (0x70,0x10,0), (0x70,0x11,0), (0x70,0x1c,0)], [0x07, 0x0a, 0x0b, 0x0b, 0x0d, 0x88]),
        (184, [(0x60,0x0d,0), (0x58,0x10,0), (0x68,0x10,0)], [0x0b, 0x0b, 0x88]),
        (185, [(0x5c,0x12,0), (0x60,0x12,0), (0x68,0x12,0), (0x6c,0x12,0)], [0x01, 0x01, 0x07, 0x07]),
        (186, [(0x64,0x08,0), (0x58,0x08,0), (0x5e,0x04,0), (0x4c,0x06,0), (0x70,0x06,0), (0x4c,0x0a,0), (0x70,0x0a,0), (0x5e,0x0c,0)], [0x01, 0x01, 0x08, 0x0b, 0x0b, 0x0c]),
        (188, [(0x8a,0x03,2), (0xb2,0x03,2), (0x56,0x04,1), (0x66,0x04,1), (0x8a,0x0c,2), (0xb2,0x0c,2), (0x30,0x14,0), (0x1c,0x15,0), (0x20,0x15,0), (0x1c,0x1b,0), (0x20,0x1b,0),
            (0x0c,0x1c,0), (0x30,0x1c,0)], [0x07, 0x07, 0x07, 0x07, 0x08, 0x0a, 0x0a, 0x0a, 0x0a, 0x0a, 0x0b, 0x0b, 0x88]),
        (191, [(0x28,0x14,0), (0x2c,0x14,0), (0x30,0x14,0), (0x28,0x1c,0), (0x2c,0x1c,0), (0x30,0x1c,0)], [0x09, 0x0a, 0x0b, 0x0c, 0x0c, 0x0c]),
        (192, [(0x30,0x0a,0), (0x0c,0x0e,0), (0x0c,0x1a,0), (0x1c,0x1b,0)], [0x01, 0x07, 0x0a, 0x0b]),
        (194, [(0xb4,0x07,0), (0x64,0x2e,0), (0x44,0x30,0), (0x40,0x34,0)], [0x01, 0x09, 0x0c, 0x88]),
        (196, [(0x54,0x09,0), (0x18,0x0e,0), (0x38,0x11,0), (0x54,0x11,0), (0x0c,0x15,0), (0x4c,0x17,0), (0x30,0x19,0), (0x0c,0x1a,0)], [0x01, 0x09, 0x0c, 0x07, 0x0a, 0x0a, 0x0b,
            0x0b]),
        (199, [(0x0c,0x0a,0), (0x0c,0x0b,0), (0x0c,0x16,0), (0x0c,0x1c,0)], [0x09, 0x0c, 0x0b, 0x0d]),
        (201, [(0x1e,0x16,0), (0x5e,0x16,0), (0x3c,0x16,0)], [0x01, 0x01, 0x88]),
        (203, [(0x58,0x10,0), (0x58,0x1c,0)], [0x07, 0x0b]),
        (204, [(0x24,0x04,0), (0x70,0x04,0), (0x24,0x1c,0), (0x70,0x1c,0)], [0x07, 0x0b, 0x07, 0x0a]),
        (206, [(0x4c,0x08,0), (0x50,0x08,0), (0x6c,0x0c,0), (0x70,0x0c,0), (0xcc,0x0b,3)], [0x09, 0x0c, 0x0c, 0x0a, 0x80]),
        (208, [(0x9e,0x05,0), (0x8c,0x0b,0), (0x2a,0x0d,0), (0x30,0x10,0), (0xb0,0x14,0), (0x92,0x17,0), (0x0c,0x1c,0)], [0x01, 0x01, 0x07, 0x0b, 0x0b, 0x0c, 0x0c]),
        (209, [(0x4c,0x0c,0), (0x30,0x04,0), (0x4c,0x04,0), (0x70,0x04,0), (0xa8,0x07,0), (0x70,0x0c,0)], [0x09, 0x01, 0x01, 0x01, 0x0d]),
        (214, [(0x5c,0x16,0), (0x60,0x16,0)], [0x0a, 0x0d]),
        (216, [(0xca,0x08,0), (0xf2,0x08,0), (0xca,0x0a,0), (0xf2,0x0a,0), (0xca,0x0c,0), (0xf2,0x0c,0), (0x5c,0x18,0), (0x60,0x18,0)], [0x09, 0x09, 0x09, 0x09, 0x09, 0x0b, 0x0b,
            0x0b]),
        (218, [(0x18,0x17,0), (0x24,0x17,0), (0x18,0x19,0), (0x24,0x19,0)], [0x09, 0x09, 0x0b, 0x88]),
        (219, [(0x0c,0x04,0), (0x3e,0x13,0), (0x70,0x04,0), (0x58,0x10,0)], [0x07, 0x0b]),
        (220, [(0x38,0x04,0), (0x70,0x04,0), (0x44,0x10,0), (0x0c,0x1c,0)], [0x07, 0x09, 0x0a, 0x0b]),
        (235, [(0xce,0x08,0), (0xd2,0x08,0), (0x58,0x0e,0), (0x5c,0x0e,0), (0x60,0x0e,0)], [0x07, 0x07, 0x0b, 0x0c, 0x0c]),
    ];

    /// <summary>The figures the flying tiles may make: how fast, then each tile's place.</summary>
    public static readonly (byte Speed, byte[] At)[] Tiles =
    [
        (0xe0, [4,1, 6,2, 2,3, 4,3, 3,4, 4,5, 5,6, 3,7, 1,4, 2,5, 5,1, 6,3, 2,2, 7,4, 5,4, 4,4, 6,5, 3,6, 5,7, 3,1, 3,5, 5,5]),
        (0xe0, [3,3, 5,7, 6,4, 2,6, 5,3, 3,7, 6,6, 2,4, 7,2, 2,5, 4,7, 5,1, 4,2, 6,5, 6,1, 4,3, 8,2]),
        (0xe0, [6,7, 8,6, 5,5, 5,3, 8,2, 3,6, 4,8, 7,8, 8,4, 6,2, 2,7, 3,8, 4,5, 5,4, 7,2, 8,7, 8,8, 8,3, 5,8, 2,8, 5,2, 8,5]),
        (0xe0, [2,2, 7,6, 7,2, 2,6, 3,3, 6,7, 6,3, 3,7, 2,3, 5,6, 7,3, 4,6, 2,5, 6,6, 7,5, 3,6, 4,5, 5,7, 5,5, 4,7, 3,2, 6,2]),
        (0xe0, [1,2, 3,3, 4,1, 3,5, 5,8, 6,7, 5,2, 7,2, 1,3, 2,7, 5,5, 5,3, 3,2, 4,3, 7,3, 2,3, 4,2, 3,8, 4,8, 6,3]),
        (0xe0, [3,7, 4,5, 5,4, 5,6, 3,3, 2,2, 3,2, 7,3, 6,7, 4,6, 6,3, 7,2, 2,3, 4,4, 3,6, 6,2, 6,6, 5,5]),
        (0xe0, [6,2, 5,1, 4,1, 3,1, 2,2, 2,6, 3,7, 4,7, 5,7, 6,6, 2,3, 6,5, 3,4, 5,4, 4,4, 4,0, 4,2, 4,3, 4,5, 4,6, 4,8]),
        (0xe0, [2,1, 6,3, 6,5, 4,6, 2,2, 6,6, 2,3, 3,5, 3,2, 3,3, 6,2, 5,5, 1,2, 3,6, 7,5, 7,1, 4,5, 8,2, 5,6, 2,5, 7,3, 7,2]),
        (0xe0, [3,1, 5,2, 4,7, 2,5, 7,1, 7,5, 8,4, 1,2, 2,1, 1,4, 5,7, 6,1, 6,6, 4,2, 8,3, 1,3, 3,6, 8,2]),
        (0xe0, [8,3, 2,3, 5,7, 2,4, 8,4, 4,6, 6,6, 8,2, 2,2, 5,2, 7,1, 3,1, 3,5, 6,1, 7,5, 4,1]),
        (0xe0, [5,8, 4,8, 3,8, 2,8, 1,7, 5,6, 4,6, 3,6, 2,6, 1,5, 7,7, 8,6, 7,5, 3,4, 3,3, 2,2, 3,1, 5,4, 5,3, 6,2]),
        (0xe0, [1,5, 3,4, 5,3, 7,3, 3,2, 7,5, 6,4, 2,6, 5,6, 5,5, 8,2, 3,5, 8,6, 5,2, 3,3, 5,4]),
        (0xe0, [3,1, 6,4, 7,6, 8,3, 1,4, 3,7, 3,4, 2,2, 5,2, 6,1, 6,5, 6,7, 2,6, 7,2, 8,5, 1,3, 1,5, 4,2, 3,5, 4,6, 8,4, 5,6]),
        (0xe0, [3,4, 2,3, 6,2, 6,4, 2,2, 5,2, 6,3, 2,4, 7,2, 3,6, 4,8, 8,7, 7,6, 7,8, 5,6, 7,7, 4,6, 4,7, 8,6]),
        (0xe0, [3,7, 4,7, 5,7, 3,4, 4,4, 5,4, 3,1, 4,1, 5,1, 2,2, 6,6, 6,2, 2,6, 1,3, 7,5, 7,3, 1,5, 1,4, 6,5, 7,4, 2,5]),
        (0xe0, [2,7, 7,7, 1,3, 3,1, 8,3, 1,6, 4,5, 5,3, 1,4, 6,1, 6,4, 8,6, 3,4, 7,5, 4,1, 5,5, 2,2, 2,5, 7,2, 5,1, 4,3, 8,4]),
        (0xe0, [5,1, 6,0, 7,2, 5,4, 4,4, 4,1, 3,5, 5,6, 3,2, 6,6, 7,5, 6,1, 4,8, 3,3, 5,7, 3,8, 2,7, 6,4, 4,0, 3,6, 7,3, 4,6]),
        (0xe0, [1,3, 2,5, 3,6, 5,5, 7,5, 7,2, 5,3, 3,2, 2,4, 1,5, 5,4, 6,2, 7,4, 8,1, 8,4, 4,2, 9,2, 2,3, 4,6, 9,3, 7,3, 6,6]),
        (0xe0, [1,5, 4,4, 3,4, 6,2, 8,4, 1,2, 8,5, 7,5, 1,3, 6,5, 6,4, 1,4, 4,5, 4,2, 2,3, 7,2, 8,2, 8,3, 4,3, 6,3]),
        (0xe0, [7,3, 7,4, 3,3, 3,4, 5,5, 5,6, 5,7, 4,6, 4,7, 6,7, 6,6, 8,6, 8,7, 8,8, 2,8, 2,7, 2,6, 2,1, 3,1, 7,1, 8,1, 5,8]),
        (0xe0, [2,1, 3,1, 6,2, 7,2, 6,3, 3,2, 3,3, 3,5, 4,5, 5,5, 2,6, 2,7, 1,7, 2,8, 1,8, 3,7, 4,7, 3,8]),
        (0xe0, [3,1, 5,3, 4,4, 4,6, 5,7, 6,8, 4,8, 6,6, 3,3, 5,1, 4,5, 3,2, 4,7, 4,1, 5,8, 5,2, 3,4, 5,6, 5,4]),
        (0xe0, [3,1, 4,2, 5,3, 4,4, 4,6, 5,7, 6,8, 4,8, 6,6, 3,3, 5,1, 4,5, 3,2, 4,3, 5,4, 5,6, 4,7, 5,8, 3,4, 5,2, 4,1]),
        (0xe0, [1,4, 1,5, 1,6, 1,7, 2,7, 3,7, 4,7, 5,6, 6,5, 7,4, 7,3, 7,2, 7,1, 6,1, 5,1, 4,1, 3,2, 2,3, 3,5, 4,4, 5,3]),
        (0xe0, [2,2, 7,2, 2,3, 7,3, 1,7, 8,7, 3,2, 6,2, 2,6, 7,6, 3,3, 6,3, 2,7, 7,7, 4,5, 5,7, 5,5, 4,7, 4,6, 5,6, 2,5, 7,5]),
        (0xe0, [2,7, 7,4, 6,1, 3,7, 2,4, 5,6, 4,2, 5,4, 3,6, 7,1, 3,3, 6,4, 4,6, 4,3, 6,2, 3,4, 6,5, 5,2, 4,5, 4,4, 5,3, 5,5]),
        (0xe0, [4,1, 2,3, 3,5, 5,6, 7,6, 7,3, 2,8, 3,2, 1,7, 1,4, 6,2, 8,5, 7,8, 4,6, 8,7, 5,1, 2,6, 8,4, 1,5, 6,5]),
        (0xe0, [1,8, 8,1, 8,2, 1,4, 7,1, 5,8, 7,3, 2,4, 6,2, 5,7, 6,4, 2,5, 5,3, 4,7, 5,5, 3,6, 4,4, 2,7, 4,6, 3,5]),
        (0xe0, [5,6, 6,4, 4,3, 3,1, 2,6, 5,3, 6,6, 6,1, 3,0, 4,7, 2,4, 3,8, 6,0, 3,7, 3,3]),
        (0xe0, [4,2, 2,2, 7,5, 5,4, 3,2, 4,5, 4,7, 7,7, 2,7, 2,4, 7,2, 2,5, 5,7, 7,4, 5,2, 6,2, 3,7, 2,3, 7,6, 6,7, 7,3, 2,6]),
        (0xe0, [2,7, 2,6, 2,5, 2,4, 2,3, 2,2, 3,2, 4,2, 5,2, 6,2, 7,2, 7,3, 7,4, 7,5, 7,6, 7,7, 6,7, 5,7, 4,7, 3,7, 4,5, 5,4]),
        (0xe0, [2,2, 5,4, 3,2, 2,4, 5,2, 2,3, 1,2, 5,3, 3,6, 6,6, 7,8, 8,6, 6,7, 3,8, 4,8, 3,7, 6,8, 7,6, 7,7, 8,8]),
        (0xe0, [1,5, 7,5, 4,2, 3,5, 5,5, 4,3, 2,4, 6,4, 5,3, 2,5, 6,5, 3,3, 4,5, 5,4, 3,4, 4,4]),
        (0xe0, [4,2, 3,3, 4,3, 5,3, 6,5, 5,6, 6,6, 7,6, 3,6, 2,6, 2,5, 1,6]),
        (0xe0, [7,2, 7,4, 7,5, 7,7, 6,3, 6,5, 5,2, 5,3, 5,4, 5,5, 5,6, 4,2, 4,3, 4,4, 4,5, 4,6, 3,3, 3,5, 2,2, 2,4, 2,5, 2,7]),
        (0xe0, [1,2, 2,3, 5,2, 7,2, 6,3, 7,4, 2,4, 5,4, 6,2, 3,2, 5,3, 7,3, 7,6, 4,8, 2,7, 6,7, 4,6, 8,8, 8,7, 3,8, 3,6, 6,8]),
        (0xe0, [4,8, 3,6, 4,4, 5,2, 3,1, 4,3, 6,2, 4,1, 3,3, 5,4, 3,5, 4,7, 6,1, 3,8, 5,7, 3,2, 4,6, 3,4, 5,1]),
        (0xe0, [4,6, 6,4, 2,4, 3,7, 4,3, 5,7, 3,2, 5,4, 3,5, 5,5, 4,2, 6,3, 4,7, 3,4, 7,3, 4,5, 4,4]),
        (0xe0, [5,7, 6,7, 7,7, 1,3, 2,3, 3,3, 5,5, 6,5, 7,5, 1,7, 2,7, 3,7, 5,3, 6,3, 7,3, 3,4, 2,5, 1,6, 5,4, 5,6]),
    ];

    /// <summary>What it signs a ROM with.</summary>
    public const string Version = "6.0.32";
}
