# Tremont, Illinois – 1:1 Minecraft Bedrock reconstruction
# Origin: SW corner of village boundary → MC (0, -60, 0)
# Data: Census TIGER roads, Microsoft footprints, Nominatim POIs

# Stage 1 – Terrain
function tremont/terrain_base

# Stage 2 – Real roads (TIGER)
function tremont/roads_tiger_01
function tremont/roads_tiger_02
function tremont/roads_tiger_03
function tremont/roads_tiger_04
function tremont/roads_tiger_05
function tremont/roads_tiger_06
function tremont/roads_tiger_07
function tremont/roads_tiger_08

# Stage 3 – Buildings (material-aware)
function tremont/buildings_foundations
function tremont/buildings_walls
function tremont/buildings_roofs
function tremont/buildings_details

# Stage 4 – Boundary
function tremont/boundary_outline

# Stage 5 – POI markers + priority signage
function tremont/pois_markers
function tremont/pois_signage

tellraw @a {"rawtext":[{"text":"§aTremont IL build complete – roads, ~1144 buildings, landmarks & signage"}]}
tellraw @a {"rawtext":[{"text":"§7See docs/command_block_labels.md for interactive name labels"}]}
