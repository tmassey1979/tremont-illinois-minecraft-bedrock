# Data Sources & Validation

## Confirmed sources used

| Layer | Source | Notes |
|-------|--------|-------|
| Roads | U.S. Census TIGER/Line (Tazewell Co. FIPS 17179) | Clipped to Tremont bbox |
| Building footprints | Microsoft Building Footprints (via ISWS / ArcGIS) | ~1,144 features inside Tremont |
| POIs / landmarks | OpenStreetMap (Nominatim) | Schools, churches, library, post, fire, parks |
| Boundary | Census / OSM administrative | Village of Tremont incorporated area |
| Elevation sample | OpenElevation / planned USGS 3DEP | Currently flat base at Y=-60 |

## Tremont BBox (approx)

- South: 40.512
- West: -89.510
- North: 40.538
- East: -89.465

## Geofabrik Illinois extract

```
https://download.geofabrik.de/north-america/us/illinois/illinois-latest.osm.pbf
```

Clip with the provided script for denser amenity/shop tags.

## Missing / estimated

- Exact building heights and floor counts (estimated 1–2 stories)
- Fine facade details, exact window layouts, awnings
- Dense commercial POI tagging (small town, sparse OSM)
- Full DEM terrain (flat base currently)
- Sidewalks and parking lots (not yet generated from data)

Do not invent roads or move buildings. Prefer real data or mark as approximate.
