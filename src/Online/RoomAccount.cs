namespace Randomizer.Online;

/// <summary>Whether a death of one is a death of all.</summary>
public enum DeathsShared { AsTheSeed, Never, Always }

/// <summary>Which of the room's messages show while playing.</summary>
public enum MessagesShown { Mine, All, None }

/// <summary>How a seed is played online: kept on this device with the mod's settings, never in the game file.</summary>
public sealed class RoomAccount
{
    public string Server { get; set; } = "";
    public string Player { get; set; } = "";
    public string Password { get; set; } = "";
    public DeathsShared Deaths { get; set; }
    public MessagesShown Messages { get; set; }
    /// <summary>What tells this device's connections from another's of the same player: drawn once, said to the server.</summary>
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    /// <summary>The game is joined whenever a game file plays the seed, until the player leaves it.</summary>
    public bool Joined { get; set; }
    /// <summary>The game the server holds, once it has said it: another one there is refused.</summary>
    public string Room { get; set; } = "";

    public RoomAccount Copy() => (RoomAccount)MemberwiseClone();
}
