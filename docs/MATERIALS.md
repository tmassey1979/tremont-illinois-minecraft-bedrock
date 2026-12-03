# Building Material Rules

Applied during generation from footprint + nearest POI name hint:

- **School** (name contains school / high / elementary / junior) → brick walls, stone accents, dark oak roof
- **Church / worship** → stone_bricks + cobble accents
- **Civic** (fire, library, post, police) → red_terracotta
- **Gas / oil / station** → yellow_concrete
- **Commercial** (grill, cafe, market, gallery, dental, restaurant, coffee) → smooth_stone + glass panes
- **Default residential** → white_terracotta / light_gray_terracotta, 1–2 stories by area

Windows: glass_pane every ~4 blocks on long faces when footprint allows.
Doors: dark_oak_door on the south-facing side of larger buildings.
Commercial/civic get a colored banner above the door area.
