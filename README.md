<img src="Package/icon.png" alt="Randomizer" width="128">

# Randomizer (beta)

**A fan-made mod for [Triforge](https://github.com/Lejiww/Triforge), with no link to Nintendo, nor to alttpr.com or Archipelago. It holds no
file of the game: no ROM, no music, no map.**

The randomizers of [alttpr.com](https://alttpr.com) and [Archipelago](https://archipelago.gg), in Triforge: the items of the game are
shuffled among all its places, by rules that keep the game possible to finish. Each game file keeps its own seed. You play alone, or
online with others.

It is a beta: whole games were played with it, but it is large and still young. Save often, and do not use it yet for a race that counts.

- **Two randomizers**: ALttPR, with its presets and its Customizer, and Archipelago, with all its settings for A Link to the Past.
- **Much more than the items**: entrances, bosses, enemies, shops, keys and prizes can be shuffled too. Standard, Open, Inverted and Retro.
- **The pots too**: an item of the seed may be under any of the 802 pots of the world, or only under those you choose. A star shows each one left.
- **Their files open here**: seeds, spoilers, patches and settings; a seed of alttpr.com by its link. Yours are saved in the same formats.
- **Online**: a game of Archipelago, with players of other games too.
- **A tracker**: the map of what is left. It knows only what you have seen, and answers "Where can I go?".
- **Your trackers while you play**: round the game, in a window of their own or in your stream, with a place for your camera. 34 scenes, 43 designs,
  each part of them yours to change.
- **Comfort**: heart color, menu speed, fewer flashes, shuffled colors and sounds, characters to play instead of Link.
- **Every screen** is used with a controller, a keyboard, a mouse or the fingers.

**Everything is explained in the [wiki](https://github.com/Lejiww/Triforge-Randomizer/wiki).**

## Get it

In Triforge's launcher, on the **Browse** page. It needs Triforge 1.15.0 or newer, and your own copy of the game, as Triforge itself.
[Installation](https://github.com/Lejiww/Triforge-Randomizer/wiki/Installation)

## First steps

1. Start a **new game file**. The mod asks what it plays: a seed, or **Original game**.
2. Choose **New seed**, then **ALttPR**.
3. Choose the preset **Beginner**, then **Make and play**.

The file keeps its seed for good; your other files keep theirs. While you play, the tracker opens with the left trigger, with `Tab`, or with a
tap on the counter at the top right.

The whole of it, with the buttons: [First seed](https://github.com/Lejiww/Triforge-Randomizer/wiki/First-Seed).

## The settings in short

| Card | Among its settings |
|---|---|
| **ALttPR** | World state, goal, crystals asked, dungeon items, pots, entrances, bosses, enemies, swords, item pool, hints, glitches, spoiler, race. Six presets, and a seed of the day |
| **Archipelago** | The same kinds of settings, and shops, timers, bees and traps, keys in pots, items kept in your own world. Nearly every one can be left to chance |

In the options of the game, tab **MODS**, **Randomizer** holds your seeds, the tracker, your trackers, the comfort and the online game.

| To know | Page of the wiki |
|---|---|
| How a seed is made, the presets, the codes | [Making a seed](https://github.com/Lejiww/Triforge-Randomizer/wiki/Making-a-Seed) |
| Every setting, its choices, its default | [ALttPR](https://github.com/Lejiww/Triforge-Randomizer/wiki/ALttPR-Settings), [the Customizer](https://github.com/Lejiww/Triforge-Randomizer/wiki/Customizer), [Archipelago](https://github.com/Lejiww/Triforge-Randomizer/wiki/Archipelago-Settings) |
| The pots of the whole world | [Pots](https://github.com/Lejiww/Triforge-Randomizer/wiki/Pots) |
| The files it opens and saves | [Opening and sharing seeds](https://github.com/Lejiww/Triforge-Randomizer/wiki/Opening-and-Sharing-Seeds) |
| A game with others, step by step | [Playing online](https://github.com/Lejiww/Triforge-Randomizer/wiki/Playing-Online) |
| The map of what is left | [Tracker](https://github.com/Lejiww/Triforge-Randomizer/wiki/Tracker) |
| What you have, round the game or in your stream | [My trackers](https://github.com/Lejiww/Triforge-Randomizer/wiki/My-Trackers), [Trackers for streamers](https://github.com/Lejiww/Triforge-Randomizer/wiki/Trackers-for-Streamers) |
| What changes in the game | [While you play](https://github.com/Lejiww/Triforge-Randomizer/wiki/While-You-Play) |
| Hearts, colors, sounds, characters | [Looks and comfort](https://github.com/Lejiww/Triforge-Randomizer/wiki/Looks-and-Comfort) |
| What it does not do | [Known limits](https://github.com/Lejiww/Triforge-Randomizer/wiki/Known-Limits) |
| Something is wrong | [Questions and problems](https://github.com/Lejiww/Triforge-Randomizer/wiki/Questions-and-Problems) |
| What another mod can read of the seed | [For mod authors](https://github.com/Lejiww/Triforge-Randomizer/wiki/For-Mod-Authors) |
| What each version brought | [Versions](https://github.com/Lejiww/Triforge-Randomizer/wiki/Versions) |

A bug, an idea: the [Discord server](https://discord.gg/kHYyqwqM4s), or the
[issues](https://github.com/Lejiww/Triforge-Randomizer/issues) of this repository. Give the seed's code or file.

## The Internet

Nothing is asked of the Internet until you allow it. Then, only for what you choose:

- `https://alttpr.com`: a seed you ask by its link or its code, the list of the characters;
- `https://alttpr-assets.s3.us-east-2.amazonaws.com/`: the file of a character of that list;
- the Archipelago server whose address you give: your player's name, its password if it has one, and what happens in that game.

A game between Triforge players goes through Triforge's own Multiplayer mod, which is not released yet.

## Build it

You need the .NET SDK 9 or newer and Triforge 1.15.0 or newer on your computer (Windows, Linux or macOS):

```
git clone https://github.com/Lejiww/Triforge-Randomizer
cd Triforge-Randomizer
dotnet build
```

The first build asks where your Triforge is, and makes its own copy of it in `.triforge`. Then `dotnet run` plays the game with the mod, and
`dotnet publish -p:PublishProfile=Triforge` makes the mod's `.tfmod` file, in `.triforge/Packages`.
[Building from source](https://github.com/Lejiww/Triforge-Randomizer/wiki/Building-from-Source) says the rest.

| In `src/` | What it does |
|---|---|
| `RandomizerMod.cs` and the files beside it | the seed played in the game: its items, places, shops, bosses, enemies, entrances, texts, goals |
| `Options/` | the settings of each randomizer, their codes, the players' files (YAML) and the Customizer's |
| `Makers/`, `Gen/` | the generators: `Gen/Alttpr/` follows alttpr.com, `Gen/Archipelago/` Archipelago; the files in `Gen/` itself are the mod's first one, kept for the codes already given |
| `Seeds/`, `Roms/` | reads a seed, whoever made it, from any of its files: `.json`, spoiler, `.zip`, patches, a randomized ROM. No ROM is ever written |
| `Online/`, `OnlineGame.cs`, `MultiworldPlay.cs`, `MultiworldServer.cs` | a game on an Archipelago server, a game between players of Triforge |
| `Tracking/`, `Tracker.cs` | the tracker: what was seen, and where one can go |
| `Board/`, `Boards/` | the trackers shown while one plays: their scenes, designs and blocks; then round the game, in a window, on a page |
| `Looks/`, `Comfort/` | colors, sounds, Link's characters, what the player sets once for all the seeds |
| `Screens/` | the menus, for the controller, the keyboard, the mouse and the fingers |

What the generators need of the game (its rooms, its enemies, its tables) is read from the player's own copy while it runs.

## Credits and licenses

The mod is under the MIT license, see [LICENSE](LICENSE). Its generators are ported to C# from these programs, under the MIT license too:

| Program | By |
|---|---|
| [ALttP: Randomizer](https://github.com/sporchia/alttp_vt_randomizer) | sporchia |
| [A Link to the Past Entrance Randomizer](https://github.com/cassidoxa/ALttPEntranceRandomizer) | LLCoolDave; kept by cassidoxa |
| [Enemizer](https://github.com/Zarby89/Enemizer) | Zarby89 |
| [Archipelago](https://github.com/ArchipelagoMW/Archipelago) | LLCoolDave, LegendaryLinux, CaitSith2, Berserker66 |
| [A Link to the Past Beta](https://github.com/Alchav/Archipelago) for Archipelago | Alchav |
| [z3randomizer](https://github.com/KatDevsGames/z3randomizer) | Equilateral IT |
| [Prando](https://github.com/zeh/prando) | Zeh Fernando |

The draws of [.NET](https://github.com/dotnet/runtime) and of [CPython](https://github.com/python/cpython), and the Mersenne Twister of
Makoto Matsumoto and Takuji Nishimura, are done again as they are there. The texts of all the licenses are in
[Package/LICENSES.txt](Package/LICENSES.txt). The fonts of the trackers come from Google Fonts, none of them changed: who made each, and its license, in
[Package/Fonts/FONTS.txt](Package/Fonts/FONTS.txt).

The sentences the seeds put in the game are theirs, a few of them reworded. None of them answers for this mod: please do not report its
faults to them.

Thank you to the players whose reports and ideas made it better: Aki Iwata, Azzco, Doenbo, DrDiabetus, Ficus117, Greengamer077 and NeoSephiroth.
