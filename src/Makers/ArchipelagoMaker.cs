using System.Numerics;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Randomizer.Archipelago;
using Randomizer.Options;

namespace Randomizer.Makers;

/// <summary>
/// Archipelago's seeds of A Link to the Past, made on this device by its rules (<see cref="Multiworld"/>): one world, or one
/// for each player with their items mixed together. A seed's file says what an .aplttp does (<see cref="SeedFiles"/>), with
/// the settings and the seed code in "triforge".
/// </summary>
internal sealed class ArchipelagoMaker : SeedMaker
{
    /// <summary>Changed when the same code would make another seed than before.</summary>
    public const int Version = 1;
    private const int MostTries = 60;

    public override OptionList List => OptionLists.Archipelago;

    public override MadeSeed Make(OptionSet settings, int[] code) => MakeAll([settings], code)[0];

    /// <summary>The players' worlds, in their order: each has its own settings; the race and what is told are the first one's.</summary>
    /// <param name="progress">Told how much of the whole is done.</param>
    public MadeSeed[] MakeAll(IReadOnlyList<OptionSet> players, int[] code, Action<double> progress = null)
    {
        var (start, hash) = Identity(players, code);
        bool race = players[0].On("race");
        var told = race ? Telling.Nothing : (Telling)players[0].Number("spoiler");
        for (int attempt = 0; ; attempt++)
            try
            {
                var worlds = new Multiworld(start + attempt, Draw(players, start + attempt, out string name), race) { SeedName = name };
                worlds.Make((_, done) => progress?.Invoke(done * 0.8));
                var made = worlds.PlayerWorlds.Select(SeedWriter.Of).ToArray();
                progress?.Invoke(0.9);
                string log = Log(worlds, told);
                return made.Select((writer, i) => new MadeSeed(players.Count == 1 ? hash : $"{hash}{i + 1}", NameOf(players[i], worlds, i),
                    File(writer, worlds, players, code, hash, i, log), players[i]["description"].Length > 0)).ToArray();
            }
            catch (Gen.FillException) when (attempt < MostTries) { }
    }

    /// <summary>The name a multiworld's seeds have for it.</summary>
    public static string HashOf(IReadOnlyList<OptionSet> players, int[] code) => Identity(players, code).Hash;

    /// <summary>The players' names as a multiworld takes them: sixteen letters, none that means something to it, all different.</summary>
    public static string[] Named(IReadOnlyList<string> players)
    {
        const int most = 16;
        var names = new List<string>();
        foreach (var player in players)
        {
            string name = new string(player.Where(c => c is not ('{' or '}') && !char.IsControl(c)).ToArray()).Trim();
            string first = name = name.Length == 0 ? "Player" : name.Length > most ? name[..most].Trim() : name;
            for (int n = 2; names.Contains(name, StringComparer.OrdinalIgnoreCase); n++)
                name = first[..Math.Min(first.Length, most - n.ToString().Length)] + n;
            names.Add(name);
        }
        return names.ToArray();
    }

    /// <summary>Who plays, their settings drawn: what is left to chance, what is changed by it.</summary>
    /// <param name="name">The seed's name, drawn first.</param>
    public static List<Player> Draw(IReadOnlyList<OptionSet> settings, BigInteger seed, out string name)
    {
        var draws = new PythonRandom(seed);
        name = SeedName(draws);
        var players = new List<Player>();
        var count = new Dictionary<string, int>();
        foreach (var asked in settings)
        {
            // (the looks are the player's own: another choice of theirs does not make another seed, but for what looks at them)
            bool apart = Option.Count(asked["triggers"]) + Option.Count(asked["linked_options"]) == 0;
            var plain = asked.Copy();
            foreach (var look in s_list.Options.Where(o => o.Kept && apart))
                plain[look.Key] = look.Default;
            var drawn = new PlayerFile(ArchipelagoFile.Of(plain)).Draw(draws);
            if (apart)
            {
                var taste = new PythonRandom(seed + players.Count + 1);
                foreach (var look in s_list.Options.Where(o => o.Kept))
                    if (Array.Find(OptionRules.All, r => r.Key == look.Key) is { } rule)
                        drawn.Settings[look.Key] = OptionRules.Draw(rule, OptionRules.One(ArchipelagoFile.Said(asked, rule), taste), taste);
            }
            string called = PlayerFile.NameOf(drawn.Name, players.Count + 1, count);
            players.Add(new(called, new Wishes(drawn.Settings)));
        }
        if (players.GroupBy(p => p.Name.ToLowerInvariant()).FirstOrDefault(g => g.Count() > 1) is { } same)
            throw new NotSupportedException($"two players are called \"{same.First().Name}\"");
        return players;
    }

