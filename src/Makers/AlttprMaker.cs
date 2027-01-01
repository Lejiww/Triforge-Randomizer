using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Randomizer.Alttpr;
using Randomizer.Options;

namespace Randomizer.Makers;

/// <summary>
/// ALttPR's seeds, made on this device by the rules of alttpr.com (<see cref="SiteSeed"/>): their file is the site's, with
/// the settings and the seed code in "triforge".
/// </summary>
internal sealed class AlttprMaker : SeedMaker
{
    /// <summary>Changed when the same code would make another seed than before.</summary>
    public const int Version = 1;
    private const int MostTries = 60;

    public override OptionList List => OptionLists.Alttpr;

    public override MadeSeed Make(OptionSet settings, int[] code)
    {
        var (start, hash) = Identity(settings, code);
        var asked = Asked(settings);
        bool custom = settings["customizer"].Length > 0;
        for (int attempt = 0; ; attempt++)
            try
            {
                var numbers = new Gen.Rng(unchecked(start + (ulong)attempt));
                var seed = SiteSeed.Make((JsonObject)asked.DeepClone(), new Dice(numbers), custom, hash);
                JsonObject File(bool whole)
                {
                    var file = SeedFile.Of(seed, hash, DateTime.Now, new Gen.Rng(~start), whole);
                    var made = new JsonObject { ["randomizer"] = AlttprSeeds.Id, ["version"] = Version };
                    if (settings["spoilers"] != "mystery" || whole)   // (a mystery does not tell its settings)
                        (made["code"], made["settings"]) = (new JsonArray(code.Select(c => (JsonNode)c).ToArray()), settings.ToJson());
                    file["triforge"] = made;
                    return file;
                }
                bool once = (string)seed.Spoiler["meta"]["spoilers"] == "generate";
                return new MadeSeed(hash, settings["name"] is { Length: > 0 } name ? name : custom ? "Customizer" : List.Nearest(settings) is { Changes: 0 } preset ? preset.Name : List.Name, Written(File(false)),
                                    settings["name"].Length + settings["notes"].Length > 0, once ? Written(File(true)) : null);
            }
            catch (Gen.FillException) when (attempt < MostTries) { }
    }

    private static readonly JsonSerializerOptions s_written = new() { Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping };
    private static string Written(JsonObject file) => file.ToJsonString(s_written);

    // The same settings and code: the same draws and the same name, on every device.
    private static (ulong Start, string Hash) Identity(OptionSet settings, int[] code)
    {
        var said = new StringBuilder(AlttprSeeds.Id).Append(Version);
        foreach (var option in settings.Options.Where(o => !o.Kept && !o.Label && !(o.Later && settings[o.Key] == o.Default)))
            said.Append('|').Append(option.Key).Append('=').Append(settings[option.Key]);
        var digest = SHA256.HashData(Encoding.UTF8.GetBytes(said.Append('|').AppendJoin(',', code).ToString()));
        return (BitConverter.ToUInt64(digest, 0), Letters(BitConverter.ToUInt64(digest, 8)));
    }

    /// <summary>What the site's page would ask for with these settings.</summary>
    public static JsonObject Asked(OptionSet settings)
    {
        // (its page makes a race of every seed whose spoiler is not simply given)
        bool race = settings.On("tournament");
        string spoilers = race && settings["spoilers"] == "on" ? "off" : settings["spoilers"];
        var custom = settings["customizer"].Length > 0 ? CustomSeed.Read(settings["customizer"]) : null;
        var asked = new JsonObject
        {
            ["glitches"] = settings["glitches_required"], ["item_placement"] = settings["item_placement"], ["dungeon_items"] = settings["dungeon_items"],
            ["accessibility"] = settings["accessibility"], ["goal"] = settings["goal"],
            ["crystals"] = new JsonObject { ["ganon"] = settings["ganon_open"], ["tower"] = settings["tower_open"] },
            ["mode"] = settings["world_state"], ["entrances"] = custom == null ? settings["entrance_shuffle"] : "none", ["hints"] = settings["hints"], ["weapons"] = settings["weapons"],
            ["item"] = new JsonObject { ["pool"] = settings["item_pool"], ["functionality"] = settings["item_functionality"] },
            ["tournament"] = spoilers != "on", ["spoilers"] = spoilers,
            ["enemizer"] = new JsonObject
            {
                ["boss_shuffle"] = settings["boss_shuffle"], ["enemy_shuffle"] = settings["enemy_shuffle"], ["enemy_damage"] = settings["enemy_damage"],
                ["enemy_health"] = settings["enemy_health"], ["pot_shuffle"] = settings["pot_shuffle"],
            },
            ["pseudoboots"] = settings.On("pseudoboots"), ["allow_quickswap"] = settings.On("allow_quickswap"),
        };
        if (custom == null && settings["pots"] != Alttpr.Doors.Pots.Off)
            (asked["pots"], ((JsonObject)asked["enemizer"])["pot_shuffle"]) = (settings["pots"], "off");
        foreach (string said in new[] { "name", "notes" }.Where(k => settings[k].Length > 0))
            asked[said] = settings[said];
        if (Option.Count(settings["override_start_screen"]) > 0)
            asked["override_start_screen"] = JsonNode.Parse(settings["override_start_screen"]);
        custom?.AskWith(asked);
        return asked;
    }
}
