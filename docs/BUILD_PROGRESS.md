# Build Progress – Blocks First

Textures deferred. Current focus: real vanilla-block placement.

## What runs now (`/function tremont/init`)

1. **terrain_base** – grass/dirt plate under core (X 1100–1900, Z 1300–1800)
2. **boundary_outline** – gold_block rectangle for extent
3. **roads_core** – gray_concrete stubs near library / Pearl / fire
4. **buildings_foundations** – cobblestone floors at exact POI coords
5. **buildings_walls** – hollow shells (brick / stone_bricks / etc.) + door gaps + glass windows
6. **buildings_roofs** – stone / dark_oak / oak roofs
7. **pois_markers** – colored concrete pillars + banners

## Landmark sizes (blocks ≈ meters)

| Building | Center (X,Z) | Footprint | Wall material |
|----------|--------------|-----------|---------------|
| High School | 1191, 1699 | 60×40×8 | brick |
| Elementary | 1755, 1513 | 45×30×6 | brick |
| Methodist | 1492, 1666 | 24×18×10 | stone_bricks |
| Baptist | 1674, 1591 | 22×16×9 | stone_bricks |
| Library | 1566, 1513 | 28×20×6 | brick |
| Post Office | 1627, 1601 | 18×14×5 | smooth_stone |
| Fire Dept | 1626, 1417 | 30×22×6 | red_concrete |
| Perdue's | 1579, 1554 | 16×12×4 | terracotta |

## Still next

- Full TIGER road polylines
- Microsoft building footprints mass placement
- Sidewalks, parks, more residential shells

## How to test in Bedrock

1. Import BP
2. Creative world, cheats on
3. `/function tremont/init`
4. Teleport: `/tp @s 1566 -55 1513` (library)
