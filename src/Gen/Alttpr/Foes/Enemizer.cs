// From Enemizer, MIT License, Copyright (c) 2023 Zarby89.
namespace Randomizer.Alttpr.Foes;

/// <param name="Enemies">"none", "shuffled", "random".</param>
/// <param name="Damage">"default", "shuffled", "random".</param>
/// <param name="Health">"default", "easy", "hard", "expert".</param>
/// <param name="Bosses">"none", "simple", "full", "random": how they were drawn (already done: see <paramref name="Lairs"/>).</param>
/// <param name="Lairs">Who is where, in the order of <see cref="Tables.Lairs"/>.</param>
/// <param name="Thief">The thieves can be beaten.</param>
internal sealed record FoeWishes(string Enemies, string Damage, string Health, bool Pots, string Bosses, IReadOnlyList<string> Lairs, bool Thief);

/// <summary>The enemies of a seed, their health, the damage they do, the bosses' rooms and the pots shuffled: what is written for it, after the seed itself.</summary>
internal sealed class Enemizer
{
    private const int Info = 0x1b0000, Flags = 0x1b0100, Health = 0x6b173, Touch = 0x6b266, Hurts = 0x3742d, BushItems = 0x1b1525, Kinds243 = 0xf3;
    private readonly SeedBytes _rom;
    private readonly OldRandom _random;
    private readonly FoeWishes _wishes;

    /// <summary>What is written, in order.</summary>
    public List<(int At, byte[] Bytes)> Log { get; }

    /// <param name="written">What the seed writes before.</param>
    /// <exception cref="Gen.FillException">This number makes none: others may.</exception>
    public Enemizer(GameRom game, IEnumerable<(int At, byte[] Bytes)> written, int seed, FoeWishes wishes)
    {
        _wishes = wishes;
        _rom = new SeedBytes(game, written);
        Log = new BaseWrites(game).Log;
        foreach (var (at, bytes) in Log)
            _rom.Put(at, bytes);

        _rom[0x7fd7] = 0x0c;   // the ROM's size
        Sign(seed);
        _random = new OldRandom(seed);
        Flag(3, false);
        bool enemies = wishes.Enemies != "none", bosses = wishes.Bosses != "none", most = wishes.Enemies == "random";
        var groups = new Groups(_rom, _random);
        if (bosses)
        {
            Flag(1, true);   // (Blind's door closes)
            Lairs.Write(_rom, groups, wishes.Lairs);
        }
        if (enemies)
        {
            Flag(0, true);   // in the bushes
            Flag(5, true);   // the mimics
            Flag(6, true);   // the terrorpins
            if (most)
                _rom.Write(0xd7bbb, 0x01, 0x0f, 0x0f, 0x0f, 0x0f, 0x0f, 0x0f, 0x12, 0x0f, 0x01, 0x0f, 0x0f, 0x11, 0x0f, 0x0f, 0x03);
            _rom.Write(0x1f2d5, 0x54, 0x9c);
            _rom[0x1f2e5] = 0xb0;
            _rom[0x1f2eb] = 0xd0;
            groups.AskedInside();
            groups.DrawInside();
            var rooms = new Rooms(_rom, _random, groups);
            rooms.Draw();
            rooms.Write();
            groups.AskedOutside();
            var areas = new Areas(_rom, _random, groups);
            groups.DrawOutside();
            areas.Draw();
            areas.Write();
        }
        if (bosses || enemies)
            groups.Write();
        if (wishes.Thief)
        {
            _rom[0x1b1a67] = Kinds.Thief;
            if (_rom[Health + Kinds.Thief] != 0xff)
                _rom[Health + Kinds.Thief] = 4;
        }
        if (wishes.Health != "default")
            DrawHealth();
        if (wishes.Damage != "default")
            for (int kind = 0; kind < Kinds243; kind++)
                if (!Kinds.OfBosses.Contains(kind))
                    _rom[Touch + kind] = (byte)_random.Next(8);
        if (most)
            DrawTiles();
        if (wishes.Pots)
            DrawPots(new OldRandom(seed));
        if (_rom[0x301fc] == 0xda)   // (arrows are rupees)
            for (int i = 0; i < 22; i++)
                if (_rom[BushItems + i] == 0xe1)
                    _rom[BushItems + i] = 0xda;
        if (wishes.Damage != "default")
            DrawDamage(wishes.Damage == "random");
        byte eyes = (byte)new OldRandom(seed).Next(0, 8);   // Moldorm's
        _rom[0x0edbb3] = eyes;
        _rom[Flags + 2] = eyes;
        Flag(4, false);
        _rom.Write(0x4b37e, 0xea, 0xea, 0xea, 0xea);
        _rom[0x180033] = 0x80;   // the beep of the last hearts
        Log.AddRange(_rom.Changes());
    }

