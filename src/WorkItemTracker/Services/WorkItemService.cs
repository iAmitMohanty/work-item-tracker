using WorkItemTracker.Models;
using WorkItemTracker.Repositories;
namespace WorkItemTracker.Services;
public sealed class WorkItemService(IWorkItemRepository repository)
{
    private WorkItemStore _store = repository.Load();
    public IReadOnlyList<WorkItem> List() => _store.Items.ToArray();
    public WorkItem Get(int id) => _store.Items.Find(x => x.Id == id)
        ?? throw new KeyNotFoundException($"Work item {id} not found.");
    public WorkItem Add(string title, string description, Priority priority, DateOnly? due)
    {
        Validate(title, description, priority, Status.Pending);
        var item = new WorkItem(_store.NextId, title.Trim(), description.Trim(), priority,
            Status.Pending, due, DateTimeOffset.UtcNow);
        Commit(new(checked(_store.NextId + 1), [.. _store.Items, item]));
        return item;
    }
    public void Update(int id, string title, string description, Priority priority, Status status, DateOnly? due)
    {
        var old = Get(id);
        Validate(title, description, priority, status);
        var updated = old with { Title = title.Trim(), Description = description.Trim(), Priority = priority, Status = status, DueDate = due };
        Commit(new(_store.NextId, _store.Items.Select(x => x.Id == id ? updated : x).ToList()));
    }
    public void Delete(int id)
    {
        Get(id);
        Commit(new(_store.NextId, _store.Items.Where(x => x.Id != id).ToList()));
    }
    private void Commit(WorkItemStore next) { repository.Save(next); _store = next; }
    private static void Validate(string title, string description, Priority priority, Status status)
    {
        if (string.IsNullOrWhiteSpace(title) || title.Trim().Length > 120) throw new ArgumentException("Title must contain 1-120 characters.");
        if (string.IsNullOrWhiteSpace(description) || description.Trim().Length > 2000) throw new ArgumentException("Description must contain 1-2000 characters.");
        if (!Enum.IsDefined(priority) || !Enum.IsDefined(status)) throw new ArgumentException("Invalid priority or status.");
    }
}
