# Tremont, Illinois – 1:1 Minecraft Bedrock Reconstruction

Geographically accurate, explorable reconstruction of the Village of Tremont, Illinois (Tazewell County) in Minecraft Bedrock Edition.

**Goal:** Walk around in Minecraft and recognize real Tremont streets, neighborhoods, landmarks, and building footprints.

## Coordinate System

| Minecraft | Real-world |
|-----------|------------|
| Origin (0, -60, 0) | Southwest corner of Tremont incorporated boundary |
| +X | East |
| -X | West |
| +Z | North |
| -Z | South |
| 1 block | ≈ 1 meter |
| Y = -60 | Base ground level (mapped from real elevation) |

## Data Sources (no invented streets)

- **Roads:** U.S. Census TIGER/Line (Tazewell County, clipped to Tremont)
- **Building footprints:** Microsoft Building Footprints via Illinois State Water Survey / ArcGIS (~1,144 buildings)
- **POIs / landmarks:** OpenStreetMap via Nominatim (schools, churches, library, post office, fire station, parks)
- **Boundary:** Census / OSM relation for Village of Tremont
- **Elevation (planned):** USGS 3DEP
- **Optional denser tags:** Geofabrik Illinois extract (script provided)

## Pack Contents

- `packs/TremontIL_BP/` – Behavior pack with staged `.mcfunction` files
- `function tremont/init` – Runs the full build sequence

### Stages (run via `/function tremont/init`)

1. Terrain base
2. TIGER roads (split into 8 functions for command limits)
3. Buildings (foundations → walls → roofs → details) with material rules
4. Boundary outline
5. POI markers + priority business/landmark signage

## Material Rules

| Type | Wall | Notes |
|------|------|-------|
| Residential | white / light_gray terracotta | Typical houses |
| Schools | brick | Tremont High, Elementary, Junior High |
| Churches | stone_bricks | Methodist, Baptist, Apostolic Christian |
| Civic | red_terracotta | Fire station, library, post office |
| Commercial | smooth_stone + glass | Downtown storefronts |
| Gas / convenience | yellow_concrete | Casey’s, Tremont Oil |

## Priority Landmarks (signage + command-block labels)

- Tremont High School, Elementary, Junior High
- United Methodist, Baptist, Apostolic Christian churches
- Public Library, Post Office, Fire Department
- Cullinan Park, City Park
- Perdue’s Grill, Jack’s Cafe, Beecham’s Market, Casey’s, Tremont Gallery

See `docs/command_block_labels.md` for exact coordinates and ready-to-paste `tellraw` commands.

## Installation (Bedrock)

1. Download or clone this repo.
2. Import `packs/TremontIL_BP` (or the packaged `.mcpack` when available) into Minecraft Bedrock.
3. Create a new flat or void world (or use an existing creative world).
4. Enable the behavior pack.
5. Run: `/function tremont/init`
6. Optional: Place command blocks from `docs/command_block_labels.md` for interactive name labels.

**Note:** Full generation produces many thousands of `/fill` and `/setblock` commands. Run in Creative, and be patient; the functions are split to stay under Bedrock limits.

## Generation Pipeline (Python)

The original pipeline lived in `src/` and produced:

- Clipped GeoJSON for roads and buildings
- Coordinate transform (lat/lon → Minecraft X/Z)
- Staged `.mcfunction` files

Key scripts / notes are under `scripts/` and `docs/`.

### Geofabrik Illinois extract (optional denser OSM)

```bash
wget https://download.geofabrik.de/north-america/us/illinois/illinois-latest.osm.pbf
./scripts/clip_geofabrik_illinois.sh illinois-latest.osm.pbf
```

Requires `osmium` or `osmconvert`.

## Status & Limitations

- Roads and ~1,144 building footprints are based on real public data.
- Building heights are estimated (1–2 stories by footprint size).
- Fine facade detail is approximated (1 m/block scale limit).
- Commercial names use banners + markers; full custom text needs command blocks or resource-pack signs.
- Elevation is currently a flat base; USGS 3DEP integration is planned.
- Some commercial POIs are sparse in OSM for this small town.

## License / Attribution

- OpenStreetMap data © OpenStreetMap contributors (ODbL)
- TIGER/Line: U.S. Census Bureau
- Microsoft Building Footprints: Microsoft / public use via ISWS
- This pack and generation code: MIT (see LICENSE)

## Repo

https://github.com/tmassey1979/tremont-illinois-minecraft-bedrock

Built for accuracy over approximation. Contributions and local improvements welcome.
