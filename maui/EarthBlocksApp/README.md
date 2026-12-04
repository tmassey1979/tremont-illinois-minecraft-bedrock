# EarthBlocksApp

MAUI Android walker for real city packs (Tremont, IL first).

## Status

- **APK builds on GitHub Actions** (net10.0-android, arm64 Release)
- City packs: `maui/CityPacks/*.json` (engine-agnostic, Unity-ready later)
- Map + Walk modes, POI jump, collision, minimap

## Install

See [../INSTALL.md](../INSTALL.md).

## Local publish

```bash
cd maui/EarthBlocksApp
dotnet workload install maui-android
dotnet publish -f net10.0-android -c Release -p:RuntimeIdentifier=android-arm64 -p:AndroidPackageFormat=apk -o ./out
```

## Version

0.1.4 (ApplicationVersion 5)
