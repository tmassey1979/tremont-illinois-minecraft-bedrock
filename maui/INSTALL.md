# Install EarthBlocks (release)

## From a GitHub Release (recommended)

1. Open **Releases**: https://github.com/tmassey1979/tremont-illinois-minecraft-bedrock/releases
2. Download **EarthBlocks-x.y.z-Signed.apk** (or the plain `.apk`)
3. Install on your phone (allow unknown sources if asked)
4. Package id: `com.tremont.earthblocks`

## From Actions artifact (CI build)

1. Actions → **MAUI Android** → latest green run
2. Download **earthblocks-android**
3. Use `com.tremont.earthblocks-Signed.apk`

## Trigger a new release

- **Actions → Release EarthBlocks APK → Run workflow** and set version (e.g. `0.2.0`)
- Or push a tag: `git tag v0.2.0 && git push origin v0.2.0`

## First launch

- Status shows pack name + building counts (full MS footprints when parts load)
- **Map** / **Walk**, POI jumps, **Home**, **About**
