using WorkItemTracker.Models;
using WorkItemTracker.Repositories;
using WorkItemTracker.Services;
var path = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString(), "items.json");
try
{
    var service = new WorkItemService(new JsonRepository(path));
    var item = service.Add(" Test ", "Description", Priority.High, null);
    Check(item.Id == 1 && item.Title == "Test" && item.Status == Status.Pending, "Create and normalize");
    service.Update(1, "Updated", "Description", Priority.Low, Status.Completed, new DateOnly(2030, 1, 1));
    service = new(new JsonRepository(path));
    Check(service.Get(1).Status == Status.Completed && service.Get(1).DueDate == new DateOnly(2030, 1, 1), "Update and persistence");
    Expect<ArgumentException>(() => service.Add(" ", "Description", Priority.Low, null));
    Expect<ArgumentException>(() => service.Add("Title", "Description", (Priority)99, null));
    service.Delete(1);
    Expect<KeyNotFoundException>(() => service.Get(1));
    Check(service.List().Count == 0, "Delete");
    Check(service.Add("Next", "Description", Priority.Low, null).Id == 2, "No ID reuse");
    File.WriteAllText(path, "invalid json");
    Expect<System.Text.Json.JsonException>(() => new WorkItemService(new JsonRepository(path)));
    Console.WriteLine("All tests passed."); return 0;
}
finally 
{ 
    if (Directory.Exists(Path.GetDirectoryName(path))) 
        Directory.Delete(Path.GetDirectoryName(path)!, true); 
}

static void Check(bool condition, string name) 
{ 
    if (!condition) 
        throw new Exception($"FAIL: {name}"); 
    Console.WriteLine($"PASS: {name}"); 
}

static void Expect<T>(Action action) where T : Exception 
{ 
    try 
    { 
        action(); 
    } 
    catch (T) 
    { 
        Console.WriteLine($"PASS: {typeof(T).Name}"); 
        return; 
    } 

    throw new Exception($"Expected {typeof(T).Name}"); 
}
