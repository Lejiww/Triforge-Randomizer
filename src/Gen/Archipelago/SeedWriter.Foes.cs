// From Archipelago (worlds/alttp/EnemizerPatches.py), MIT License, Copyright (c) 2017 LLCoolDave, 2025 Berserker66, 2022 CaitSith2, 2021 LegendaryLinux.
using System.Numerics;
using System.Security.Cryptography;
using System.Text;
using Randomizer.Alttpr;
using Randomizer.Alttpr.Foes;

namespace Randomizer.Archipelago;

/// <summary>What Enemizer did, and Archipelago now does itself: the enemies, what they bear and how they hurt, the bosses, the pots.</summary>
internal sealed partial class SeedWriter
{
    private const int Flags = 0x1b0100, Hidden = 0xd7bbb, Health = 0x6b173, Touch = 0x6b266, Hurts = 0x3742d, EnemyKinds = 0xf3, ThiefKind = 0x1b1a6a, Pots = 0xdb67,
        BushItems = 0x1b1525, BushItemCount = 22, Arrows = 0xe1, Rupees = 0xda;

    private void WriteFoes()
    {
        var game = GameRom.Player;
        var own = BaseWrites.Archipelago(game);
        own.Add((0x4b37e, [0xea, 0xea, 0xea, 0xea]));   // (Trinexx' ice makes no wall in other rooms)
        var rom = new SeedBytes(game, own.Concat(Log));
        Log.AddRange(own);

        if (Options.EnemyShuffle || Options.BushShuffle)
        {
            rom[Flags] = 1;
            rom.Write(Hidden, Options.BushShuffle ? [1, 0x0f, 0x0f, 0x0f, 0x0f, 0x0f, 0x0f, 0x12, 0x0f, 1, 0x0f, 0x0f, 0x11, 0x0f, 0x0f, 3]
                : [1, 1, 1, 1, 0x0f, 1, 1, 0x12, 0x10, 1, 1, 1, 0x11, 1, 1, 3]);
            for (int i = 0; i < BushItemCount; i++)
                if (Options.RetroBow && rom[BushItems + i] == Arrows)
                    rom[BushItems + i] = Rupees;
        }
        if (Options.EnemyShuffle)
        {
            rom[Flags + 3] = 1;
            rom[Flags + 5] = 1;
            rom[Flags + 6] = 1;
            rom.Write(0x1f2d5, 0x54, 0x9c);
            rom[0x1f2e5] = 0xb0;
            rom[0x1f2eb] = 0xd0;
        }
        if (Options.KillableThieves)
        {
            rom[ThiefKind] = Kinds.Thief;
            if (rom[Health + Kinds.Thief] != 0xff)
                rom[Health + Kinds.Thief] = 4;
        }
        WriteNumbers(rom);
        if (Options.EnemyShuffle)
            _world.Foes?.Write((at, value) => rom[at] = value);
        if (Options.BossShuffle != "none")
            Lairs.WriteArchipelagos(rom, _world.Bosses.Everyone().ToList());
        if (Options.PotShuffle && _world.Pots != null)
            foreach (var (room, pots) in _world.Pots)
            {
                int at = SeedBytes.At(0x10000 | rom[Pots + room * 2 + 1] << 8 | rom[Pots + room * 2]);
                foreach (var (x, y, holds) in pots)
                {
                    rom.Write(at, (byte)x, (byte)y, (byte)holds);
                    at += 3;
                }
            }
        Log.AddRange(rom.Changes());
    }

    // How much they bear and hurt has draws of its own.
    private void WriteNumbers(SeedBytes rom)
    {
        if (Options.EnemyHealth == "default" && Options.EnemyDamage == "default")
            return;
        string said = string.Join('|', All.Seed, All.SeedName, Me, Options.EnemyHealth, Options.EnemyDamage, Options.EnemyShuffle ? 1 : 0, Options.BushShuffle ? 1 : 0,
            Options.KillableThieves ? 1 : 0);
        var random = new PythonRandom(new BigInteger(SHA256.HashData(Encoding.UTF8.GetBytes(said)).AsSpan(0, 8), isUnsigned: true, isBigEndian: true));
        if (Options.EnemyHealth != "default")
        {
            var (least, most) = Options.EnemyHealth switch { "easy" => (1, 3), "normal" => (2, 14), "hard" => (2, 24), _ => (4, 49) };
            for (int kind = 0; kind < EnemyKinds; kind++)
                if (rom[Health + kind] != 0xff && !Kinds.OfBosses.Contains(kind))
                    rom[Health + kind] = (byte)random.Between(least, most);
        }
        if (Options.EnemyDamage == "default")
            return;
        for (int kind = 0; kind < EnemyKinds; kind++)
            if (!Kinds.OfBosses.Contains(kind))
                rom[Touch + kind] = (byte)(rom[Touch + kind] & 0xf0 | random.Below(8));
        bool chaos = Options.EnemyDamage == "chaos";
        for (int group = 0; group < 10; group++)
        {
            int green = random.Below(chaos ? 64 : 32), blue = chaos ? random.Below(64) : green * 3 / 4, red = chaos ? random.Below(64) : green * 3 / 8;
            rom.Write(Hurts + group * 3, (byte)green, (byte)blue, (byte)red);
        }
    }
}
