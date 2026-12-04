namespace TremontWalk.Data;

public enum StartMode { Poi, Pack, LatLon, Xyz }

/// <summary>
/// User/config start location. Resolved against loaded city packs.
/// </summary>
public sealed class StartLocationConfig
{
    public StartMode Mode { get; set; } = StartMode.Poi;
    public string? Poi { get; set; } = "Tremont District Public Library";
    public string? PackId { get; set; } = "tremont-il";
    public double? Lat { get; set; }
    public double? Lon { get; set; }
    public float? X { get; set; }
    public float? Y { get; set; }
    public float? Z { get; set; }
}

public readonly record struct ResolvedStart(float X, float Y, float Z, string Label);

public static class StartLocationResolver
{
    public static ResolvedStart Resolve(StartLocationConfig cfg, CityRegistry registry)
    {
        switch (cfg.Mode)
        {
            case StartMode.Xyz when cfg.X is float x && cfg.Z is float z:
                return new ResolvedStart(x, cfg.Y ?? 2f, z, "Custom XYZ");

            case StartMode.Poi when !string.IsNullOrWhiteSpace(cfg.Poi):
            {
                var hit = registry.FindPoi(cfg.Poi);
                if (hit is { } h)
                    return new ResolvedStart(h.poi.X, 2f, h.poi.Z, h.poi.Name);
                break;
            }

            case StartMode.Pack when !string.IsNullOrWhiteSpace(cfg.PackId):
            {
                var pack = registry.Get(cfg.PackId);
                if (pack != null)
                    return new ResolvedStart(pack.Spawn.X, pack.Spawn.Y, pack.Spawn.Z, pack.Name);
                break;
            }

            case StartMode.LatLon when cfg.Lat is double lat && cfg.Lon is double lon:
            {
                var pack = registry.All.FirstOrDefault();
                if (pack != null)
                {
                    const double mPerDegLat = 111_320.0;
                    double mPerDegLon = 111_320.0 * Math.Cos(pack.Origin.Lat * Math.PI / 180.0);
                    float wx = (float)((lon - pack.Origin.Lon) * mPerDegLon);
                    float wz = (float)((lat - pack.Origin.Lat) * mPerDegLat);
                    return new ResolvedStart(wx, 2f, wz, $"LatLon {lat:F4},{lon:F4}");
                }
                break;
            }
        }

        var first = registry.All.FirstOrDefault();
        if (first != null)
            return new ResolvedStart(first.Spawn.X, first.Spawn.Y, first.Spawn.Z, first.Name + " (default)");

        return new ResolvedStart(0, 2, 0, "Origin");
    }
}
