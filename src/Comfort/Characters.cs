using Randomizer.Looks;
using Triforge.Api;

namespace Randomizer;

/// <summary>The characters the player has: the files of the mod's Characters folder (<see cref="CharacterFile.Kinds"/>), read as they are needed.</summary>
internal sealed class Characters
{
    private readonly ModContext _ctx;
    private readonly Dictionary<string, (LinkSprite Look, string Problem)> _read = new(StringComparer.OrdinalIgnoreCase);
    private List<string> _files;

    public Characters(ModContext ctx) => _ctx = ctx;

    private string Folder => _ctx.PathOf("Characters");

    /// <summary>The files, by name.</summary>
    public IReadOnlyList<string> Files => _files ??= Directory.Exists(Folder)
        ? Directory.GetFiles(Folder).Where(f => CharacterFile.Kinds.Contains(Path.GetExtension(f).ToLowerInvariant())).Select(Path.GetFileName).OrderBy(f => f, StringComparer.OrdinalIgnoreCase).ToList()
        : new List<string>();

    // The game's own Link as the files hold him: his picture, his four palettes, his gloves.
    private static byte[] Link()
    {
        var link = Game.Graphics.Link.Original;
        return [.. link.Sheet, .. link.Palette, .. link.Gloves.SelectMany(BitConverter.GetBytes)];
    }

    /// <summary>A character as the game draws it; null, and why, when its file holds none.</summary>
    public static LinkSprite Look(string name, byte[] bytes, out string problem)
    {
        problem = "";
        try
        {
            var c = CharacterFile.Read(name, bytes, Link());
            return new LinkSprite(c.Sheet, c.Palette, new[] { BitConverter.ToUInt16(c.Gloves, 0), BitConverter.ToUInt16(c.Gloves, 2) }) { Name = c.Name, Author = c.Author };
        }
        catch (InvalidDataException ex)
        {
            problem = ex.Message;
            return null;
        }
    }

    /// <summary>The character of a file, null when it is gone or holds none.</summary>
    public LinkSprite Of(string file) => Read(file).Look;
    /// <summary>Why a file is no character ("": it is one).</summary>
    public string ProblemOf(string file) => Read(file).Problem;

    private (LinkSprite Look, string Problem) Read(string file)
    {
        if (string.IsNullOrEmpty(file) || file != Path.GetFileName(file))
            return (null, "");
        if (_read.TryGetValue(file, out var read))
            return read;
        try
        {
            string path = Path.Combine(Folder, file);
            if (new FileInfo(path).Length > CharacterFile.MostBytes)
                throw new IOException("it is too large");
            var look = Look(file, File.ReadAllBytes(path), out string problem);
            read = (look, problem);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { read = (null, ex is FileNotFoundException or DirectoryNotFoundException ? "it is no longer there" : ex.Message); }
        if (read.Problem.Length > 0)
            _ctx.LogWarning($"Characters/{file}: {read.Problem}");
        return _read[file] = read;
    }

    /// <summary>Keeps a character's file with the others; returns its name there (another file of this name and other contents stays).</summary>
    public string Add(string name, byte[] bytes)
    {
        Directory.CreateDirectory(Folder);
        name = string.Concat(Path.GetFileName(name).Split(Path.GetInvalidFileNameChars()));
        string stem = Path.GetFileNameWithoutExtension(name), kind = Path.GetExtension(name);
        for (int n = 2; File.Exists(Path.Combine(Folder, name)) && !File.ReadAllBytes(Path.Combine(Folder, name)).AsSpan().SequenceEqual(bytes); n++)
            name = $"{stem} ({n}){kind}";
        File.WriteAllBytes(Path.Combine(Folder, name), bytes);
        _read.Remove(name);
        _files = null;
        return Files.FirstOrDefault(f => f.Equals(name, StringComparison.OrdinalIgnoreCase)) ?? name;
    }

    public void Remove(string file)
    {
        File.Delete(Path.Combine(Folder, file));
        _read.Remove(file);
        _files = null;
    }

    /// <summary>Files put in the folder since are seen.</summary>
    public void Refresh() => _files = null;
}
