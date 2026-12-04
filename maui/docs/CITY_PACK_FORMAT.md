# City Pack format (engine-agnostic)

Single source of truth for **MAUI EarthBlocks** and a future **Unity** client.

## Design rules

1. **JSON only** — no engine types in the file.
2. **Meters** — 1 unit = 1 meter.
3. **Y-up** — X = east, Y = up, Z = north (same as Minecraft project).
4. **Local origin per pack** — `origin.lat` / `origin.lon` is (0,0,0) for that pack.
5. **Axis-aligned boxes** for MVP buildings — easy in MAUI and Unity cubes.
6. **Versioned** — `formatVersion` so loaders can evolve.

## pack.json (canonical)

```json
{
  "formatVersion": 1,
  "id": "tremont-il",
  "name": "Tremont, Illinois",
  "origin": { "lat": 40.512, "lon": -89.510 },
  "chunkSize": 64,
  "materials": { "school": "#8B4513", "road": "#2F2F2F" },
  "buildings": [
    { "id": "library", "min": [1552, 0, 1503], "max": [1580, 6, 1523], "material": "library" }
  ],
  "roads": [
    { "id": "main-ew", "min": [1400, 0, 1510], "max": [1801, 0.15, 1517], "material": "road" }
  ],
  "pois": [
    { "id": "poi-library", "name": "Tremont District Public Library", "position": [1566, 0, 1513], "type": "library" }
  ],
  "spawn": { "position": [1566, 1.7, 1513], "yaw": 0 }
}
```

`min` / `max` / `position` are `[x,y,z]` in pack-local meters.

## MAUI

`CityPackLoader` → DTOs → chunk solids. Auto-load every pack under `CityPacks/`.

## Unity (later)

1. `StreamingAssets/CityPacks/`
2. Deserialize same JSON
3. Each building: cube at center, scale = max - min
4. Same chunk streaming around the player

See `docs/UnityCityPackLoad.cs.example` and `docs/PORTABILITY.md`.
