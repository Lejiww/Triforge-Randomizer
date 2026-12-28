using System.Text.Json.Serialization;

namespace Randomizer;

/// <summary>What the enemies' randomizer (the Enemizer, alone at alttpr.com and in Archipelago) wrote in a seed's ROM: every
/// place's sprites and their pictures, the pots, the bushes, and how some enemies behave.</summary>
public sealed class EnemyWorld
{
    /// <summary>The 144 sets of sprite graphics, four sheets each (0: the sheet loaded before stays).</summary>
    public byte[] Sets { get; set; }
    /// <summary>Each room's set, its sprites' order byte, then its sprites as the game stores them (3 bytes); a boss's room: its set alone.</summary>
    public Dictionary<int, byte[]> Rooms { get; set; } = new();
    /// <summary>Each area's set (0xFF: the game's), then its sprites (y, x, type). An area counts 0x90 more after Agahnim (the
    /// light world's alone change), 0x100 more under the rain.</summary>
    public Dictionary<int, byte[]> Areas { get; set; } = new();
    /// <summary>Each room's pots: x, y, what they hide.</summary>
    public Dictionary<int, byte[]> Pots { get; set; } = new();
    /// <summary>The enemy of each area's bushes (0x90 more after Agahnim in the light world), null: the game's soldiers and stals.</summary>
    public byte[] Bushes { get; set; }
    /// <summary>What a bush with nothing may hide (16), null: the game's.</summary>
    public byte[] BushSecrets { get; set; }
    /// <summary>The flying tiles' places (each x, then each y), null: the game's.</summary>
    public byte[] FlyingTiles { get; set; }
    /// <summary>The eyegores that copy Link's steps are a sprite of their own, put anywhere; the way through their cave is open.</summary>
    public bool Mimics { get; set; }
    /// <summary>The thieves can be beaten.</summary>
    public bool Thieves { get; set; }
    public int MoldormEyes { get; set; } = 2;
    // ---- Archipelago's beta alone (null: the game's) ----
    /// <summary>The health of the hardhat beetles, the red one's then the blue one's.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public byte[] Beetles { get; set; }
    /// <summary>The puzzles shuffled.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public PuzzleRecord Puzzles { get; set; }
}

/// <summary>The puzzles of the rooms as Archipelago's beta shuffles them: what opens the doors and shows the chests, where the blocks
/// to push are, the pegs of Turtle Rock's door.</summary>
public sealed class PuzzleRecord
{
    /// <summary>Each room's two tags (what it asks and what it does then), as the game numbers them.</summary>
    public byte[] Tags { get; set; }
    /// <summary>The rooms whose objects changed: all that they are made of, as the game stores it.</summary>
    public Dictionary<int, byte[]> Rooms { get; set; } = new();
    /// <summary>Each room's blocks to push, as the game stores them.</summary>
    public Dictionary<int, List<int>> Blocks { get; set; } = new();
    /// <summary>The three pegs of Death Mountain, in the order they ask to be struck.</summary>
    public int[] Pegs { get; set; }
}
