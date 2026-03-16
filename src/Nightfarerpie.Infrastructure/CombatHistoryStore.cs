using System.Text.Json;
using Nightfarerpie.Core.Combat;

namespace Nightfarerpie.Infrastructure;

public sealed class CombatHistoryStore
{
    private readonly string _filePath;

    public CombatHistoryStore(string filePath)
    {
        _filePath = filePath;
    }

    public IReadOnlyList<CombatHistoryEntry> LoadAll()
    {
        try
        {
            if (!File.Exists(_filePath))
            {
                return Array.Empty<CombatHistoryEntry>();
            }

            var json = File.ReadAllText(_filePath);
            var entries = JsonSerializer.Deserialize<List<CombatHistoryEntry>>(json);
            return entries ?? Array.Empty<CombatHistoryEntry>();
        }
        catch
        {
            return Array.Empty<CombatHistoryEntry>();
        }
    }

    public void Append(CombatHistoryEntry entry)
    {
        var entries = LoadAll().ToList();
        entries.Add(entry);

        var dir = Path.GetDirectoryName(_filePath);
        if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
        {
            Directory.CreateDirectory(dir);
        }

        var json = JsonSerializer.Serialize(entries, new JsonSerializerOptions
        {
            WriteIndented = true
        });
        File.WriteAllText(_filePath, json);
    }
}

