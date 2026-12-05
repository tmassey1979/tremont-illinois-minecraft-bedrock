# Tremont pack data

## Buildings — full Microsoft footprints

**Source:** Illinois DNR statewide building footprints (Microsoft AI polygons)

Query bbox: `-89.505, 40.510, -89.465, 40.545` (Tremont area)

- **1264** building polygons → axis-aligned boxes in pack meters
- Origin: lat 40.512, lon -89.510 (same as Minecraft project)
- Heights estimated from footprint area (4–8 m)
- Material heuristic: small residential, larger commercial/civic
- Landmark boxes (school, library, fire, etc.) kept as named overlays

Raw export also saved in project artifacts as `tremont_ms_buildings.geojson` and full pack `tremont-il-full.json`.

Part files under `CityPacks/tremont-buildings-*.json` + `tremont-roads-*.json` are loaded via `buildingParts` / `roadParts` in the core pack.

## Roads

OpenStreetMap highways for the same bbox (~1615 AABB segments).

## POIs

Verified: library, schools, churches, fire, post office, Perdue's.
