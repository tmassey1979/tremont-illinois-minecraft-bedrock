# TremontWalk / EarthCube — MAUI Chunked City Viewer

## Goal

A .NET MAUI app that walks a Minecraft-style cube world of real cities.

- Load **any number of cities** as data packs
- Optionally merge them into one continuous coordinate space
- Stream the world in **chunks** (load near the camera, unload far away)
- Scale path: one town → region → theoretically planetary (with heavy LOD / sparse data)

Tremont, IL is City Pack #0 and the proof of concept.

## Why chunking

At 1 m ≈ 1 unit, only neighbors of the player should exist as meshes — same idea as Minecraft.

## Coordinate system (shared with Minecraft project)

```
Origin (Tremont pack):
  SW corner (-89.510, 40.512) → (0, 0, 0)
  East = +X, North = +Z, up = +Y
  1 unit = 1 meter
```

MVP: one active city at a time. Later: merge packs into one `WorldSpace`.

## Chunk model

- **Size:** 64 × 64 units (configurable)
- **Key:** `(cx, cz)` where `worldX = cx * Size + localX`
- **Load:** chunks within ViewRadius of the player
- **Unload:** outside radius (with small hysteresis)

Each chunk holds solid boxes (buildings, roads, ground) and builds a mesh on load.

## City pack format

See `maui/CityPacks/Tremont/tremont-il.json`. Same numbers as the Minecraft `/fill` pipeline — one generator can emit both.

## App structure

```
TremontWalk/
  Data/     CityPack, Loader
  World/    Chunk, ChunkManager
  Rendering/  CubeBatchRenderer, Camera
  Input/    TouchLook, VirtualJoystick
  Views/    WalkPage
```

## Implementation order

1. MAUI Android project + empty walk page
2. Load Tremont JSON
3. ChunkManager + box meshes for visible chunks
4. First-person camera + touch controls
5. Stream chunks while walking
6. Menu: switch / load another city pack
7. Optional: merge packs into one space

## Earth scale (later)

Only regions with imported city packs exist as cubes. Empty space is a cheap plane. ChunkManager + disk/cloud streaming keeps memory bounded.
