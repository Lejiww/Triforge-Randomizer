namespace Randomizer.Archipelago;

/// <summary>What a player's file asks for is not possible, or not said as it should be: why, for the player.</summary>
internal sealed class PlayerFileException(string message) : NotSupportedException(message);
