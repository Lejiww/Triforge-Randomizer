using Randomizer.Board;
using Triforge.Api;

namespace Randomizer.Boards;

using Box = Randomizer.Board.Box;
using Looks = Randomizer.Board.Looks;

/// <summary>What the previews show where the game, the cameras and the chat will be.</summary>
internal static class BoardExample
{
    public const string Game = "example-game";

    /// <summary>The game's picture as it is now: the previews show it in its place.</summary>
    public static BoardPicture OfTheGame()
    {
        var seen = Triforge.Api.Game.Graphics.ReadGamePicture();
        return new(seen.Width, seen.Height, Array.ConvertAll(seen.GetPixels(), c => c | 0xff000000u));
    }

    /// <param name="wide">The game's picture: its width for a height of 1.</param>
    public static Action<Pen, Box, string> Of(float wide) => (p, b, what) =>
    {
        if (what is "" or "The other game")
        {
            // (all of the place, what goes beyond is cut)
            float h = Math.Max(b.H, b.W / wide), w = h * wide;
            p.Rect(b, Ink.Black);
            p.Image(Game, new(b.Cx - w / 2, b.Cy - h / 2, w, h), what.Length == 0 ? Tint.Full : Tint.Gray);
            return;
        }
        p.Rect(b, new Paint(new Ink(0x47, 0x53, 0x5f), new Ink(0x20, 0x26, 0x2c)));
        float side = Math.Min(b.W, b.H);
        if (what == "Chat")
        {
            Ink[] inks = [0xEE8888, 0x88EE88, 0x8888EE, 0xEEEE88, 0x88EEEE];
            float line = Math.Clamp(side / 12, 14, 30);
            int k = 0;
            for (float y = b.Bottom - line; y > b.Y + line * 0.3f; y -= line, k++)
            {
                p.Rect(new(b.X + line * 0.5f, y, line * (1.6f + k % 3 * 0.5f), line * 0.42f), inks[k % 5].Fade(0.6f), 3);
                p.Rect(new(b.X + line * (2.5f + k % 3 * 0.5f), y, Math.Min(b.W - line * 4.6f, line * (4 + k * 7 % 9)), line * 0.42f), Ink.White.Fade(0.28f), 3);
            }
            return;
        }
        if (what == "Empty place")
        {
            p.Line(b.X, b.Y, b.Right, b.Bottom, 2, Ink.White.Fade(0.2f));
            p.Line(b.X, b.Bottom, b.Right, b.Y, 2, Ink.White.Fade(0.2f));
            return;
        }
        Ink someone = new(0x7b, 0x88, 0x94);
        p.Disc(b.Cx, b.Y + b.H * 0.42f, side * 0.17f, someone);
        p.Rect(new(b.Cx - side * 0.34f, b.Y + b.H * 0.42f + side * 0.22f, side * 0.68f, side), someone, side * 0.3f);
    };

    // ---- a small scene that shows one setting -------------------------------------------------------------------------
    private static readonly HashSet<string> s_eight = ["bow", "boomerang", "hookshot", "fireRod", "lamp", "hammer", "boots", "sword"];

    /// <summary>A setting the player sees before choosing: its picker shows each value drawn.</summary>
    public static bool Has(string key) => key is "scene" or "design" or "color" or "cells" or "frame" or "edge" or "heading" or "font" or "clock" or "dungeons" or "order" or "motion";

    /// <summary>What shows that setting best: the whole scene, or only the block it changes.</summary>
    public static (Scene Scene, Looks Looks) Of(BoardSetup setup, string key)
    {
        static Scene One(Block block, float w = 640, float h = 360, string words = null) =>
            new("", "", "", SceneUse.Window, [new Part(block, new(16, 16, w - 32, h - 32)) { Words = words }]) { Width = w, Height = h };
        var looks = setup.Looks;
        var few = looks with { Hidden = Cases.All.Select(c => c.Id).Where(id => !s_eight.Contains(id)).ToHashSet(), Order = SlotOrder.Race };
        return key switch
        {
            "cells" => (One(Block.Items, words: ""), few),
            "motion" => (One(Block.Items, words: ""), few),
            "order" => (One(Block.Items, words: ""), looks),
            "frame" => (One(Block.Camera), looks),
            "edge" or "heading" or "font" => (One(Block.Items, 560, 315), few),
            "clock" => (One(Block.Clock, 480, 160), looks),
            "dungeons" => (One(Block.Dungeons, words: ""), looks),
            _ => (setup.Scene, looks),
        };
    }

    /// <summary>Something has just been found, for a preview of its movement.</summary>
    public static BoardState Moving(BoardState state, double clock)
    {
        float t = (float)(clock % 2.2 / Motions.Lasts);
        return t >= 1 ? state : state with { Fresh = new Dictionary<string, float> { ["hookshot"] = t, ["fireRod"] = t, ["boots"] = t }, Have = Plus(state.Have, "hookshot", "fireRod", "boots") };
    }

    private static Dictionary<string, int> Plus(IReadOnlyDictionary<string, int> have, params string[] more)
    {
        var all = new Dictionary<string, int>(have);
        foreach (string id in more)
            all[id] = Math.Max(1, all.GetValueOrDefault(id));
        return all;
    }
}
