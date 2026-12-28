namespace Randomizer.Online;

/// <summary>What a piece of a message names, for the ink it is written in.</summary>
internal enum PartInk { Plain, Player, Item, Place }

internal sealed record MessagePart(string Text, PartInk Ink = PartInk.Plain);

internal enum MessageKind
{
    Item,
    /// <summary>An item of his own that a player finds in his own world.</summary>
    Own,
    Hint, Talk, Answer, News, Coming, Notice,
}

/// <summary>A line of the room: an item found, a hint, what a player says, what the server answers...</summary>
/// <param name="Mine">This player finds it, gets it, or is spoken to.</param>
internal sealed record RoomMessage(MessageKind Kind, bool Mine, IReadOnlyList<MessagePart> Parts)
{
    public RoomMessage(MessageKind kind, string text) : this(kind, true, [new(text)]) { }

    public string Text => string.Concat(Parts.Select(p => p.Text));
}

/// <summary>An item as the network says it: whose world it lies in, or, asked of a location, who it is for.</summary>
internal readonly record struct RoomItem(long Item, long Location, int Player, int Flags);

/// <summary>What a player is doing.</summary>
internal enum PlayerState { Unknown, Away, Playing, Finished }

/// <summary>A player of the room, or a group that shares some items.</summary>
internal sealed record RoomPlayer(int Slot, string Name, string Game, int[] Group);

/// <summary>Where an item is, bought with points or given at the start.</summary>
internal sealed record RoomHint(RoomItem Item, int For, int In, bool Found, string Entrance);

/// <summary>What the room lets a player ask: his items left in the others' worlds, the others' in his, the list of those left.</summary>
[Flags]
internal enum Allowed { Never = 0, Asked = 1, AfterGoal = 2, AtGoal = 4 }
