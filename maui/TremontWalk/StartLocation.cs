using TremontWalk.Data;

namespace TremontWalk.World;

public readonly record struct WorldPose(float X, float Y, float Z, float YawDegrees = 0);

/// <summary>
/// Where the player begins after all city packs have been loaded.
/// </summary>
public static class StartLocation
{
    public static WorldPose FromPackSpawn(CityRegistry reg, string packId)
    {
        var pack = reg.GetById(packId)
            ?? throw new InvalidOperationException($"Unknown pack '{packId}'");
        var s = pack.Spawn;
        return new WorldPose(s.X, s.Y, s.Z);
    }

    public static WorldPose FromPoi(CityRegistry reg, string poiName)
    {
        var poi = reg.FindPoi(poiName)
            ?? throw new InvalidOperationException($"POI not found: '{poiName}'");
        return new WorldPose(poi.X, 2f, poi.Z);
    }

    public static WorldPose FromCoords(float x, float y, float z) => new(x, y, z);

    public static WorldPose FromLatLon(CityRegistry reg, double lat, double lon, float y = 2f)
    {
        var pack = reg.Packs.FirstOrDefault()
            ?? throw new InvalidOperationException("No city packs loaded");
        const double metersPerDegLat = 111_320.0;
        double metersPerDegLon = 111_320.0 * Math.Cos(pack.Origin.Lat * Math.PI / 180.0);
        float x = (float)((lon - pack.Origin.Lon) * metersPerDegLon);
        float z = (float)((lat - pack.Origin.Lat) * metersPerDegLat);
        return new WorldPose(x, y, z);
    }

    public static WorldPose Default(CityRegistry reg)
    {
        if (reg.GetById("tremont-il") is { } t)
            return FromPackSpawn(reg, t.Id);
        if (reg.Packs.Count > 0)
            return FromPackSpawn(reg, reg.Packs[0].Id);
        return new WorldPose(0, 2, 0);
    }
}
