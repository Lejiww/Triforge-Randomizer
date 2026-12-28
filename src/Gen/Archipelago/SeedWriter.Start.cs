// From Archipelago (worlds/alttp/Rom.py), MIT License, Copyright (c) 2017 LLCoolDave, 2025 Berserker66, 2022 CaitSith2, 2021 LegendaryLinux.
namespace Randomizer.Archipelago;

/// <summary>What one starts with, as the save keeps it.</summary>
internal sealed partial class SeedWriter
{
    private const int SaveStart = 0x340, SaveSize = 0x4f, Shown = 60;

    // the shields and the mails, from the least to the best
    private static readonly Thing[] s_shields = [Thing.BlueShield, Thing.RedShield, Thing.MirrorShield], s_mails = [Thing.BlueMail, Thing.RedMail];

    private void WriteStart()
    {
        var save = new int[SaveStart + SaveSize];
        (save[0x36c], save[0x36d], save[0x379]) = (0x18, 0x18, 0x68);
        int bombs = Options.BomblessStart ? 0 : 10, arrows = 30;

        // the best of the progressive items
        var start = new State(All);
        bool Has(Thing thing) => start.Has(Me, thing);
        int Best(params ReadOnlySpan<(Thing Thing, int Value)> things)
        {
            foreach (var (thing, value) in things)
                if (Has(thing))
                    return value;
            return 0;
        }
        if (Has(Thing.SilverBow) || Has(Thing.Bow))
        {
            save[0x340] = 1;
            save[0x38e] |= (Has(Thing.SilverBow) ? 0x60 : 0x20) | (Options.RetroBow ? 0 : 0x80);
        }
        if (Has(Thing.SilverArrows))
            save[0x38e] |= 0x40;
        save[0x354] = Best((Thing.TitansMitts, 2), (Thing.PowerGlove, 1));
        save[0x359] = Best((Thing.GoldenSword, 4), (Thing.TemperedSword, 3), (Thing.MasterSword, 2), (Thing.FighterSword, 1));
        save[0x37b] = Best((Thing.MagicUpgrade14, 2), (Thing.MagicUpgrade12, 1));
        if (save[0x37b] > 0)
            save[0x36e] = 0x80;

        var (shield, mail, moreShields, moreMails) = (0, 0, 0, 0);
        foreach (var item in All.Precollected[Me])
        {
            var thing = item.Kind;
            if (RomLists.Held.TryGetValue(thing, out var held))
                save[held.At] = held.Value;
            else if (RomLists.Marked.TryGetValue(thing, out var marked))
                save[marked.At] |= marked.Bit;
            else if (RomLists.Both.TryGetValue(thing, out var both))
            {
                save[both.At] = both.Value;
                save[both.Seen] |= both.Bit;
            }
            else if (RomLists.Keys.TryGetValue(thing, out var counts))
                foreach (int at in counts)
                    save[at] = Math.Min(save[at] + 1, 99);
            else if (RomLists.Bottles.TryGetValue(thing, out byte holds))
            {
                if (save[0x34f] < _world.Difficulty.Bottles)
                    save[0x35c + save[0x34f]++] = holds;
            }
            else if (RomLists.Rupees.TryGetValue(thing, out int rupees))
                foreach (int at in (int[])[0x360, 0x362])
                {
                    int now = Math.Min(save[at] + (save[at + 1] << 8) + rupees, 9999);
                    (save[at], save[at + 1]) = (now & 0xff, now >> 8);
                }
            else if (RomLists.BombRoom.TryGetValue(thing, out int more))
                bombs = Math.Min(bombs + more, 50);
            else if (RomLists.ArrowRoom.TryGetValue(thing, out more))
                arrows = Math.Min(arrows + more, 70);
            else if (RomLists.Bombs.TryGetValue(thing, out more))
                save[0x343] += more;
            else if (RomLists.Arrows.TryGetValue(thing, out more))
            {
                if (Options.RetroBow)
                    (save[0x38e], save[0x377]) = (save[0x38e] | 0x80, 1);
                else
                    save[0x377] += more;
            }
            else if (thing is Thing.PieceOfHeart or Thing.BossHeartContainer or Thing.SanctuaryHeartContainer)
            {
                if (thing == Thing.PieceOfHeart)
                    save[0x36b] = (save[0x36b] + 1) % 4;
                if (thing != Thing.PieceOfHeart || save[0x36b] == 0)
                    (save[0x36c], save[0x36d]) = (Math.Min(save[0x36c] + 8, 0xa0), Math.Min(save[0x36d] + 8, 0xa0));
            }
            else if (Array.IndexOf(s_shields, thing) is >= 0 and var which)
                shield = Math.Max(shield, which + 1);
            else if (Array.IndexOf(s_mails, thing) is >= 0 and var worn)
                mail = Math.Max(mail, worn + 1);
            else if (thing == Thing.ProgressiveShield)
                moreShields++;
            else if (thing == Thing.ProgressiveMail)
                moreMails++;
            else if (thing is not (Thing.Bow or Thing.SilverBow or Thing.SilverArrows or Thing.ProgressiveBow or Thing.ProgressiveBowAlt or Thing.TitansMitts or Thing.PowerGlove
                or Thing.ProgressiveGlove or Thing.GoldenSword or Thing.TemperedSword or Thing.MasterSword or Thing.FighterSword or Thing.ProgressiveSword or Thing.MagicUpgrade14
                or Thing.MagicUpgrade12 or Thing.TriforcePiece))
                throw new NotSupportedException($"one cannot start with {item.Name}");
        }
        save[0x35a] = Grown(shield, moreShields, 3, _world.Difficulty.Shields);
        save[0x35b] = Grown(mail, moreMails, 2, _world.Difficulty.Armors);

        save[0x343] = Math.Min(save[0x343], bombs);
        save[0x377] = Math.Min(save[0x377], arrows);
        Write(0x180034, bombs, arrows);
        Write(0x180046, save[0x360], save[0x361]);
        if (save[0x359] > 0)
            Write(0x180043, save[0x359]);
        Write(0x183000, save.AsSpan(SaveStart));
        Write(0x271a6, save.AsSpan(SaveStart, Shown));
    }

    // One more each time, as far as the pool goes.
    private static int Grown(int has, int more, int best, int most)
    {
        for (; more > 0 && has < best; more--)
            if (has + 1 <= most)
                has++;
        return has;
    }
}
