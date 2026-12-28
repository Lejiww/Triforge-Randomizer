// From Archipelago (worlds/alttp/Rom.py), MIT License, Copyright (c) 2017 LLCoolDave, 2025 Berserker66, 2022 CaitSith2, 2021 LegendaryLinux.
using Randomizer.Alttpr;
using Randomizer.Roms;

namespace Randomizer.Archipelago;

/// <summary>What a race hides: the items and whose they are, ciphered with a key the game has.</summary>
internal sealed partial class SeedWriter
{
    private void Hide()
    {
        var rom = new SeedBytes(GameRom.Player, Log);
        var number = Random.Bits(128);
        var key = number.ToByteArray(isUnsigned: true, isBigEndian: true);
        key = [.. new byte[16 - key.Length], .. key];
        byte[] Read(int at, int count, int step = 1) => Enumerable.Range(0, count).Select(i => rom[at + i * step]).ToArray();
        byte[] Ciphered(byte[] bytes)
        {
            for (int i = 0; i < bytes.Length; i += 8)
                RomCipher.Encode(bytes.AsSpan(i, 8), key);
            return bytes;
        }
        const int chests = RomImage.ChestCount;
        Words(0x180213, 1);
        Bytes(0x1800b0, key);
        Words(0x180087, 1);
        // the chests' rooms, then what they hold; whose it is, the same way
        Bytes(RomImage.Chests, [.. Enumerable.Range(0, chests).SelectMany(i => Read(RomImage.Chests + i * 3, 2)), .. Ciphered(Read(RomImage.Chests + 2, chests, 3))]);
        Bytes(RomImage.ChestPlayers, [.. new byte[chests * 2], .. Ciphered(Read(RomImage.ChestPlayers + 2, chests, 3))]);
        foreach (var (at, count) in ((int, int)[])[(0x186338, 56), (0x180000, 32), (0x180140, 32), (0xeda1, 8)])
            Bytes(at, Ciphered(Read(at, count)));
    }
}
