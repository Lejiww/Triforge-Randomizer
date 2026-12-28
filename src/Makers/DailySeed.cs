// The weights of the daily seeds of alttpr.com (sporchia/alttp_vt_randomizer), MIT License, Copyright (c) 2016 sporchia.
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using Randomizer.Gen;
using Randomizer.Options;

namespace Randomizer.Makers;

/// <summary>
/// The seed of the day: its settings drawn as alttpr.com draws those of its own, from the date alone. Everyone who asks for
/// it that day (of universal time) has the same one.
/// </summary>
internal static class DailySeed
{
    // In the order the site draws them; "random" crystals are drawn at once, from none to seven.
    public static readonly (string Key, (string Value, int Weight)[] Weights)[] Weights =
    {
        ("ganon_open", Crystals()),
        ("tower_open", Crystals()),
        ("glitches_required", W("none 88", "overworld_glitches 7", "hybrid_major_glitches 3", "major_glitches 1", "no_logic 1")),
        ("world_state", W("standard 20", "open 45", "inverted 25", "retro 10")),
        ("item_placement", W("basic 60", "advanced 40")),
        ("dungeon_items", W("standard 60", "mc 10", "mcs 10", "full 20")),
        ("accessibility", W("items 60", "locations 10", "none 30")),
        ("goal", W("ganon 30", "fast_ganon 40", "dungeons 10", "pedestal 10", "triforce-hunt 10", "ganonhunt 0", "completionist 0")),
        ("entrance_shuffle", W("none 92", "simple 2", "restricted 2", "full 2", "crossed 1", "insanity 1")),
        ("weapons", W("randomized 70", "assured 10", "vanilla 10", "swordless 10")),
        ("hints", W("on 50", "off 50")),
        ("spoilers", W("on 0", "off 95", "generate 0", "mystery 5")),
        ("item_pool", W("normal 70", "hard 20", "expert 10")),
        ("item_functionality", W("normal 70", "hard 20", "expert 10")),
        ("boss_shuffle", W("none 80", "simple 5", "full 5", "random 10")),
        ("enemy_shuffle", W("none 90", "shuffled 7", "random 3")),
        ("enemy_damage", W("default 93", "shuffled 5", "random 2")),
        ("enemy_health", W("easy 2", "default 92", "hard 5", "expert 1")),
    };

    private static (string, int)[] W(params string[] said) => said.Select(s => s.Split(' ')).Select(s => (s[0], int.Parse(s[1]))).ToArray();
    private static (string, int)[] Crystals() => Enumerable.Range(0, 8).Select(n => (n.ToString(), n == 7 ? 50 : 5)).Append(("random", 15)).ToArray();

    public static DateTime Today => DateTime.UtcNow.Date;

    private static string Said(DateTime day) => day.ToString("MMM d, yyyy", CultureInfo.InvariantCulture);

    public static MadeSeed Make(DateTime day)
    {
        var maker = SeedMaker.Of(OptionLists.Alttpr);
        var rng = new Rng(BitConverter.ToUInt64(SHA256.HashData(Encoding.UTF8.GetBytes("daily" + day.ToString("yyyyMMdd", CultureInfo.InvariantCulture)))));
        for (int tries = 0; ; tries++)
        {
            var settings = Settings(rng);
            settings["name"] = "Daily, " + Said(day);
            var code = Enumerable.Range(0, SeedCode.Length).Select(_ => rng.Below(32)).ToArray();
            try
            {
                return maker.Make(settings, code);
            }
            catch (Exception ex) when (ex is FillException or NotSupportedException && tries < 20) { }   // (another draw)
        }
    }

    internal static OptionSet Settings(Rng rng)
    {
        var settings = OptionLists.Alttpr.Default.Copy();
        foreach (var (key, weights) in Weights)
        {
            string value = Draw(rng, weights);
            settings[key] = key.EndsWith("_open") && value == "random" ? rng.Below(8).ToString() : value;
        }
        return settings;
    }

    private static string Draw(Rng rng, (string Value, int Weight)[] weights)
    {
        int left = rng.Below(weights.Sum(w => w.Weight));
        return weights.First(w => (left -= w.Weight) < 0).Value;
    }
}
