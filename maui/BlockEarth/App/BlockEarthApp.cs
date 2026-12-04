using BlockEarth.Data;
using BlockEarth.World;

namespace BlockEarth.App;

/// <summary>
/// Session: auto-load all cities, set start, stream chunks like Minecraft.
/// Wire from MAUI startup / WalkPage.
/// </summary>
public sealed class BlockEarthApp
{
    public CityRegistry Registry { get; } = new();
    public WorldProjection Projection { get; } = new();
    public ChunkManager Chunks { get; private set; } = null!;
    public StartLocationResolver StartResolver { get; private set; } = null!;

    public float PlayerX { get; set; }
    public float PlayerY { get; set; } = 2;
    public float PlayerZ { get; set; }

    public async Task InitializeAsync(
        string? cityPacksDirectory,
        IEnumerable<string>? embeddedResourceNames,
        Func<string, Stream?>? openEmbedded,
        StartLocation? start = null)
    {
        if (cityPacksDirectory is not null)
            await Registry.LoadAllFromDirectoryAsync(cityPacksDirectory);

        if (embeddedResourceNames is not null && openEmbedded is not null)
            await Registry.LoadAllFromManifestAsync(embeddedResourceNames, openEmbedded);

        if (Registry.Count == 0)
            throw new InvalidOperationException("No city packs loaded. Add JSON under CityPacks/.");

        var builder = new MultiCityChunkBuilder(Registry, Projection, chunkSize: 64);
        Chunks = new ChunkManager(64, builder.Build);
        StartResolver = new StartLocationResolver(Registry, Projection);

        start ??= StartLocation.FromCity(Registry.All.First().Id);
        var (x, y, z) = StartResolver.Resolve(start);
        PlayerX = x;
        PlayerY = y;
        PlayerZ = z;

        Chunks.Update(PlayerX, PlayerZ);
    }

    public void GoTo(StartLocation start)
    {
        var (x, y, z) = StartResolver.Resolve(start);
        PlayerX = x;
        PlayerY = y;
        PlayerZ = z;
        Chunks.Update(PlayerX, PlayerZ);
    }

    public void TickChunks() => Chunks.Update(PlayerX, PlayerZ);
}
