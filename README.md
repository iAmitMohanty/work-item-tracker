# Work Item Tracker

A dependency-free .NET 8 console application for tracking local work items. Items are stored in a single JSON file. There is no database server and no login.

Each item has an id, title, description, priority, status, optional due date, and creation time. New items start as **Pending**. Ids increase within a file and are not reused after a delete.

## Requirements

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0), or a newer SDK that can target `net8.0`
- No NuGet packages

## Build and run

From the project root, `WorkItemTracker.sln` contains the app and the test project:

```sh
dotnet --version
dotnet build WorkItemTracker.sln
dotnet run --project src/WorkItemTracker
```

Startup prints the full path of the data file, then shows this menu:

| Choice | Action |
| --- | --- |
| 1 | Add an item (title, description, priority, optional due date) |
| 2 | List every item |
| 3 | Find one item by id |
| 4 | Edit an item (replaces title, description, priority, status, and due date) |
| 5 | Delete an item after showing it and confirming with `y` |
| 6 | Search title and description (case-insensitive substring) |
| 7 | Filter by status |
| 8 | Sort by priority, highest first, then by due date (items with no due date last) |
| 9 | Exit |

End of input (Ctrl+Z then Enter on Windows, Ctrl+D on Unix) also exits.

### Fields

| Field | Rules |
| --- | --- |
| Title | Required. 1–120 characters after trimming. |
| Description | Required. 1–2000 characters after trimming. |
| Priority | `1` Low, `2` Medium, `3` High |
| Status | `1` Pending, `2` InProgress, `3` Completed. New items are Pending. Edit can change status. |
| Due date | `yyyy-MM-dd`, or blank for none. A blank value on edit clears the due date. |
| Created | Set to UTC when the item is added. Edit does not change it. |

Invalid menu input is asked again. A failed add, edit, delete, or lookup prints `Operation failed:` and returns to the menu. The in-memory list changes only after the file is saved.

## Data file

The default path is the OS local application data folder:

```text
%LOCALAPPDATA%\WorkItemTracker\items.json
```

On the first run the file does not exist yet. The directory is created on the first successful save.

Pass a path as the first argument to use a different file:

```sh
dotnet run --project src/WorkItemTracker -- ./items.json
```

The file is pretty-printed JSON:

```json
{
  "NextId": 2,
  "Items": [
    {
      "Id": 1,
      "Title": "Write the readme",
      "Description": "Document build, menu, and storage.",
      "Priority": 2,
      "Status": 1,
      "DueDate": "2026-12-31",
      "CreatedAt": "2026-12-11T09:00:00+00:00"
    }
  ]
}
```

`Priority` and `Status` are stored as the enum numbers above. `NextId` is the id that will be assigned to the next new item.

Saves write a temporary file beside the data file, then replace the data file. If the save fails, the previous file and the in-memory list stay as they were. If the file is missing, unreadable, or does not match this shape, the app exits with `Cannot start:` and does not rewrite the file. Back up `items.json` yourself. One process should write a given file at a time.

## Tests

The test project is a small executable. It uses a temporary JSON file, then deletes that folder. A failing check exits nonzero.

```sh
dotnet run --project tests/WorkItemTracker.Tests
```

The checks cover:

- Create trims the title and starts the item as Pending with id 1
- Update is still there after the service is loaded again from disk
- Blank titles and undefined priorities are rejected
- Delete removes the item
- The next id is 2 after id 1 is deleted
- Invalid JSON fails when the file is loaded

## Publish

Framework-dependent publish (the target machine still needs the .NET 8 runtime):

```sh
dotnet publish src/WorkItemTracker -c Release -o publish
dotnet publish/WorkItemTracker.dll
```

An optional data-file path works the same way:

```sh
dotnet publish/WorkItemTracker.dll ./items.json
```

## Project layout

```text
WorkItemTracker.sln
src/WorkItemTracker/
  Program.cs                 entry point, data path, startup errors
  Models/WorkItem.cs         WorkItem, WorkItemStore, Priority, Status
  Services/WorkItemService.cs  validation and create, read, update, delete
  Repositories/JsonRepository.cs  IWorkItemRepository and JSON load/save
  UI/ConsoleApp.cs           menu and item display
  UI/Input.cs                prompts for text, numbers, enums, and dates
tests/WorkItemTracker.Tests/
  Program.cs                 integration checks
```

Open `WorkItemTracker.sln` in Visual Studio, or open the root folder in VS Code with the C# Dev Kit.

## Architecture

- **Models** are immutable records and enums.
- **Services** validate input and own create, read, update, and delete. The service keeps the store in memory and writes it through the repository.
- **Repositories** hide JSON persistence behind `IWorkItemRepository`.
- **UI** reads console input and prints items. Search, status filter, and priority sort run on the in-memory list.
- **Tests** call the service and repository against a temporary file. They do not drive the console menu.
