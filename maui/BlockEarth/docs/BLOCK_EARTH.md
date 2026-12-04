# Block Earth — Google Earth, but Minecraft blocks

## Vision

A MAUI app that feels like **Google Earth** for navigation and scale, but the world is built from **Minecraft-style cubes**.

- Zoom from continental view → city → street level
- Real geography (lat/lon) under a simple projection
- Cities are **packs** of buildings/roads as solid boxes
- **Auto-load every city pack** the app ships with (or downloads)
- **Start location** is user-settable (city, POI, or lat/lon)

Not a full planetary voxel Minecraft clone. Sparse cube cities on a map, streamed in chunks.

## Two camera modes

| Mode | Feel | Use |
|------|------|-----|
| **Orbit / map** | Google Earth | Browse, pick a city, fly in |
| **Walk** | Minecraft FP | Street-level after you drop in |

MVP: **Walk** + city/POI start picker. Orbit next.

## Global coordinate space

City packs keep **local metric coords** (same as Tremont Minecraft pipeline).

On load, each pack is placed into a **shared world frame** (Web Mercator–style meters from a global origin near Illinois).

Chunk keys are global: `floor(worldX / 64), floor(worldZ / 64)`.

Multiple cities auto-merge: any pack can contribute solids to the same chunk if it intersects.

## Auto-load all cities

On startup:

1. Scan `CityPacks/**/*.json`
2. `CityRegistry.LoadAll()` registers every pack
3. `MultiCityChunkBuilder` queries **all** packs per chunk
4. No manual “load Tremont” — start location only chooses where you appear

## Start location

```csharp
StartLocation.FromCity("tremont-il")
StartLocation.FromPoi("tremont-il", "library")
StartLocation.FromLatLon(40.526, -89.488)
StartLocation.FromWorldMeters(x, y, z)
```

## Core types

- `CityRegistry` — auto-load all packs
- `WorldProjection` — local → global meters
- `StartLocation` / `StartLocationResolver`
- `MultiCityChunkBuilder` — all cities → one chunk
- `ChunkManager` — stream like Minecraft
- `BlockEarthApp` — session: init, GoTo, TickChunks

## Implementation order

1. Registry + start resolver (done in stubs)
2. MAUI project + Walk page
3. Cube renderer + camera + touch
4. City list / “Go to…” UI
5. Second city pack to prove merge
6. Optional map/orbit overview
