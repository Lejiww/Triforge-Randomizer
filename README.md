# Randomizer (beta)

**A fan-made mod for [Triforge](https://github.com/Lejiww/Triforge), with no link to Nintendo, nor to alttpr.com or Archipelago. It holds no
file of the game: no ROM, no music, no map.**

The randomizers of [alttpr.com](https://alttpr.com) and [Archipelago](https://archipelago.gg), in Triforge: the items of the game are
shuffled among all its places, by rules that keep the game possible to finish. Each game file keeps its own seed. You play alone, or
online with others.

It is a beta: whole games were played with it, but it is large and still young. Save often, and do not use it yet for a race that counts.

## Get it

In Triforge's launcher, on the **Browse** page. It needs Triforge 1.0.8 or newer, and your own copy of the game, as Triforge itself.

## Use it

Start a **new game file**: the mod asks what it plays, a seed you make, a seed you open, or the original game. The file keeps it for good.
The [player's guide](https://github.com/Lejiww/Triforge-mods/blob/main/RANDOMIZER.md) says the rest: the settings, the files it opens,
playing online, the tracker, the known limits.

## The Internet

Nothing is asked of the Internet until you allow it. Then, only for what you choose:

- `https://alttpr.com`: a seed you ask by its link or its code, the list of the characters;
- `https://alttpr-assets.s3.us-east-2.amazonaws.com/`: the file of a character of that list;
- the Archipelago server whose address you give: your player's name, its password if it has one, and what happens in that game.

A game with friends on Triforge's own server goes through Triforge's multiplayer.

## Build it

On Windows, with the .NET SDK 9 or newer and Triforge on your computer:

```
git clone https://github.com/Lejiww/Triforge-Randomizer
cd Triforge-Randomizer
dotnet build
```

The first build asks where your Triforge is, and makes its own copy of it in `.triforge`. Then `dotnet run` plays the game with the mod, and
`dotnet publish -p:PublishProfile=Triforge` makes the mod's `.tfmod` file, in `.triforge\Packages`.

| In `src/` | What it does |
|---|---|
| `RandomizerMod.cs` and the files beside it | the seed played in the game: its items, places, shops, bosses, enemies, entrances, texts, goals |
| `Options/` | the settings of each randomizer, their codes, the players' files (YAML) and the Customizer's |
| `Makers/`, `Gen/` | the generators: `Gen/Alttpr/` follows alttpr.com, `Gen/Archipelago/` Archipelago; the files in `Gen/` itself are the mod's first one, kept for the codes already given |
| `Seeds/`, `Roms/` | reads a seed, whoever made it, from any of its files: `.json`, spoiler, `.zip`, patches, a randomized ROM. No ROM is ever written |
| `Online/`, `OnlineGame.cs`, `MultiworldPlay.cs`, `MultiworldServer.cs` | a game on an Archipelago server, a game between players of Triforge |
| `Tracking/`, `Tracker.cs` | the tracker: what was seen, and where one can go |
| `Looks/`, `Comfort/` | colors, sounds, Link's characters, what the player sets once for all the seeds |
| `Screens/` | the menus, for the controller, the keyboard, the mouse and the fingers |

What the generators need of the game (its rooms, its enemies, its tables) is read from the player's own copy while it runs.

A bug, an idea: the [Discord server](https://discord.gg/kHYyqwqM4s), or the issues of this repository. Give the seed's code or file.

## Credits and licenses

The mod is under the MIT license, see [LICENSE](LICENSE). Its generators are ported to C# from these programs, under the MIT license too:
[ALttP: Randomizer](https://github.com/sporchia/alttp_vt_randomizer), the
[Entrance Randomizer](https://github.com/cassidoxa/ALttPEntranceRandomizer), [Enemizer](https://github.com/Zarby89/Enemizer),
[Archipelago](https://github.com/ArchipelagoMW/Archipelago) and its [beta by Alchav](https://github.com/Alchav/Archipelago),
[z3randomizer](https://github.com/KatDevsGames/z3randomizer) and [Prando](https://github.com/zeh/prando). Their authors and the texts of
their licenses are in [Package/LICENSES.txt](Package/LICENSES.txt). The sentences the seeds put in the game are theirs, a few of them
reworded. None of them answers for this mod: please do not report its faults to them.
