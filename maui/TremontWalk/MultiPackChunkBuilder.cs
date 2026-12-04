using TremontWalk.World;

namespace TremontWalk.Data;

/// <summary>
/// Builds a chunk by merging solids from ALL loaded city packs
/// that intersect the chunk (all cities auto-present in the block world).
/// </summary>
public sealed class MultiPackChunkBuilder
{
    private readonly CityRegistry _registry;
    private readonly int _chunkSize;

    public MultiPackChunkBuilder(CityRegistry registry, int chunkSize = 64)
    {
        _registry = registry;
        _chunkSize = chunkSize;
    }

    public int ChunkSize => _chunkSize;

    public Chunk Build(ChunkCoord coord)
    {
        var chunk = new Chunk(coord, _chunkSize);
        int x0 = chunk.WorldMinX, z0 = chunk.WorldMinZ;
        int x1 = x0 + _chunkSize, z1 = z0 + _chunkSize;

        foreach (var pack in _registry.All)
        {
            foreach (var b in pack.Buildings)
            {
                if (b.MaxX < x0 || b.MinX >= x1 || b.MaxZ < z0 || b.MinZ >= z1) continue;
                chunk.Solids.Add(new BoxSolid(
                    b.MinX, 0, b.MinZ,
                    b.MaxX + 1, b.Height, b.MaxZ + 1,
                    b.Type));
            }

            foreach (var r in pack.Roads)
            {
                int minX = Math.Min(r.X0, r.X1), maxX = Math.Max(r.X0, r.X1);
                int minZ = Math.Min(r.Z0, r.Z1), maxZ = Math.Max(r.Z0, r.Z1);
                if (maxX < x0 || minX >= x1 || maxZ < z0 || minZ >= z1) continue;
                chunk.Solids.Add(new BoxSolid(minX, 0, minZ, maxX + 1, 0.15f, maxZ + 1, r.Type));
            }
        }

        chunk.Solids.Add(new BoxSolid(x0, -0.05f, z0, x1, 0, z1, "ground"));
        return chunk;
    }
}
