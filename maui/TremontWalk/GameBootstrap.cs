namespace TremontWalk.World;

/// <summary>
/// Startup: load every city pack, resolve start pose, create chunk stream.
/// </summary>
public sealed class GameBootstrap
{
    public CityRegistry Cities { get; private set; } = null!;
    public ChunkManager Chunks { get; private set; } = null!;
    public WorldPose Start { get; private set; }
    public ChunkBuilder Builder { get; private set; } = null!;

    public async Task InitializeAsync(
        string cityPacksRoot,
        StartMode startMode = StartMode.Default,
        string? startPackId = null,
        string? startPoi = null,
        float? startX = null,
        float? startY = null,
        float? startZ = null,
        double? startLat = null,
        double? startLon = null,
        ITerrainSource? terrain = null)
    {
        Cities = await CityRegistry.LoadAllAsync(cityPacksRoot);
        Builder = new ChunkBuilder(Cities, chunkSize: 64, terrain: terrain ?? new FlatTerrain());
        Chunks = new ChunkManager(64, Builder.Build);

        Start = startMode switch
        {
            StartMode.PackSpawn when startPackId is not null
                => StartLocation.FromPackSpawn(Cities, startPackId),
            StartMode.Poi when startPoi is not null
                => StartLocation.FromPoi(Cities, startPoi),
            StartMode.Coords when startX is not null && startY is not null && startZ is not null
                => StartLocation.FromCoords(startX.Value, startY.Value, startZ.Value),
            StartMode.LatLon when startLat is not null && startLon is not null
                => StartLocation.FromLatLon(Cities, startLat.Value, startLon.Value),
            _ => StartLocation.Default(Cities)
        };

        Chunks.Update(Start.X, Start.Z);
    }
}

public enum StartMode { Default, PackSpawn, Poi, Coords, LatLon }
