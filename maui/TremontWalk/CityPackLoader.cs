using System.Text.Json;
using TremontWalk.World;

namespace TremontWalk.Data;

public static class CityPackLoader
{
    static readonly JsonSerializerOptions Opts = new() { PropertyNameCaseInsensitive = true };

    public static async Task<CityPack> LoadAsync(Stream stream)
    {
        var pack = await JsonSerializer.DeserializeAsync<CityPack>(stream, Opts)
                   ?? throw new InvalidDataException("Invalid city pack");
        return pack;
    }

    public static async Task<CityPack> LoadFromFileAsync(string path)
    {
        await using var fs = File.OpenRead(path);
        return await LoadAsync(fs);
    }

    /// <summary>Build one chunk's solids from pack data that intersects the chunk AABB.</summary>
    public static Chunk BuildChunk(CityPack pack, ChunkCoord coord)
    {
        var chunk = new Chunk(coord, pack.ChunkSize);
        int x0 = chunk.WorldMinX, z0 = chunk.WorldMinZ;
        int x1 = x0 + pack.ChunkSize, z1 = z0 + pack.ChunkSize;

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

        chunk.Solids.Add(new BoxSolid(x0, -0.05f, z0, x1, 0, z1, "ground"));
        return chunk;
    }
}
