using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace RealEstateAgency.Services;

public class JsonStorage
{
    private readonly JsonSerializerOptions _opt = new()
    {
        WriteIndented = true
    };

    public List<T> Load<T>(string path) where T : class
    {
        if (!File.Exists(path)) return new List<T>();
        var json = File.ReadAllText(path);
        return JsonSerializer.Deserialize<List<T>>(json, _opt) ?? new List<T>();
    }

    public void Save<T>(string path, List<T> data) where T : class
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        var json = JsonSerializer.Serialize(data, _opt);
        File.WriteAllText(path, json);
    }
}
