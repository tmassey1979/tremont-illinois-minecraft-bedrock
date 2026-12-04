namespace TremontWalk.Data;

public sealed class CityRegistry
{
    private readonly List<CityPack> _packs = new();
    private readonly Dictionary<string, CityPack> _byId = new(StringComparer.OrdinalIgnoreCase);

    public IReadOnlyList<CityPack> All => _packs;
    public CityPack? Get(string id) => _byId.TryGetValue(id, out var p) ? p : null;

    public void Register(CityPack pack)
    {
        if (_byId.ContainsKey(pack.Id)) return;
        _packs.Add(pack);
        _byId[pack.Id] = pack;
    }

    public async Task LoadAllAsync(string packsRoot)
    {
        if (!Directory.Exists(packsRoot)) return;
        foreach (var file in Directory.EnumerateFiles(packsRoot, "*.json", SearchOption.AllDirectories))
        {
            try
            {
                var pack = await CityPackLoader.LoadFromFileAsync(file);
                if (string.IsNullOrEmpty(pack.Id))
                    pack.Id = Path.GetFileNameWithoutExtension(file);
                Register(pack);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Skip pack {file}: {ex.Message}");
            }
        }
    }

    public (CityPack pack, PoiDto poi)? FindPoi(string name)
    {
        foreach (var pack in _packs)
        {
            var poi = pack.Pois.FirstOrDefault(x =>
                x.Name.Equals(name, StringComparison.OrdinalIgnoreCase)
                || x.Name.Contains(name, StringComparison.OrdinalIgnoreCase));
            if (poi != null) return (pack, poi);
        }
        return null;
    }
}
