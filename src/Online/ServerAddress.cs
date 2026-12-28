using System.Net;

namespace Randomizer.Online;

/// <summary>
/// Where a game of Archipelago is played, as the players give it to each other: "archipelago.gg:38281", the "/connect" line
/// of a room's page, or its link "archipelago://name:password@archipelago.gg:38281".
/// </summary>
/// <param name="Way">"ws" or "wss" when the player wrote it, else null: both are tried.</param>
internal sealed record ServerAddress(string Host, int Port, string Way, string Player, string Password)
{
    public const int UsualPort = 38281;

    /// <summary>What was typed or pasted, null when no server is said in it.</summary>
    public static ServerAddress Read(string typed)
    {
        typed = typed.Trim();
        if (typed.StartsWith("/connect ", StringComparison.OrdinalIgnoreCase))
            typed = typed["/connect ".Length..].Trim();
        int mark = typed.IndexOf("://", StringComparison.Ordinal);
        string way = mark < 0 ? null : typed[..mark].ToLowerInvariant();
        if (way is not (null or "ws" or "wss" or "archipelago") || typed.Any(char.IsWhiteSpace)
            || !Uri.TryCreate("archipelago://" + (mark < 0 ? typed : typed[(mark + 3)..]), UriKind.Absolute, out var uri) || uri.Host.Length == 0)
            return null;
        // (a link says "None" where there is no password)
        var said = uri.UserInfo.Split(':', 2);
        string password = said.Length > 1 ? Uri.UnescapeDataString(said[1]) : "";
        return new(uri.Host, uri.Port > 0 ? uri.Port : UsualPort, way == "archipelago" ? null : way, Uri.UnescapeDataString(said[0]), password == "None" ? "" : password);
    }

    /// <summary>As it is shown and kept.</summary>
    public string Said => (Way == null ? "" : Way + "://") + Host + ":" + Port;

    /// <summary>The addresses to try, in this order: the encrypted way first, but for a server of this house, which has none.</summary>
    public IEnumerable<Uri> Ways()
    {
        foreach (string way in Way != null ? [Way] : IsNear ? (string[])["ws", "wss"] : ["wss", "ws"])
            yield return new UriBuilder(way, Host, Port).Uri;
    }

    private bool IsNear => Host == "localhost" || Host.EndsWith(".local") || !Host.Contains('.') && !Host.Contains(':')
        || IPAddress.TryParse(Host.Trim('[', ']'), out var ip) && (IPAddress.IsLoopback(ip) || ip.IsIPv6LinkLocal || ip.IsIPv6UniqueLocal
            || ip.GetAddressBytes() is ([10, ..] or [192, 168, ..] or [169, 254, ..] or [172, >= 16 and <= 31, ..]) and { Length: 4 });
}
