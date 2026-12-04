# MAUI now, Unity later

## Shared layer (do not fork)

| Asset | Role |
|-------|------|
| `CityPacks/**/*.json` | All map geometry + POIs + spawn |
| `docs/CITY_PACK_FORMAT.md` | Schema contract |

Both engines should **only** read this JSON. No duplicated map tables in C#.

## MAUI (current)

Load packs → chunk stream → cube meshes → phone walk.

## Unity (later)

1. Copy `CityPacks/` → `Assets/StreamingAssets/CityPacks/`
2. Start from `UnityCityPackLoad.cs.example`
3. AABB → `PrimitiveType.Cube`
4. Optional same chunk grid

## Keep out of the pack file

Unity meshes/prefabs, MAUI types, Minecraft commands — those stay in each client.
