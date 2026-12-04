using BlockEarth.Data;

namespace BlockEarth.World;

/// <summary>
/// Builds a global chunk by querying ALL auto-loaded city packs.
/// </summary>
public sealed class MultiCityChunkBuilder
{
    readonly CityRegistry _registry;
    readonly WorldProjection _proj;
    readonly int _chunkSize;

    public MultiCityChunkBuilder(CityRegistry registry, WorldProjection proj, int chunkSize = 64)
    {
        _registry = registry;
        _proj = proj;
        _chunkSize = chunkSize;
    }

    public Chunk Build(ChunkCoord coord)
    {
        var chunk = new Chunk(coord, _chunkSize);
        float x0 = chunk.WorldMinX, z0 = chunk.WorldMinZ;
        float x1 = x0 + _chunkSize, z1 = z0 + _chunkSize;

        foreach (var pack in _registry.All)
        {
            foreach (var b in pack.Buildings)
            {
                var (minX, minZ, maxX, maxZ) = _proj.BuildingWorldAabb(pack, b);
                if (maxX < x0 || minX >= x1 || maxZ < z0 || minZ >= z1) continue;
                chunk.Solids.Add(new BoxSolid(minX, 0, minZ, maxX, b.Height, maxZ, b.Type));
            }

            foreach (var r in pack.Roads)
            {
                var (ax, az) = _proj.LocalToWorld(pack, r.X0, r.Z0);
                var (bx, bz) = _proj.LocalToWorld(pack, r.X1, r.Z1);
                float minX = Math.Min(ax, bx), maxX = Math.Max(ax, bx);
                float minZ = Math.Min(az, bz), maxZ = Math.Max(az, bz);
                if (Math.Abs(maxX - minX) < 1) { minX -= 1; maxX += 1; }
                if (Math.Abs(maxZ - minZ) < 1) { minZ -= 1; maxZ += 1; }
                if (maxX < x0 || minX >= x1 || maxZ < z0 || minZ >= z1) continue;
                chunk.Solids.Add(new BoxSolid(minX, 0, minZ, maxX, 0.15f, maxZ, r.Type));
            }
        }

        chunk.Solids.Add(new BoxSolid(x0, -0.05f, z0, x1, 0, z1, "ground"));
        return chunk;
    }
}
