# Building Material Rules (updated for custom textures)

## Preferred custom blocks (when TremontIL_RP is active)

| Type | Block ID | Notes |
|------|----------|-------|
| School / large civic brick | `tremont:school_brick` | Red-brown schoolhouse brick |
| Church / older masonry | `tremont:church_stone` | Gray limestone / stone |
| Residential frame | `tremont:frame_siding` | Off-white clapboard look |
| Downtown commercial | `tremont:storefront_brick` | Darker storefront brick |
| Road surface | `tremont:asphalt` | Blacktop |
| Sidewalk | `tremont:sidewalk` | Light concrete |
| Residential roof | `tremont:shingle_roof` | Dark asphalt shingle |
| Commercial / flat roof | `tremont:metal_roof` | Gray metal |

## Fallback (vanilla only)

If the resource pack is not loaded, generator can fall back to:

- School → `brick`
- Church → `stone_bricks`
- Residential → `white_terracotta` / `light_gray_terracotta`
- Commercial → `smooth_stone` + glass
- Gas → `yellow_concrete`
- Roads → `gray_concrete` / `black_concrete`

See `docs/TEXTURE_ACCURACY_PLAN.md` for full design and file layout.
