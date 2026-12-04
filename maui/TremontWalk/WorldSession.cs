using TremontWalk.Data;
using TremontWalk.Input;
using TremontWalk.Rendering;
using TremontWalk.World;

namespace TremontWalk;

/// <summary>
/// One play session: camera, controls, chunk stream, CPU meshes.
/// Call Tick(dt) every frame from the MAUI/GL view.
/// </summary>
public sealed class WorldSession
{
    public AppBootstrap Boot { get; }
    public FirstPersonCamera Camera { get; } = new();
    public TouchControls Touch { get; } = new();
    public Dictionary<ChunkCoord, float[]> ChunkMeshes { get; } = new();

    public WorldSession(AppBootstrap boot)
    {
        Boot = boot;
        var s = boot.Start;
        Camera.SetPosition(s.X, Math.Max(s.Y, 1.7f), s.Z);
    }

    public void Tick(float dt)
    {
        Camera.AddLook(Touch.LookDeltaX, Touch.LookDeltaY);
        Camera.Move(Touch.MoveX, Touch.MoveZ, dt);
        Touch.EndFrame();

        Boot.Chunks?.Update(Camera.X, Camera.Z);
        RebuildDirtyMeshes();
    }

    void RebuildDirtyMeshes()
    {
        if (Boot.Chunks == null) return;
        var loaded = Boot.Chunks.Loaded;
        foreach (var key in ChunkMeshes.Keys.ToList())
        {
            if (!loaded.ContainsKey(key))
                ChunkMeshes.Remove(key);
        }
        foreach (var (coord, chunk) in loaded)
        {
            if (ChunkMeshes.ContainsKey(coord)) continue;
            ChunkMeshes[coord] = CubeMeshBuilder.Build(chunk.Solids, CubeMeshBuilder.DefaultPalette);
            chunk.MeshBuilt = true;
        }
    }
}
