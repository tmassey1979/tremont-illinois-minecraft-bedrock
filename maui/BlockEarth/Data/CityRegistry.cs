using System.Text.Json;

namespace BlockEarth.Data;

/// <summary>
/// Auto-loads every city pack found under CityPacks (embedded or file system).
/// </summary>
public sealed class CityRegistry
{
    static readonly JsonSerializerOptions JsonOpts = new()
    {
        PropertyNameCaseInsensitive = true
    };

    readonly Dictionary<string, CityPack> _packs = new(StringComparer.OrdinalIgnoreCase);

    public IReadOnlyCollection<CityPack> All => _packs.Values;
    public int Count => _packs.Count;

    public CityPack? Get(string id) =>
        _packs.TryGetValue(id, out var p) ? p : null;

    public void Register(CityPack pack)
    {
        if (string.IsNullOrWhiteSpace(pack.Id))
            throw new ArgumentException("City pack must have an Id");
        _packs[pack.Id] = pack;
    }

    public async Task LoadAllFromDirectoryAsync(string directory, bool recursive = true)
    {
        if (!Directory.Exists(directory)) return;

        var option = recursive ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly;
        foreach (var path in Directory.EnumerateFiles(directory, "*.json", option))
        {
            await using var fs = File.OpenRead(path);
            var pack = await JsonSerializer.DeserializeAsync<CityPack>(fs, JsonOpts);
            if (pack is null || string.IsNullOrWhiteSpace(pack.Id)) continue;
            Register(pack);
        }
    }

    public async Task LoadAllFromManifestAsync(IEnumerable<string> resourceNames, Func<string, Stream?> open)
    {
        foreach (var name in resourceNames)
        {
            if (!name.EndsWith(".json", StringComparison.OrdinalIgnoreCase)) continue;
            if (name.IndexOf("CityPacks", StringComparison.OrdinalIgnoreCase) < 0) continue;

            await using var stream = open(name);
            if (stream is null) continue;
            var pack = await JsonSerializer.DeserializeAsync<CityPack>(stream, JsonOpts);
            if (pack is null || string.IsNullOrWhiteSpace(pack.Id)) continue;
            Register(pack);
        }
    }
}
