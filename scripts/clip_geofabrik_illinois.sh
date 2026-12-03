#!/bin/bash
# Clip Geofabrik Illinois extract to the Tremont area
# Prerequisites: osmium-tool  OR  osmconvert
# Download first:
#   wget https://download.geofabrik.de/north-america/us/illinois/illinois-latest.osm.pbf

set -e
PBF="${1:-illinois-latest.osm.pbf}"
OUTDIR="${2:-data/osm_clipped}"
mkdir -p "$OUTDIR"

# Tremont bbox (slightly expanded)
BBOX="-89.515,40.510,-89.460,40.540"

echo "Clipping $PBF to Tremont bbox $BBOX ..."

if command -v osmium >/dev/null 2>&1; then
  osmium extract -b "$BBOX" "$PBF" -o "$OUTDIR/tremont.osm.pbf" --overwrite
  echo "Wrote $OUTDIR/tremont.osm.pbf"
elif command -v osmconvert >/dev/null 2>&1; then
  osmconvert "$PBF" -b="$BBOX" -o="$OUTDIR/tremont.osm.pbf"
  echo "Wrote $OUTDIR/tremont.osm.pbf"
else
  echo "ERROR: Need osmium-tool or osmconvert installed."
  echo "  Ubuntu: sudo apt install osmium-tool"
  echo "  Or download static binaries from https://osmcode.org/osmium-tool/"
  exit 1
fi

echo "Done. Convert desired layers to GeoJSON and feed into the generator."
