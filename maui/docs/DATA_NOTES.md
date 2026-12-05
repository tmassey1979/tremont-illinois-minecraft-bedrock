# Tremont geographic data

## Full Microsoft building footprints — acquired

| Field | Value |
|-------|--------|
| Source | IL DNR statewide buildings (Microsoft AI) |
| API | `geoservices3.dnr.illinois.gov/.../statewide_building_footprints` |
| BBox | `-89.505,40.510,-89.465,40.545` |
| Count | **1264** polygons |
| Local file | `artifacts/tremont-il-full.json` (complete city pack) |
| Raw GeoJSON | `artifacts/tremont_ms_buildings.geojson` |

Conversion: each polygon → AABB in meters from origin `(40.512, -89.510)`. Heights 4–8 m from area. Materials by size.

## OSM roads

**1615** highway segment boxes from Overpass for the same bbox.

## Repo pack vs full pack

GitHub `CityPacks/tremont-il.json` currently holds landmarks + POIs for a reliable APK.  
**All footprints** are in the project artifact **`tremont-il-full.json`** — swap that file into `CityPacks/` (or merge) for the full town, then rebuild the APK.

## Landmarks

Library, schools, churches, fire, post, Perdue's — verified POI centers.
