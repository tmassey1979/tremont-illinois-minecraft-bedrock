# Street View & Imagery References for Tremont Textures

Use real-world views when painting or generating 16×16 / 32×32 textures.
**Do not paste copyrighted Street View pixels into the pack.** Observe colors, materials, and patterns, then recreate stylized Minecraft versions.

## How to use Google Street View

1. Open Google Maps → search the address below  
2. Drag the pegman onto the blue coverage line  
3. Note: wall material, roof color, window style, trim color  
4. Record approximate RGB / material keywords  
5. Paint a simplified 16×16 version that reads clearly at block scale  

## Priority reference locations

| Landmark | Address (approx) | What to observe | Texture target |
|----------|------------------|-----------------|----------------|
| Tremont High School | 400 W Pearl St | Brick color, mortar, roof, window bands | `tremont:school_brick` + roof |
| Tremont Elementary | S James St area | Brick or mixed façade | school_brick or frame |
| United Methodist Church | 112 W Pearl St / S Sampson | Stone / brick, steeple, siding | `tremont:church_stone` |
| Baptist Church | E Walnut St area | Clapboard vs brick, paint color | church_stone or frame_siding |
| Public Library | 215 S Sampson St | Brick / formal civic look | school_brick or storefront |
| Post Office | E Walnut area | Federal style, brick or concrete | storefront_brick |
| Fire Department | 300 S Sampson St | Typical red brick firehouse | school_brick (redder) |
| Downtown Sampson St | 100–200 blocks | Storefront brick, large windows | storefront_brick + glass |
| Pearl St (IL-9) | W/E Pearl | Commercial + residential mix | asphalt + siding |
| Typical house | Residential grid | Vinyl/painted horizontal siding, dark shingles | frame_siding + shingle_roof |

## Observed character of Tremont

From aerial mapping and local descriptions:

- **Core / Sampson St:** Classic small-town brick storefronts; streetscape renovated ~2021–2022 (new pavement & sidewalks).
- **Schools:** Institutional brick along the Pearl St corridor.
- **Churches:** Masonry and traditional forms near the square.
- **Residential:** Mostly light-colored frame / vinyl siding, asphalt-shingle roofs — typical central Illinois.
- **Roads:** Asphalt with concrete sidewalks after the Sampson revitalization.

Aerial overview shows a compact grid with denser commercial core and frame-house neighborhoods around it.

## Suggested starting RGB values (Minecraft-readable)

| Texture | Base RGB (approx) | Pattern idea |
|---------|-------------------|--------------|
| school_brick | 145, 75, 55 | 2×4 brick grid, lighter mortar |
| church_stone | 130, 130, 125 | Soft irregular stone blocks |
| frame_siding | 240, 235, 220 | Horizontal lines every 2–3 px |
| storefront_brick | 95, 65, 50 | Darker, tighter bricks |
| asphalt | 40, 40, 45 | Near-black + slight noise |
| sidewalk | 185, 185, 178 | Light gray, subtle speckles |
| shingle_roof | 50, 50, 55 | Dark, tiny overlapping rows |
| metal_roof | 150, 155, 160 | Flat gray, optional seams |

## Workflow

1. Open Street View for one landmark (or describe what you see).  
2. List: primary wall material, secondary color, roof type, trim.  
3. Update the placeholder texture to match.  
4. Lock it into `TremontIL_RP` and map the generator to `tremont:*` blocks.  
5. Move to the next building type.

## Legal note

Google Street View is copyrighted. Use it only as **visual reference** (colors, material type, rhythm). Final pack textures must be original pixel art or properly licensed assets.

## Start here

Pick one:

- **A)** High School → refine `school_brick`  
- **B)** Downtown Sampson storefronts → refine `storefront_brick`  
- **C)** Typical house siding → refine `frame_siding`  
- **D)** Asphalt + sidewalk from renovated Sampson St  

If you can drop a Street View link or a short description (“red brick, white mortar, dark gray roof”), I’ll turn it into an improved texture and push it.
