using TremontWalk.Data;

namespace TremontWalk.World;

/// <summary>
/// Builds a chunk from all layers: terrain (optional) + roads + every loaded city pack.
/// </summary>
public sealed class ChunkBuilder
{
    private readonly CityRegistry _cities;
    private readonly ITerrainSource? _terrain;
    private readonly int _chunkSize;

    public ChunkBuilder(CityRegistry cities, int chunkSize = 64, ITerrainSource? terrain = null)
    {
        _cities = cities;
        _chunkSize = chunkSize;
        _terrain = terrain;
    }

    public Chunk Build(ChunkCoord coord)
    {
        var chunk = new Chunk(coord, _chunkSize);
        int x0 = chunk.WorldMinX, z0 = chunk.WorldMinZ;
        int x1 = x0 + _chunkSize, z1 = z0 + _chunkSize;

        if (_terrain is not null)
            _terrain.FillChunkHeights(chunk);
        else
            chunk.Solids.Add(new BoxSolid(x0, -0.05f, z0, x1, 0, z1, "ground"));

        foreach (var pack in _cities.Packs)
        {
            foreach (var b in pack.Buildings)
            {
                if (b.MaxX < x0 || b.MinX >= x1 || b.MaxZ < z0 || b.MinZ >= z1) continue;
                float baseY = _terrain?.SampleHeight((b.MinX + b.MaxX) * 0.5f, (b.MinZ + b.MaxZ) * 0.5f) ?? 0f;
                chunk.Solids.Add(new BoxSolid(
                    b.MinX, baseY, b.MinZ,
                    b.MaxX + 1, baseY + b.Height, b.MaxZ + 1,
                    b.Type));
            }

            foreach (var r in pack.Roads)
            {
                int minX = Math.Min(r.X0, r.X1), maxX = Math.Max(r.X0, r.X1);
                int minZ = Math.Min(r.Z0, r.Z1), maxZ = Math.Max(r.Z0, r.Z1);
                if (maxX < x0 || minX >= x1 || maxZ < z0 || minZ >= z1) continue;
                float baseY = _terrain?.SampleHeight((minX + maxX) * 0.5f, (minZ + maxZ) * 0.5f) ?? 0f;
                chunk.Solids.Add(new BoxSolid(minX, baseY, minZ, maxX + 1, baseY + 0.15f, maxZ + 1, r.Type));
            }
        }

        return chunk;
    }
}

public interface ITerrainSource
{
    float SampleHeight(float worldX, float worldZ);
    void FillChunkHeights(Chunk chunk);
}

public sealed class FlatTerrain : ITerrainSource
{
    public float SampleHeight(float worldX, float worldZ) => 0f;
    public void FillChunkHeights(Chunk chunk)
    {
        int x0 = chunk.WorldMinX, z0 = chunk.WorldMinZ;
        chunk.Solids.Add(new BoxSolid(x0, -0.05f, z0, x0 + chunk.Size, 0, z0 + chunk.Size, "ground"));
    }
}