    private static readonly OptionList s_list = OptionLists.Archipelago;

    /// <summary>Its twenty digits.</summary>
    public static string SeedName(PythonRandom draws)
    {
        var most = BigInteger.Pow(10, 20);
        BigInteger number;
        while ((number = draws.Bits(67)) >= most) { }
        return number.ToString("D20");
    }

    private static string NameOf(OptionSet settings, Multiworld worlds, int player) =>
        settings["description"] is { Length: > 0 } given ? given
        : worlds.Players > 1 ? $"{s_list.Name}, {worlds.Worlds[player + 1].Name}"
        : s_list.Nearest(settings) is { Changes: 0 } preset ? preset.Name : s_list.Name;

    /// <summary>The seed's log, null when nothing is to be told.</summary>
    private static string Log(Multiworld worlds, Telling told)
    {
        if (told == Telling.Nothing)
            return null;
        var log = new Spoiler(worlds);
        if (told >= Telling.Playthrough)
            log.Play(told == Telling.Paths);
        return log.Text();
    }

    private static readonly JsonSerializerOptions s_written = new() { Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping };

    /// <summary>A world's file.</summary>
    /// <param name="me">Whose, from 0.</param>
    internal static string File(SeedWriter writer, Multiworld worlds, IReadOnlyList<OptionSet> players, int[] code, string hash, int me, string log)
    {
        // (once the enemies are mixed their tables are read whole: what the seed leaves of them is said too)
        var tables = writer.Log.Exists(w => w.At == Roms.RomEnemies.HeaderBank) ? Alttpr.GameRom.Player.Tables : [];
        var patch = new JsonObject();
        foreach (var (at, bytes) in Alttpr.SeedFile.Merged(tables.Concat(writer.Log)))
            patch[at.ToString()] = Convert.ToBase64String(bytes);
        var file = new JsonObject
        {
            ["randomizer"] = ArchipelagoSeeds.Id, ["hash"] = hash + (worlds.Players == 1 ? "" : me + 1), ["player"] = me + 1, ["player_name"] = worlds.Worlds[me + 1].Name, ["server"] = "",
            ["multiworld"] = worlds.Players == 1 ? "" : hash, ["seed_name"] = worlds.SeedName, ["generated"] = DateTime.UtcNow.ToString("yyyy-MM-dd'T'HH:mm:ss'+00:00'", System.Globalization.CultureInfo.InvariantCulture),
            ["players"] = new JsonArray([.. worlds.PlayerWorlds.Select(w => (JsonNode)w.Name)]), ["patch"] = new JsonArray(patch),
        };
        if (log != null)
            file["spoiler_text"] = log;
        file["triforge"] = new JsonObject
        {
            ["randomizer"] = ArchipelagoSeeds.Id, ["version"] = Version, ["code"] = new JsonArray([.. code.Select(c => (JsonNode)c)]), ["settings"] = players[me].ToJson(),
        };
        return file.ToJsonString(s_written);
    }

    // The same settings and code: the same draws and the same name, on every device.
    private static (BigInteger Start, string Hash) Identity(IReadOnlyList<OptionSet> players, int[] code)
    {
        var said = new StringBuilder(ArchipelagoSeeds.Id).Append(Version);
        foreach (var settings in players)
            foreach (var option in settings.Options.Where(o => !o.Kept && !o.Label && o.Key is not "spoiler"))
                said.Append('|').Append(option.Key).Append('=').Append(settings.Weights(option.Key) is { } weights ? string.Join('/', weights.Select(w => $"{w.Value}:{w.Weight}")) : settings[option.Key]);
        var digest = SHA256.HashData(Encoding.UTF8.GetBytes(said.Append('|').AppendJoin(',', code).ToString()));
        return (BitConverter.ToUInt64(digest, 0), Letters(BitConverter.ToUInt64(digest, 8)));
    }
}
