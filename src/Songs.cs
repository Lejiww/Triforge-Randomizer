using Triforge.Api;

namespace Randomizer;

/// <summary>
/// The music as the two randomizers' ROMs have it (music.asm, msu.asm): by places, Kakariko's always there, the bunny's in
/// the world that is not Link's; and a music pack's own recordings for the dungeons, their bosses and the worlds. (Out of
/// a room: Entrances.Song.)
/// </summary>
internal static class Songs
{
    private const int Light = 2, Rainy = 3, Bunny = 4, Woods = 5, Village = 7, Dark = 9, DarkMountain = 13;
    private const int DarkWoodsRecording = 15, GanonsTowerUpstairs = 59, LightAfterPedestal = 60, DarkWithCrystals = 61;
    private const RoomId TowerStairs = (RoomId)0x0c, TowerUpstairs = (RoomId)0x6b;
    private static bool s_on, s_loaded;

    public static void Apply(bool on)
    {
        s_on = on;
        Game.Sound.MusicByPlace = Game.Sound.KakarikoMusicStays = on;
        Game.Sound.OverworldMusicAt = on ? (moment, game) => (MusicTrack)At(moment, (int)game) : null;
        Game.Sound.Recordings = on ? track => Recordings((int)track) : null;
        if (s_loaded || !on)
            return;
        s_loaded = true;
        Game.Events.World.RoomEntered.Subscribe(e => Stairs(e.Room.Id));
    }

    private static int Area => Game.Memory.overworld_screen_index;
    private static bool Mountain => (Area | 0x40) is 0x43 or 0x45 or 0x47;
    private static bool AllCrystals => Game.Items.Crystals.All(c => c.Has);
    private static bool PedestalPulled => (Game.World.Areas[AreaId.MasterSwordGrove].Flags & 0x40) != 0;
    private static bool AsBunny => !Game.Items[Equipment.MoonPearl].Has && Game.Rules.World.IsBunnyWorld(Game.World.IsDarkWorld);

    private static int At(MusicMoment moment, int game) => moment switch
    {
        MusicMoment.AreaDissolving => Area is 0x40 or 0x42 or 0x50 or 0x51 && AllCrystals ? 0 : game,
        MusicMoment.MirrorArrival => AfterMirror(),
        MusicMoment.FluteArrival => AfterFlute(),
        MusicMoment.SoldiersAlarm => Game.World.IsIndoors ? 0 : game,
        MusicMoment.ZeldaRescue => 0,
        _ => game,
    };

    // Overworld_FinishMirrorWarp
    private static int AfterMirror()
    {
        if (AsBunny)
            return Bunny;
        if (Area >= 0x40)
            return Area == 0x40 || Mountain ? DarkMountain : Dark;
        return Area == 0 && !PedestalPulled ? Woods : Area == 0x18 ? Village : Light;
    }

    // BirdTravel_LoadTargetAreaMusic
    private static int AfterFlute()
    {
        int song = Area is 0 or 0x18 ? Village : Game.Story.Progress < StoryProgress.ZeldaRescued ? Rainy : Light;
        if (Game.World.IsDarkWorld)
        {
            song = Dark;
            if (Area == 0x70 && (Game.World.Areas[(AreaId)0x70].Flags & 0x20) == 0)
                Game.Sound.PlayAmbient(AmbientSound.HeavyRain);
            else if (Area == 0x43)
            {
                song = AllCrystals ? Dark : DarkMountain;
                Game.Sound.PlayAmbient(AmbientSound.Wind);
            }
            else
                Game.Sound.PlayAmbient(AmbientSound.Stop);
        }
        return AsBunny ? Bunny : song;
    }

    // CheckMusicLoadRequest: the recordings past the game's 34 tracks, each falling back on the game's own
    private static IEnumerable<int> Recordings(int track)
    {
        int dungeon = Game.Memory.cur_palace_index_x2 >> 1;
        bool inside = Game.World.IsIndoors && dungeon is >= 2 and <= 13;
        switch (track)
        {
            case Light when PedestalPulled:
                return new[] { LightAfterPedestal, Light };
            case Dark when AllCrystals:
                return new[] { DarkWithCrystals, Dark };
            case DarkMountain when AllCrystals:
                return new[] { DarkWithCrystals, Dark };
            case DarkMountain when Game.World.IsDarkWorld && Area == 0x40:
                return new[] { DarkWoodsRecording, DarkMountain };
            case 16 when inside && dungeon == 4:   // (Agahnim's tower; the castle keeps its own)
            case 17 or 22 when inside:
                return new[] { 33 + dungeon, track };
            case 21 when inside:
                return new[] { 45 + dungeon, track };
            default:
                return Array.Empty<int>();
        }
    }

    // SpiralStairsPreCheck, PostCheck: Ganon's Tower, once its big key is found, has its own music upstairs
    private static bool s_upstairs;

    private static void Stairs(RoomId room)
    {
        if (!s_on)
            return;
        if (room == TowerUpstairs && !s_upstairs && Game.World.Dungeons[DungeonId.GanonsTower].HasBigKey && Game.Sound.HasRecording(GanonsTowerUpstairs))
        {
            s_upstairs = true;
            Game.Sound.PlayMusic((MusicTrack)GanonsTowerUpstairs);
        }
        else if (room == TowerStairs && s_upstairs)
        {
            s_upstairs = false;
            if ((int)Game.Sound.LastMusic == GanonsTowerUpstairs)
                Game.Sound.PlayMusic(MusicTrack.DarkWorldDungeon);
        }
    }
}
