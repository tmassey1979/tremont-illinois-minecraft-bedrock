namespace BlockEarth.World;

/// <summary>
/// Minecraft-style streaming: only chunks near the camera exist.
/// </summary>
public sealed class ChunkManager
{
    public int ChunkSize { get; }
    public int ViewRadius { get; set; } = 3;

    readonly Dictionary<ChunkCoord, Chunk> _loaded = new();
    readonly Func<ChunkCoord, Chunk> _buildChunk;

    public ChunkManager(int chunkSize, Func<ChunkCoord, Chunk> buildChunk)
    {
        ChunkSize = chunkSize;
        _buildChunk = buildChunk;
    }

    public IReadOnlyDictionary<ChunkCoord, Chunk> Loaded => _loaded;

    public void Update(float playerWorldX, float playerWorldZ)
    {
        int pcx = (int)Math.Floor(playerWorldX / ChunkSize);
        int pcz = (int)Math.Floor(playerWorldZ / ChunkSize);

        var needed = new HashSet<ChunkCoord>();
        for (int dx = -ViewRadius; dx <= ViewRadius; dx++)
        for (int dz = -ViewRadius; dz <= ViewRadius; dz++)
            needed.Add(new ChunkCoord(pcx + dx, pcz + dz));

        foreach (var key in _loaded.Keys.ToList())
        {
            if (!needed.Contains(key))
                _loaded.Remove(key);
        }

        foreach (var key in needed)
        {
            if (!_loaded.ContainsKey(key))
                _loaded[key] = _buildChunk(key);
        }
    }
}
