# EarthBlocksApp (MAUI Android)

Runnable shell for the blocky city map.

## What it does

1. Loads `CityPacks/tremont-il.json` from app package assets
2. Draws roads + buildings top-down on a `GraphicsView`
3. Drag to pan; yellow dot is camera/spawn (library area)

## Open on a PC with .NET 9 + MAUI

```bash
cd maui/EarthBlocksApp
dotnet workload install maui-android
dotnet build -f net9.0-android
dotnet build -t:Run -f net9.0-android
```

Or open the folder in Visual Studio 2022 / VS Code with C# Dev Kit and deploy to an emulator or device.

## GitHub Actions

Workflow `.github/workflows/maui-android.yml` publishes on push under `maui/` (Windows runner + MAUI workload).

## Project layout

| Path | Role |
|------|------|
| `Views/MainPage.*` | Map UI + pan |
| `../CityPacks/*.json` | Bundled via `MauiAsset` |
| `../TremontWalk/**/*.cs` | Shared engine (linked compile) |

Map density can grow later without changing this UI — just update the JSON packs.
