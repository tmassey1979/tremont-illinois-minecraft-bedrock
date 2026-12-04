namespace TremontWalk.Data;

public sealed class AppBootstrap
{
    public CityRegistry Registry { get; } = new();
    public StartLocationConfig StartConfig { get; set; } = new();
    public ResolvedStart Start { get; private set; }
    public MultiPackChunkBuilder? ChunkBuilder { get; private set; }
    public World.ChunkManager? Chunks { get; private set; }

    public async Task InitializeAsync(string cityPacksRoot)
    {
        await Registry.LoadAllAsync(cityPacksRoot);
        Start = StartLocationResolver.Resolve(StartConfig, Registry);
        int size = Registry.All.FirstOrDefault()?.ChunkSize ?? 64;
        ChunkBuilder = new MultiPackChunkBuilder(Registry, size);
        Chunks = new World.ChunkManager(size, c => ChunkBuilder.Build(c));
        Chunks.Update(Start.X, Start.Z);
    }
}
