using TremontWalk.World;

namespace TremontWalk.Data;

public sealed class MultiPackChunkBuilder
{
    private readonly CityRegistry _registry;
    public int ChunkSize { get; }

    public MultiPackChunkBuilder(CityRegistry registry, int chunkSize = 64)
    {
        _registry = registry;
        ChunkSize = chunkSize;
    }

    public Chunk Build(ChunkCoord coord)
    {
        var chunk = new Chunk(coord, ChunkSize);
        int x0 = chunk.WorldMinX, z0 = chunk.WorldMinZ;
        int x1 = x0 + ChunkSize, z1 = z0 + ChunkSize;

        foreach (var pack in _registry.All)
        {
            void Add(SolidDto s)
            {
                s.GetAabb(out var ax0, out var ay0, out var az0, out var ax1, out var ay1, out var az1);
                if (ax1 < x0 || ax0 >= x1 || az1 < z0 || az0 >= z1) return;
                chunk.Solids.Add(new BoxSolid(ax0, ay0, az0, ax1, ay1, az1, s.Material));
            }
            foreach (var b in pack.Buildings) Add(b);
            foreach (var r in pack.Roads) Add(r);
        }

        chunk.Solids.Add(new BoxSolid(x0, -0.05f, z0, x1, 0f, z1, "ground"));
        return chunk;
    }
}
