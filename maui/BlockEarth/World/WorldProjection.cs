using BlockEarth.Data;

namespace BlockEarth.World;

/// <summary>
/// Places city-local meters into a shared global meter frame (Web Mercator style).
/// </summary>
public sealed class WorldProjection
{
    public double OriginLon { get; init; } = -89.510;
    public double OriginLat { get; init; } = 40.512;

    const double MetersPerDegLat = 111_320.0;

    static double MetersPerDegLon(double lat) =>
        111_320.0 * Math.Cos(lat * Math.PI / 180.0);

    public (double WorldX, double WorldZ) LatLonToWorld(double lat, double lon)
    {
        double mx = (lon - OriginLon) * MetersPerDegLon(OriginLat);
        double mz = (lat - OriginLat) * MetersPerDegLat;
        return (mx, mz);
    }

    public (double Lat, double Lon) WorldToLatLon(double worldX, double worldZ)
    {
        double lon = OriginLon + worldX / MetersPerDegLon(OriginLat);
        double lat = OriginLat + worldZ / MetersPerDegLat;
        return (lat, lon);
    }

    public (float X, float Z) LocalToWorld(CityPack pack, float localX, float localZ)
    {
        var (ox, oz) = LatLonToWorld(pack.Origin.Lat, pack.Origin.Lon);
        return ((float)(ox + localX), (float)(oz + localZ));
    }

    public (float MinX, float MinZ, float MaxX, float MaxZ) BuildingWorldAabb(CityPack pack, BuildingDto b)
    {
        var (x0, z0) = LocalToWorld(pack, b.MinX, b.MinZ);
        var (x1, z1) = LocalToWorld(pack, b.MaxX + 1, b.MaxZ + 1);
        return (Math.Min(x0, x1), Math.Min(z0, z1), Math.Max(x0, x1), Math.Max(z0, z1));
    }
}
