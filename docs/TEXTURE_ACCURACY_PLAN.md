# Custom Textures for Accurate Tremont Look

Goal: make the 1:1 reconstruction *feel* like real Tremont — brick schools, stone churches, painted frame houses, asphalt roads, downtown storefronts — instead of generic vanilla terracotta.

## Two approaches (can combine)

### A. Smart use of vanilla blocks (already partly done)
- Schools → `brick` / `stone_bricks`
- Churches → `stone_bricks` / `cobblestone`
- Residential → white / light gray terracotta (stands in for painted siding)
- Roads → `gray_concrete` or `black_concrete` + `stone` edges
- Commercial → `smooth_stone` + glass panes

This is good enough for mass placement and already in the material rules.

### B. Custom resource-pack textures (higher accuracy)
Create a **Resource Pack** (`TremontIL_RP`) that either:

1. **Overrides** selected vanilla textures with Tremont-inspired variants, or  
2. Defines **custom blocks** (`tremont:school_brick`, `tremont:frame_siding`, etc.) used by the generation commands.

Recommended path for accuracy + maintainability: **custom blocks** with dedicated textures, so we never break vanilla worlds and can tune each material independently.

## Material → texture mapping (Tremont-specific)

| Real-world reference              | Custom block ID              | Texture notes                                      | Sound   |
|-----------------------------------|------------------------------|----------------------------------------------------|---------|
| School / civic red brick          | `tremont:school_brick`       | Red-brown brick, slight mortar variation           | stone   |
| Church / older masonry            | `tremont:church_stone`       | Gray stone / limestone look                        | stone   |
| Painted wood / vinyl siding       | `tremont:frame_siding`       | Horizontal clapboard, off-white / light gray       | wood    |
| Downtown brick storefront         | `tremont:storefront_brick`   | Darker commercial brick                            | stone   |
| Asphalt / blacktop road           | `tremont:asphalt`            | Dark gray with subtle aggregate                    | stone   |
| Concrete sidewalk                 | `tremont:sidewalk`           | Light gray concrete, slight texture                | stone   |
| Roof – asphalt shingle            | `tremont:shingle_roof`       | Dark gray / charcoal                               | stone   |
| Roof – metal / commercial         | `tremont:metal_roof`         | Flat gray metal                                    | metal   |
| Glass storefront                  | (use vanilla glass / pane)   | Keep vanilla or tinted                             | glass   |
| Accent trim / white concrete      | vanilla or `tremont:trim`    | Clean white                                        | stone   |

## Texture creation guidelines

- **Resolution:** 16×16 (classic) or 32×32 for slightly sharper look. Stay consistent.
- **Style:** Slightly muted, Midwestern small-town — not high-saturation fantasy.
- **Sources for reference (do not copy copyrighted photos directly):**
  - Google Street View / satellite of Pearl St, Sampson St, school buildings
  - Public domain / CC architectural texture packs
  - Hand-painted or carefully edited generated textures
- **Files needed per block:**
  - `textures/blocks/<name>.png`
  - Optional later: normal / MER maps for RTX

## Resource pack file layout

```
packs/TremontIL_RP/
  manifest.json
  textures/
    terrain_texture.json
    blocks/
      school_brick.png
      church_stone.png
      frame_siding.png
      storefront_brick.png
      asphalt.png
      sidewalk.png
      shingle_roof.png
      metal_roof.png
  texts/
    en_US.lang
```

## Behavior pack side (for custom blocks)

Each custom block needs a definition under `BP/blocks/` using format 1.21.80+ with `minecraft:geometry` and `minecraft:material_instances` pointing at the texture keys registered in `terrain_texture.json`.

Then generation scripts emit `tremont:school_brick` instead of plain `brick`.

## Business signage (still important)

Custom block textures help the *buildings*. For names:

- Colored banners (already planned)
- Oak/birch signs
- Command-block `tellraw` labels (exact coords already in repo)

## MAUI cube app parallel

The same logical materials map cleanly to solid cube colors or simple textured quads in the Android walkthrough.

## Implementation order

1. Document this plan
2. Scaffold `TremontIL_RP` + `terrain_texture.json` + placeholder textures
3. Add matching custom block definitions in BP
4. Update generator to emit `tremont:*` block IDs
5. Replace placeholders with hand-tuned 16×16 (or 32×32) textures
6. Optional: sidewalks, road markings, roof variants

## Honest limits

- 1 block ≈ 1 m still means you cannot reproduce exact window spacing or ornate cornices.
- Custom textures give *material identity* (this is a brick school, that is a frame house) which is the biggest accuracy win at this scale.
- Photorealistic façades would require per-building models — far heavier and not needed for “recognize Tremont while walking.”
