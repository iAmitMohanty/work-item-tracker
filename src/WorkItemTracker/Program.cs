using System.Text.Json;
using WorkItemTracker.Repositories;
using WorkItemTracker.Services;
using WorkItemTracker.UI;
try
{
    var path = args.Length == 0 ? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "WorkItemTracker", "items.json") : args[0];
    Console.WriteLine($"Data file: {Path.GetFullPath(path)}");
    new ConsoleApp(new WorkItemService(new JsonRepository(path))).Run();
    return 0;
}
catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException or ArgumentException)
{
    Console.Error.WriteLine($"Cannot start: {ex.Message}");
    return 1;
}
