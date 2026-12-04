# EarthBlocksApp (MAUI Android)

Blocky city walker — Tremont IL + demo packs.

## GitHub Actions

Workflow: `.github/workflows/maui-android.yml`

1. **Validate city packs** (Ubuntu) — JSON must parse
2. **Build Android APK** (Windows + JDK 17 + MAUI workload)
3. Uploads `earthblocks-android` artifact (APK)

**Run manually:** GitHub → Actions → **MAUI Android** → **Run workflow**

After green build: Artifacts → download APK → install on phone (allow unknown sources).

## Local build

```bash
cd maui/EarthBlocksApp
dotnet workload install maui-android
dotnet publish -f net9.0-android -c Release -p:AndroidPackageFormat=apk -o ./out
```

## Controls

| Mode | Gestures |
|------|----------|
| Map | Drag pan, +/- zoom, POI buttons |
| Walk | Left = move, right = look (yaw+pitch), collision, minimap |

City data: `maui/CityPacks/*.json` (shared with future Unity).
