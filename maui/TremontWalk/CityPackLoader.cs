using System.Text.Json;

namespace TremontWalk.Data;

public static class CityPackLoader
{
    static readonly JsonSerializerOptions Opts = new() { PropertyNameCaseInsensitive = true };

    public static async Task<CityPack> LoadAsync(Stream stream)
    {
        var pack = await JsonSerializer.DeserializeAsync<CityPack>(stream, Opts)
                   ?? throw new InvalidDataException("Invalid city pack");
        return pack;
    }

    public static async Task<CityPack> LoadFromFileAsync(string path)
    {
        await using var fs = File.OpenRead(path);
        return await LoadAsync(fs);
    }
}
