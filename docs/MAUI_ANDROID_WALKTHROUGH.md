# .NET MAUI Android Walkthrough App – Tremont Cube City

## Concept

A standalone Android app (built with .NET MAUI) that lets the user walk through a simplified 3D cube reconstruction of Tremont, Illinois — same real-world data and coordinate system as the Minecraft pack, but without requiring Minecraft.

Goal: first-person walkthrough of streets and landmarks built from colored cubes (Minecraft-style), using the same 1 m = 1 unit scale and real footprints/POIs.

## Why MAUI

- Single C# codebase, native Android (and optional iOS later)
- Good enough 3D via:
  - **Preferred:** embed a lightweight engine (Silk.NET / OpenGL ES, or a MAUI-friendly wrapper)
  - **Simpler start:** scene graph of instanced cubes + camera (custom or third-party)
  - Alternative: export glTF/voxel mesh from the same pipeline and load in a viewer

## Shared data with Minecraft project

Reuse:

| Asset | Source |
|-------|--------|
| Coordinate origin & transform | Same SW corner → (0,0,0), East=+X, North=+Z |
| Building footprints | Microsoft Building Footprints GeoJSON |
| Roads | TIGER centerlines (or simplified polylines) |
| Landmark positions | `data/pois_exact.json` (already in repo) |
| Material / color rules | Schools blue, churches purple, civic red/cyan, commercial yellow, residential light gray |

Export a compact binary or JSON “city pack” once from the Python pipeline:

```json
{
  "origin": {"lat": 40.512, "lon": -89.510},
  "buildings": [ {"minX":..,"maxX":..,"minZ":..,"maxZ":..,"h":2,"type":"school"}, ... ],
  "roads": [ [[x,z],...], ... ],
  "pois": [ {"name":"...","x":..,"z":..,"type":"..."}, ... ]
}
```

## App structure (suggested)

```
TremontWalk/
  TremontWalk.csproj          # MAUI Android target
  Platforms/Android/
  Data/
    CityPack.json or .bin     # pre-baked Tremont geometry
  Services/
    CityLoader.cs
    CoordTransform.cs         # same math as Python
  Rendering/
    CubeMesh.cs / VoxelWorld.cs
    FirstPersonCamera.cs
  Views/
    WalkPage.xaml + code-behind (or pure C# GL view)
  Models/
    Building, RoadSegment, POI
```

## Core features (MVP)

1. Load city pack on start
2. First-person camera (touch look + virtual joystick or tilt)
3. Render buildings as solid colored boxes (1–2 units high by type)
4. Render roads as flat dark strips
5. Floating name labels or billboards at POI locations when near
6. Simple collision (AABB vs building boxes) so you can’t walk through walls
7. Optional minimap (top-down of footprint outlines)

## Rendering approach options

**A. Pure MAUI + Skia / custom (easiest prototype)**  
Top-down or very simple pseudo-3D. Good for UI proof, weak for true walkthrough.

**B. OpenGL ES via Silk.NET or similar in MAUI**  
Instanced cube rendering. Real first-person. Recommended path for “cubes like Minecraft”.

**C. Embed a small engine**  
Godot / Unity as library is heavier; possible but overkill for this scope.

**D. Pre-generate a glTF scene of the whole town**  
Load with a MAUI 3D viewer control. Fast to implement if export pipeline exists.

## Suggested first milestone

1. MAUI Android project + empty GL surface
2. Load `pois_exact.json` + a few hard-coded building boxes around downtown
3. First-person camera that can walk the main streets (Pearl / Sampson area)
4. Color cubes by type + name labels when close
5. Later: full Microsoft footprint mesh + road ribbons

## Relation to Minecraft pack

Same geography, same data, different client:

- Minecraft = full game + creative rebuild + multiplayer potential
- MAUI app = lightweight dedicated walkthrough, no Minecraft install required, shareable APK

Both can be driven from the same Python generation pipeline that emits:
- `.mcfunction` batches for Bedrock
- `CityPack.json` / binary for the MAUI app

## Next concrete steps when you want to start coding

1. `dotnet new maui -n TremontWalk`
2. Add Android target only for speed
3. Drop in `data/pois_exact.json`
4. Implement CoordTransform + a handful of test cubes at the High School / Library / Fire coordinates
5. First-person camera + touch controls

I can scaffold the MAUI project structure and shared C# transform class in this repo (or a sibling repo) whenever you say go.
