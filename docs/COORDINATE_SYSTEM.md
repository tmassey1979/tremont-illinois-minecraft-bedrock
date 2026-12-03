# Coordinate Transform

Origin mapping:
- Real-world SW corner of Tremont incorporated boundary → Minecraft (0, -60, 0)
- East = +X, West = -X
- North = +Z, South = -Z
- 1 Minecraft block ≈ 1 real-world meter

Simple equirectangular projection used for the local area (Tremont is small enough that distortion is negligible at 1 m scale).

Y base = -60 for ground. Building walls start at Y = -59 upward.

Example approximate centroids used for priority POIs appear in `command_block_labels.md`.
