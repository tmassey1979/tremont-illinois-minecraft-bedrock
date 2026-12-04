# EarthBlocks — Google Earth, but Minecraft cubes

## Product

A walkable / flyable **block world of the real Earth**.

- Far away: simplified planet / region (like Google Earth overview)
- Near a city pack: buildings and roads appear as solid cubes (Minecraft-style)
- Streamed in **chunks** so memory stays bounded
- **Auto-loads every city pack** the app ships or downloads
- **Start location** is configurable (city, POI, or lat/lon)

Not a full 1 m voxel planet. Sparse real data + cubes only where packs exist.

## Experience

1. App starts → loads all city packs from `CityPacks/`
2. User (or settings) picks start: e.g. "Tremont Library", "Peoria", or lat/lon
3. Camera spawns there (or flies in from altitude)
4. Walk / look like Minecraft; chunks stream in around you
5. Optional later: zoom out to a simple globe, then drop back into blocks

## Auto-load

On launch, `CityRegistry.LoadAll(packsFolder)` registers every `*.json`.  
`MultiPackChunkBuilder` merges solids from **all** packs into each chunk AABB.

## Start location

Modes: `Poi` | `Pack` | `LatLon` | `Xyz`  
Resolved by `StartLocationResolver` against loaded packs. Default: Tremont Library POI.

## Rendering ladder

| Distance | What you see |
|----------|----------------|
| Continent | Simple map / city dots (phase 2) |
| Region | Low slabs |
| Street | Full building boxes + roads (MVP) |

MVP = street-level chunk stream + auto cities + settable start.
