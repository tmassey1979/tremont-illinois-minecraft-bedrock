namespace BlockEarth.Data;

public sealed class CityPack
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public OriginDto Origin { get; set; } = new();
    public int ChunkSize { get; set; } = 256;
    public Dictionary<string, string> Materials { get; set; } = new();
    public List<BuildingDto> Buildings { get; set; } = new();
    public List<RoadDto> Roads { get; set; } = new();
    public List<PoiDto> Pois { get; set; } = new();
    public SpawnDto Spawn { get; set; } = new();
}

public sealed class OriginDto
{
    public double Lat { get; set; }
    public double Lon { get; set; }
}

public sealed class BuildingDto
{
    public string Id { get; set; } = "";
    public int MinX { get; set; }
    public int MinZ { get; set; }
    public int MaxX { get; set; }
    public int MaxZ { get; set; }
    public int Height { get; set; }
    public string Type { get; set; } = "commercial";
}

public sealed class RoadDto
{
    public int X0 { get; set; }
    public int Z0 { get; set; }
    public int X1 { get; set; }
    public int Z1 { get; set; }
    public string Type { get; set; } = "road";
}

public sealed class PoiDto
{
    public string Name { get; set; } = "";
    public int X { get; set; }
    public int Z { get; set; }
    public string Type { get; set; } = "";
}

public sealed class SpawnDto
{
    public float X { get; set; }
    public float Y { get; set; } = 2;
    public float Z { get; set; }
}
