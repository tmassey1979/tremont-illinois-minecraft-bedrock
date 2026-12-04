namespace TremontWalk.Data;

/// <summary>Engine-agnostic city pack (formatVersion 1). Shared with future Unity.</summary>
public sealed class CityPack
{
    public int FormatVersion { get; set; } = 1;
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public OriginDto Origin { get; set; } = new();
    public int ChunkSize { get; set; } = 64;
    public Dictionary<string, string> Materials { get; set; } = new();
    public List<SolidDto> Buildings { get; set; } = new();
    public List<SolidDto> Roads { get; set; } = new();
    public List<PoiDto> Pois { get; set; } = new();
    public SpawnDto Spawn { get; set; } = new();
}

public sealed class OriginDto
{
    public double Lat { get; set; }
    public double Lon { get; set; }
}

public sealed class SolidDto
{
    public string Id { get; set; } = "";
    public float[] Min { get; set; } = Array.Empty<float>();
    public float[] Max { get; set; } = Array.Empty<float>();
    public string Material { get; set; } = "commercial";
    public int? MinX { get; set; }
    public int? MinZ { get; set; }
    public int? MaxX { get; set; }
    public int? MaxZ { get; set; }
    public int? Height { get; set; }
    public string? Type { get; set; }

    public void GetAabb(out float x0, out float y0, out float z0, out float x1, out float y1, out float z1)
    {
        if (Min is { Length: >= 3 } && Max is { Length: >= 3 })
        {
            x0 = Min[0]; y0 = Min[1]; z0 = Min[2];
            x1 = Max[0]; y1 = Max[1]; z1 = Max[2];
            return;
        }
        x0 = MinX ?? 0; z0 = MinZ ?? 0; y0 = 0;
        x1 = (MaxX ?? 0) + 1; z1 = (MaxZ ?? 0) + 1; y1 = Height ?? 4;
        if (!string.IsNullOrEmpty(Type) && Material == "commercial")
            Material = Type;
    }
}

public sealed class PoiDto
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public float[] Position { get; set; } = Array.Empty<float>();
    public string Type { get; set; } = "";
    public int? X { get; set; }
    public int? Z { get; set; }

    public void GetPos(out float x, out float y, out float z)
    {
        if (Position is { Length: >= 3 })
        {
            x = Position[0]; y = Position[1]; z = Position[2];
            return;
        }
        x = X ?? 0; y = 0; z = Z ?? 0;
    }
}

public sealed class SpawnDto
{
    public float[] Position { get; set; } = new float[] { 0, 1.7f, 0 };
    public float Yaw { get; set; }

    public void GetPos(out float x, out float y, out float z)
    {
        if (Position is { Length: >= 3 })
        {
            x = Position[0]; y = Position[1]; z = Position[2];
            return;
        }
        x = 0; y = 1.7f; z = 0;
    }
}
