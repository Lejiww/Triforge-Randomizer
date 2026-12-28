// From Archipelago (worlds/alttp/Rom.py), MIT License, Copyright (c) 2017 LLCoolDave, 2025 Berserker66, 2022 CaitSith2, 2021 LegendaryLinux.
namespace Randomizer.Archipelago;

/// <summary>What the player's settings say of how the game looks and sounds: nothing of the seed depends on it.</summary>
internal sealed partial class SeedWriter
{
    private void WriteLooks()
    {
        string Said(string key) => Options.All[key];
        bool On(string key) => Options.All.On(key);

        string speed = Said("menuspeed");
        bool instant = speed == "instant";
        Write(0x6dd9a, instant ? 0x20 : 0x11);
        Write(0x6df2a, instant ? 0x20 : 0x12);
        Write(0x6e0e9, instant ? 0x20 : 0x12);
        Write(0x180048, speed switch { "instant" => 0xe8, "double" => 0x10, "triple" => 0x18, "quadruple" => 0x20, "half" => 4, _ => 8 });

        bool calm = On("reduceflashing") || All.IsRace;
        Write(0x17e07, calm ? 6 : 0);
        Write(0x17eab, calm ? [0xd0, 3, 0xa9, 0x40, 0x29, 0x60] : [0x85, 0, 0x29, 0x1f, 0, 0x18]);
        Write(0x123fe, calm ? 0x72 : 0x32);
        Write(0x3fa7b, calm ? [0x80, 0x31] : [0xc2, 0x20]);
        Flag(0x10817f, calm);
        Write(0x3fab6, calm ? 0x80 : 0xf0);
        Write(0x3fac2, calm ? 0x80 : 0xd0);

        Flag(0x18004b, On("quickswap"));
        bool music = On("music");
        Write(0xcfe18, music ? 0x70 : 0);
        Write(0xcfec1, music ? 0xc0 : 0);
        Write(0xd0000, music ? [0xda, 0x58] : [0, 0]);
        Write(0xd00e7, music ? [0xda, 0x58] : [0xc4, 0x58]);
        Flag(0x18021a, !music);

        Write(0x180033, Said("heartbeep") switch { "off" or "false" => 0, "half" => 0x40, "quarter" => 0x80, "double" => 0x10, _ => 0x20 });
        var (hearts, menu) = Said("heartcolor") switch { "blue" => (0x2c, 0x0d), "green" => (0x3c, 0x19), "yellow" => (0x28, 9), _ => (0x24, 5) };
        for (int at = 0x6fa1e; at <= 0x6fa30; at += 2)
            Write(at, hearts);
        Write(0x65561, menu);
        Write(0x180167, Said("triforcehud") switch { "hide_goal" => 1, "hide_required" => 2, "hide_both" => 3, _ => 0 });
        Write(0x18008d, (Options.DeathLink ? 1 : 0) | (Options.AllowCollect ? 4 : 0));
    }

    /// <summary>The five items of the file select: two seeds that do not show the same are not the same.</summary>
    private void WriteTitleItems()
    {
        var sum = System.Security.Cryptography.SHA256.HashData(Log.SelectMany(l => BitConverter.GetBytes(l.At).Concat(l.Bytes)).ToArray());
        Write(0x180215, sum.Take(5).Select(b => b & 31).ToArray());
    }
}
