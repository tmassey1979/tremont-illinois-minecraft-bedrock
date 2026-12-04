# EarthBlocks (MAUI)

Google Earth–style exploration that becomes **Minecraft cubes** at street level.

## Features (`maui/TremontWalk`)

- Auto-load **all** city packs from `CityPacks/`
- Configurable **start** (POI, pack, lat/lon, xyz)
- **Chunk streaming** (64×64) around the camera
- Multi-pack merge into one block world
- First-person camera + split touch controls
- CPU mesh builder (pos+color) ready for GL upload

## Bootstrap

```csharp
var boot = new AppBootstrap
{
    StartConfig = new StartLocationConfig
    {
        Mode = StartMode.Poi,
        Poi = "Tremont District Public Library"
    }
};
await boot.InitializeAsync(packsPath);
var session = new WorldSession(boot);

// each frame:
session.Tick(dt);
// draw session.ChunkMeshes with your renderer
```

## Add another city

Drop `CityPacks/your-city.json` (same schema as Tremont). Auto-loads on launch.

Minecraft Bedrock pack remains under `packs/` — same geography, different client.
