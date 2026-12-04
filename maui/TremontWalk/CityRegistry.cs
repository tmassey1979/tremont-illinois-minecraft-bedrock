using TremontWalk.Data;

namespace TremontWalk.World;

/// <summary>
/// Discovers and holds every city pack under CityPacks/.
/// All packs are loaded at startup; start location is chosen separately.
/// </summary>
public sealed class CityRegistry
{
    private readonly List<CityPack> _packs = new();
    public IReadOnlyList<CityPack> Packs => _packs;

    public static async Task<CityRegistry> LoadAllAsync(string cityPacksRoot)
    {
        var reg = new CityRegistry();
        if (!Directory.Exists(cityPacksRoot))
            return reg;

        foreach (var path in Directory.EnumerateFiles(cityPacksRoot, "*.json", SearchOption.AllDirectories))
        {
            try
            {
                var pack = await CityPackLoader.LoadFromFileAsync(path);
                reg._packs.Add(pack);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Skip pack {path}: {ex.Message}");
            }
        }
        return reg;
    }

    public CityPack? GetById(string id) =>
        _packs.FirstOrDefault(p => p.Id.Equals(id, StringComparison.OrdinalIgnoreCase));

    public PoiDto? FindPoi(string name) =>
        _packs.SelectMany(p => p.Pois)
              .FirstOrDefault(p => p.Name.Contains(name, StringComparison.OrdinalIgnoreCase));
}
