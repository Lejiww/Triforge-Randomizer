using System.Net.Sockets;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading.Channels;

namespace Randomizer.Online;

/// <summary>
/// The line to a server of Archipelago while it holds: packets of its network protocol, several in each message. It runs
/// beside the game, which it never makes wait.
/// </summary>
internal sealed class ServerLine : IDisposable
{
    private const int MostBytes = 32 << 20;   // (the names of a game are well under 1 MB)
    private static readonly TimeSpan s_patience = TimeSpan.FromSeconds(12);

    private readonly ClientWebSocket _socket;
    private readonly Channel<(string Text, bool Secret)> _toSend = Channel.CreateUnbounded<(string, bool)>(new() { SingleReader = true });

    private ServerLine(ClientWebSocket socket) => _socket = socket;

    /// <summary>What goes through it is encrypted.</summary>
    public bool Encrypted { get; private init; }

    /// <exception cref="IOException">No line: why, for the player.</exception>
    public static async Task<ServerLine> Open(ServerAddress address, CancellationToken stop)
    {
        var ways = address.Ways().ToArray();
        for (int i = 0; ; i++)
        {
            var socket = new ClientWebSocket();
            socket.Options.DangerousDeflateOptions = new WebSocketDeflateOptions();   // (what must stay secret is sent without it)
            (socket.Options.KeepAliveInterval, socket.Options.KeepAliveTimeout) = (TimeSpan.FromSeconds(25), TimeSpan.FromSeconds(25));
            using var patience = CancellationTokenSource.CreateLinkedTokenSource(stop);
            patience.CancelAfter(s_patience);
            try
            {
                await socket.ConnectAsync(ways[i], patience.Token).ConfigureAwait(false);
                return new ServerLine(socket) { Encrypted = ways[i].Scheme == "wss" };
            }
            catch (Exception ex) when (ex is WebSocketException or HttpRequestException or OperationCanceledException or IOException)
            {
                socket.Dispose();
                stop.ThrowIfCancellationRequested();
                if (Unreachable(ex) is { } why)
                    throw new IOException(why, ex);
                if (i == ways.Length - 1)
                    throw new IOException("What answers at this address is no server of Archipelago.", ex);
            }
        }
    }

    // Nobody there: the other way would not find anybody either.
    private static string Unreachable(Exception ex)
    {
        for (var e = ex; e != null; e = e.InnerException)
            if (e is SocketException { SocketErrorCode: SocketError.HostNotFound or SocketError.NoData or SocketError.TryAgain })
                return "No server has this name. Check the address, and the Internet connection of this device.";
            else if (e is SocketException { SocketErrorCode: SocketError.ConnectionRefused })
                return "No game is being played at this address. Archipelago's site puts a room to sleep after two hours: opening its page wakes it up.";
            else if (e is SocketException or OperationCanceledException)
                return "The server does not answer. Check the address, and the Internet connection of this device.";
        return null;
    }

    /// <summary>Sent as soon as can be, in this order. <paramref name="secret"/>: something in it is.</summary>
    public void Send(bool secret, params JsonObject[] packets) => _toSend.Writer.TryWrite((new JsonArray(packets).ToJsonString(), secret));

    /// <summary>Gives what the server says until the line drops.</summary>
    /// <exception cref="IOException">It dropped.</exception>
    public async Task Listen(Action<JsonElement> packet, CancellationToken stop)
    {
        using var end = CancellationTokenSource.CreateLinkedTokenSource(stop);
        var sending = SendAll(end.Token);
        try
        {
            var buffer = new byte[64 << 10];
            using var message = new MemoryStream();
            while (true)
            {
                var got = await _socket.ReceiveAsync(buffer.AsMemory(), stop).ConfigureAwait(false);
                if (got.MessageType == WebSocketMessageType.Close)
                    throw new IOException("The server closed the connection.");
                message.Write(buffer, 0, got.Count);
                if (message.Length > MostBytes)
                    throw new IOException("The server sent far too much.");
                if (!got.EndOfMessage)
                    continue;
                using var said = JsonDocument.Parse(message.GetBuffer().AsMemory(0, (int)message.Length));
                message.SetLength(0);
                if (said.RootElement.ValueKind == JsonValueKind.Array)
                    foreach (var one in said.RootElement.EnumerateArray())
                        packet(one.Clone());
            }
        }
        // (a server gone silent: the line itself gives up after a while, as if it were asked to stop)
        catch (Exception ex) when (ex is WebSocketException or JsonException || ex is OperationCanceledException && !stop.IsCancellationRequested)
        {
            throw new IOException("The connection dropped.", ex);
        }
        finally
        {
            await end.CancelAsync().ConfigureAwait(false);
            await sending.ConfigureAwait(false);
        }
    }

    private async Task SendAll(CancellationToken stop)
    {
        try
        {
            await foreach (var (text, secret) in _toSend.Reader.ReadAllAsync(stop).ConfigureAwait(false))
                await _socket.SendAsync(Encoding.UTF8.GetBytes(text), WebSocketMessageType.Text,
                    WebSocketMessageFlags.EndOfMessage | (secret ? WebSocketMessageFlags.DisableCompression : 0), stop).ConfigureAwait(false);
        }
        catch (Exception ex) when (ex is OperationCanceledException or WebSocketException or IOException or ObjectDisposedException)
        {
            // (the line dropped: what listens to it says so)
        }
    }

    /// <summary>Left properly, when the server still listens.</summary>
    public async Task Close()
    {
        try
        {
            using var patience = new CancellationTokenSource(2000);
            if (_socket.State == WebSocketState.Open)
                await _socket.CloseOutputAsync(WebSocketCloseStatus.NormalClosure, null, patience.Token).ConfigureAwait(false);
        }
        catch (Exception ex) when (ex is OperationCanceledException or WebSocketException or IOException or ObjectDisposedException) { }
    }

    public void Dispose() => _socket.Dispose();
}
