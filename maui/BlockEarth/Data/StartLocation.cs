namespace BlockEarth.Data;

public enum StartLocationKind
{
    CitySpawn,
    Poi,
    LatLon,
    WorldMeters
}

/// <summary>
/// User-settable start. Resolved against CityRegistry + WorldProjection to world meters.
/// </summary>
public sealed class StartLocation
{
    public StartLocationKind Kind { get; init; }
    public string? CityId { get; init; }
    public string? PoiNameOrId { get; init; }
    public double? Lat { get; init; }
    public double? Lon { get; init; }
    public float? WorldX { get; init; }
    public float? WorldY { get; init; }
    public float? WorldZ { get; init; }

    public static StartLocation FromCity(string cityId) => new()
    {
        Kind = StartLocationKind.CitySpawn,
        CityId = cityId
    };

    public static StartLocation FromPoi(string cityId, string poiNameOrId) => new()
    {
        Kind = StartLocationKind.Poi,
        CityId = cityId,
        PoiNameOrId = poiNameOrId
    };

    public static StartLocation FromLatLon(double lat, double lon, float y = 2f) => new()
    {
        Kind = StartLocationKind.LatLon,
        Lat = lat,
        Lon = lon,
        WorldY = y
    };

    public static StartLocation FromWorldMeters(float x, float y, float z) => new()
    {
        Kind = StartLocationKind.WorldMeters,
        WorldX = x,
        WorldY = y,
        WorldZ = z
    };
}
