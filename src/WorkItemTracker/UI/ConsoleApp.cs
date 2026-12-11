using WorkItemTracker.Models;
using WorkItemTracker.Services;
namespace WorkItemTracker.UI;
public sealed class ConsoleApp(WorkItemService service)
{
    public void Run()
    {
        while (true)
        {
            try
            {
                Console.WriteLine("\nWORK ITEM TRACKER\n1 Add\n2 List\n3 Find by ID\n4 Edit\n5 Delete\n6 Search\n7 Filter by status\n8 Sort by priority\n9 Exit");
                switch (Input.Number("Choice: ", 1, 9))
                {
                    case 1:
                        var item = service.Add(Input.Text("Title: ", 120), Input.Text("Description: ", 2000), Input.Choice<Priority>(), Input.Due());
                        Console.WriteLine($"Created item {item.Id}."); break;
                    case 2: Show(service.List()); break;
                    case 3: Show([service.Get(Input.Number("ID: ", 1))]); break;
                    case 4:
                        var old = service.Get(Input.Number("ID: ", 1)); Show([old]);
                        service.Update(old.Id, Input.Text("New title: ", 120), Input.Text("New description: ", 2000), Input.Choice<Priority>(), Input.Choice<Status>(), Input.Due());
                        Console.WriteLine("Updated."); break;
                    case 5:
                        var id = Input.Number("ID: ", 1); Show([service.Get(id)]);
                        if (Input.Read("Delete permanently? (y/N): ").Equals("y", StringComparison.OrdinalIgnoreCase)) { service.Delete(id); Console.WriteLine("Deleted."); } break;
                    case 6:
                        var term = Input.Text("Search: ", 2000);
                        Show(service.List().Where(x => x.Title.Contains(term, StringComparison.OrdinalIgnoreCase) || x.Description.Contains(term, StringComparison.OrdinalIgnoreCase))); break;
                    case 7: var status = Input.Choice<Status>(); Show(service.List().Where(x => x.Status == status)); break;
                    case 8: Show(service.List().OrderByDescending(x => x.Priority).ThenBy(x => x.DueDate ?? DateOnly.MaxValue)); break;
                    case 9: return;
                }
            }
            catch (EndOfStreamException) { return; }
            catch (Exception ex) when (ex is ArgumentException or KeyNotFoundException or IOException or UnauthorizedAccessException or OverflowException)
            { Console.Error.WriteLine($"Operation failed: {ex.Message}"); }
        }
    }
    private static void Show(IEnumerable<WorkItem> items)
    {
        var list = items.ToList();
        if (list.Count == 0) Console.WriteLine("No matching work items.");
        foreach (var x in list) Console.WriteLine($"\n#{x.Id} {x.Title}\n{x.Description}\nPriority: {x.Priority} | Status: {x.Status}\nDue: {x.DueDate?.ToString("yyyy-MM-dd") ?? "None"} | Created: {x.CreatedAt:u}");
    }
}
