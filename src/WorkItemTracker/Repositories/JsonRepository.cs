using System.Text.Json;
using WorkItemTracker.Models;
namespace WorkItemTracker.Repositories;
public interface IWorkItemRepository
{
    WorkItemStore Load();
    void Save(WorkItemStore store);
}
public sealed class JsonRepository(string path) : IWorkItemRepository
{
    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };
    public WorkItemStore Load()
    {
        if (!File.Exists(path)) return new(1, new());
        var store = JsonSerializer.Deserialize<WorkItemStore>(File.ReadAllText(path), Options);
        if (store is null || store.Items is null || store.NextId < 1 ||
            store.Items.Any(x => x is null || x.Id < 1 || x.Id >= store.NextId ||
                string.IsNullOrWhiteSpace(x.Title) || string.IsNullOrWhiteSpace(x.Description) ||
                !Enum.IsDefined(x.Priority) || !Enum.IsDefined(x.Status)) ||
            store.Items.Select(x => x.Id).Distinct().Count() != store.Items.Count)
            throw new InvalidDataException("Invalid work item data. Existing file was not changed.");
        return store;
    }
    public void Save(WorkItemStore store)
    {
        var fullPath = Path.GetFullPath(path);
        Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);
        var temp = fullPath + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            File.WriteAllText(temp, JsonSerializer.Serialize(store, Options));
            File.Move(temp, fullPath, true);
        }
        finally { if (File.Exists(temp)) File.Delete(temp); }
    }
}
