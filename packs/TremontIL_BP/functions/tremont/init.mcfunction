# Tremont IL 1:1 – init pipeline (vanilla blocks)
# Origin: SW (-89.510, 40.512) → (0, -60, 0)
# Run: /function tremont/init
tellraw @a {"rawtext":[{"text":"§eTremont IL: starting build pipeline..."}]}
function tremont/terrain_base
function tremont/boundary_outline
function tremont/roads_core
function tremont/buildings_foundations
function tremont/buildings_walls
function tremont/buildings_roofs
function tremont/pois_markers
tellraw @a {"rawtext":[{"text":"§aTremont core landmarks placed. Walk to Library ~1566 1513"}]}
