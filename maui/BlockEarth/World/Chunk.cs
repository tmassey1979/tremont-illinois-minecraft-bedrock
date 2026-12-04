namespace BlockEarth.World;

public readonly record struct ChunkCoord(int Cx, int Cz);

public sealed class Chunk
{
    public ChunkCoord Coord { get; }
    public int Size { get; }
    public List<BoxSolid> Solids { get; } = new();
    public bool MeshBuilt { get; set; }

    public Chunk(ChunkCoord coord, int size)
    {
        Coord = coord;
        Size = size;
    }

    public float WorldMinX => Coord.Cx * Size;
    public float WorldMinZ => Coord.Cz * Size;
}

public readonly record struct BoxSolid(
    float MinX, float MinY, float MinZ,
    float MaxX, float MaxY, float MaxZ,
    string Material);