    private void Flag(int which, bool on) => _rom[Flags + which] = on ? (byte)1 : (byte)0;

    // the options, as Enemizer writes them in the ROM
    private void Sign(int seed)
    {
        var name = new byte[20];
        System.Text.Encoding.ASCII.GetBytes("EN" + seed).CopyTo(name, 0);
        System.Text.Encoding.ASCII.GetBytes(Tables.Version).CopyTo(name, 12);
        _rom.Write(Info, name);
        static byte Is(bool on) => on ? (byte)1 : (byte)0;
        bool most = _wishes.Enemies == "random";
        var asked = new byte[0x50];
        new byte[]
        {
            Is(_wishes.Enemies != "none"), 3, Is(most), Is(_wishes.Health != "default"), (byte)Array.IndexOf(["easy", "default", "hard", "expert"], _wishes.Health),
            Is(_wishes.Damage != "default"), 1, 0, 0, 10, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1,
            0, Is(_wishes.Bosses != "none"), _wishes.Bosses switch { "full" => 1, "random" => 2, _ => 0 }, 0, 0, 300 & 0xff, 0, 0, 200, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
            Is(_wishes.Pots), 0, 1, 0, 0, 0, 2, 0, 0, Is(_wishes.Damage != "default"), Is(_wishes.Damage == "random"), 0, 0, 3, 1, 196, 0, 4, 0, 1, 1, 0,
            Is(most), 0, Is(_wishes.Thief),
        }.CopyTo(asked, 0);
        _rom.Write(Info + 20, asked);
    }

    private void DrawHealth()
    {
        var (least, most) = _wishes.Health switch { "easy" => (1, 4), "hard" => (2, 25), "expert" => (4, 50), _ => (2, 15) };
        for (int kind = 0; kind < Kinds243; kind++)
            if (_rom[Health + kind] != 0xff && !Kinds.OfBosses.Contains(kind))
                _rom[Health + kind] = (byte)_random.Next(least, most);
    }

    // the damage of each of the ten groups, by the mail worn
    private void DrawDamage(bool most)
    {
        for (int i = 0; i < 10; i++)
        {
            int green = _random.Next(0, most ? 64 : 32), blue = most ? _random.Next(0, 64) : green * 3 / 4, red = most ? _random.Next(0, 64) : green * 3 / 8;
            _rom.Write(Hurts + i * 3, (byte)green, (byte)blue, (byte)red);
        }
    }

    private void DrawTiles()
    {
        var (speed, at) = Tables.Tiles[_random.Next(Tables.Tiles.Length)];
        _rom[0x4ba21] = speed;
        _rom[0x4ba1d] = (byte)(at.Length / 2);
        for (int i = 0; i < at.Length / 2; i++)
            (_rom[0x4ba2a + i], _rom[0x4ba40 + i]) = ((byte)((at[i * 2] + 3) * 16), (byte)((at[i * 2 + 1] + 4) * 16));
    }

    private void DrawPots(OldRandom random)
    {
        const byte Key = 0x08, Switch = 0x88, Hole = 0x80;
        bool rupees = _rom[0x180175] != 0;
        foreach (var (room, pots, hidden) in Tables.Pots)
        {
            var left = hidden.Where(h => h != Hole).Select(h => rupees && h == 0x09 ? (byte)0x07 : h).ToList();
            var filled = pots.Where(p => p.For == 3).Select(p => (p.X, p.Y, Holds: Hole)).ToList();
            var empty = Enumerable.Range(0, pots.Length).Where(i => pots[i].For != 3).ToList();
            bool key = pots.Any(p => p.For == 1), swap = pots.Any(p => p.For == 2);
            while (key || swap)
            {
                if (key)
                    key = !Put(1, Key);
                if (swap)
                    swap = !Put(2, Switch);
            }
            while (left.Count > 0)
            {
                int pot = random.Next(0, empty.Count);
                byte what = left[random.Next(0, left.Count)];
                filled.Add((pots[empty[pot]].X, pots[empty[pot]].Y, what));
                left.Remove(what);
                empty.RemoveAt(pot);
            }
            int at = SeedBytes.At(0x010000 | _rom[0xdb67 + room * 2 + 1] << 8 | _rom[0xdb67 + room * 2]);
            foreach (var (x, y, holds) in filled)
            {
                _rom.Write(at, x, y, holds);
                at += 3;
            }

            // (drawn among all the room's pots, not those still empty: as Enemizer has it)
            bool Put(int only, byte what)
            {
                int pot = random.Next(0, empty.Count);
                if (pots[pot].For != only)
                    return false;
                left.Remove(what);
                filled.Add((pots[pot].X, pots[pot].Y, what));
                empty.Remove(pot);
                return true;
            }
        }
    }
}
