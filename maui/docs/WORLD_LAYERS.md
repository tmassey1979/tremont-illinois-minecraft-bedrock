# World layers — Tremont → Earth topography → roads → cities

Build order matches how the world is stored and streamed.

```
Layer 4  City detail     buildings, POIs, local roads   (Tremont first, then more)
Layer 3  Regional roads  TIGER / OSM highways           (sparse polylines)
Layer 2  Topography      global elevation               (heightmap tiles)
Layer 1  Base (optional) low-poly Earth shell
         ─────────────────────────────────────────────
         Chunk stream only materializes what’s near the camera
```

## Phase 0 — Finish Tremont (now)

- Auto-load all city packs under `CityPacks/`
- Configurable start location (pack spawn / POI / x,z / lat,lon)
- ChunkManager 64 m tiles, buildings + local roads + ground
- First-person walk of Tremont

## Phase 1 — Global topography only

No buildings yet. Earth as elevation under a projected metric frame.

**Public DEM sources:** SRTM / NASADEM / Copernicus (~30 m), ETOPO/GEBCO (coarser + bathymetry).

**Chunks:** each `(cx,cz)` samples a heightmap tile; mesh = terrain grid. Only near-camera tiles in RAM.

**LOD:** near = full grid; mid = coarser; far = skirt so the horizon isn’t empty.

## Phase 2 — Roads on topography

OSM / TIGER polylines snapped to terrain height; thin road ribbons in chunks.

## Phase 3 — More cities

Same CityPack JSON as Tremont. ChunkBuilder merges: terrain + roads + all packs that touch the chunk.

## Auto-load + start location

```csharp
var packs = await CityRegistry.LoadAllAsync("CityPacks");
StartLocation.FromPackSpawn("tremont-il");
StartLocation.FromPoi("Tremont District Public Library");
StartLocation.FromCoords(1566, 2, 1513);
StartLocation.FromLatLon(40.526, -89.487);
```

## Projection

- MVP: regional ENU per pack (Tremont SW → origin)
- Earth topo: projected meters (e.g. equirectangular or Web Mercator)
- Spherical ECEF later if needed

## Shared pipeline

OSM/TIGER/DEM → Python → Minecraft mcfunctions + CityPack JSON + terrain tiles

## Sequence

1. Tremont complete (detail + auto-load + start)
2. Terrain under Tremont, then expand tiles
3. Road layer (Illinois → wider)
4. Next city packs
5. Horizon LOD for “rest of Earth”
