using BlockEarth.Data;

namespace BlockEarth.World;

public sealed class StartLocationResolver
{
    readonly CityRegistry _registry;
    readonly WorldProjection _proj;

    public StartLocationResolver(CityRegistry registry, WorldProjection proj)
    {
        _registry = registry;
        _proj = proj;
    }

    public (float X, float Y, float Z) Resolve(StartLocation start)
    {
        switch (start.Kind)
        {
            case StartLocationKind.WorldMeters:
                return (start.WorldX ?? 0, start.WorldY ?? 2, start.WorldZ ?? 0);

            case StartLocationKind.LatLon:
            {
                var (wx, wz) = _proj.LatLonToWorld(start.Lat!.Value, start.Lon!.Value);
                return ((float)wx, start.WorldY ?? 2f, (float)wz);
            }

            case StartLocationKind.CitySpawn:
            {
                var pack = RequireCity(start.CityId);
                var (x, z) = _proj.LocalToWorld(pack, pack.Spawn.X, pack.Spawn.Z);
                return (x, pack.Spawn.Y, z);
            }

            case StartLocationKind.Poi:
            {
                var pack = RequireCity(start.CityId);
                var poi = pack.Pois.FirstOrDefault(p =>
                    p.Name.Equals(start.PoiNameOrId, StringComparison.OrdinalIgnoreCase) ||
                    p.Type.Equals(start.PoiNameOrId, StringComparison.OrdinalIgnoreCase));
                if (poi is null)
                    throw new InvalidOperationException($"POI '{start.PoiNameOrId}' not found in {pack.Id}");
                var (x, z) = _proj.LocalToWorld(pack, poi.X, poi.Z);
                return (x, 2f, z);
            }

            default:
                throw new ArgumentOutOfRangeException();
        }
    }

    CityPack RequireCity(string? id)
    {
        if (string.IsNullOrWhiteSpace(id))
            throw new InvalidOperationException("City id required");
        return _registry.Get(id) ?? throw new InvalidOperationException($"Unknown city '{id}'");
    }
}
