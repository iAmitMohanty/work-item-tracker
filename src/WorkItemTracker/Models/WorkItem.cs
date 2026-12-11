namespace WorkItemTracker.Models;
public enum Priority { Low = 1, Medium, High }
public enum Status { Pending = 1, InProgress, Completed }
public sealed record WorkItem(int Id, string Title, string Description, Priority Priority,
    Status Status, DateOnly? DueDate, DateTimeOffset CreatedAt);
public sealed record WorkItemStore(int NextId, List<WorkItem> Items);
