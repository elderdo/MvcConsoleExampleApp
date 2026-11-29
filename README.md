# MVC Console Example App

[![Build Status](https://github.com/elderdo/MvcConsoleExampleApp/actions/workflows/build.yml/badge.svg)](https://github.com/elderdo/MvcConsoleExampleApp/actions)
[![.NET 11.0](https://img.shields.io/badge/.NET-11.0-blue)](https://dotnet.microsoft.com)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)

A lightweight, educational demonstration of the **Model-View-Controller (MVC)** architecture pattern implemented in a C# console application. This project showcases how to build a clean, maintainable CLI application using dependency injection, generics, and proper separation of concerns.

## 📋 Overview

This solution contains two projects:

### 1. **MvcConsoleApp** (Main Project)
A fully functional console-based Person management system that demonstrates:
- **MVC pattern**: Clear separation between business logic, data access, and presentation
- **Generic repository pattern**: Reusable data access layer with generic constraints
- **Declarative command routing**: Type-safe CLI command parsing and dispatch
- **Dependency injection**: Manual wiring of components in the composition root
- **Thread-safe operations**: Using `Interlocked` for safe ID generation

### 2. **DecoupledExample** (Companion Project)
An alternative implementation showing a more loosely-coupled architecture for comparison and learning.

## 🏗️ Architecture

### Project Structure

```
MvcConsoleApp/
├── Controllers/
│   └── PersonController.cs      # Coordinates model, repository, and views
├── Models/
│   ├── IEntity.cs               # Generic entity contract with ID
│   └── Person.cs                # Domain model for Person
├── Repositories/
│   ├── IRepository.cs           # Generic repository contract
│   └── InMemoryRepository.cs    # In-memory implementation
├── Routing/
│   ├── AppCommand.cs            # Enumeration of supported commands
│   ├── CommandExtensions.cs     # Command parsing helpers
│   └── CommandRouter.cs         # CLI parser and command dispatcher
├── Views/
│   ├── MessageView.cs           # General messaging (prompts, errors, success)
│   └── PersonView.cs            # Person-specific rendering
├── docs/                         # Additional learning resources
└── Program.cs                   # Application entry point (composition root)
```

## 🎯 Key Design Patterns

### 1. **Model-View-Controller**
- **Model**: `Person` class with business logic
- **View**: `MessageView` and `PersonView` handle all presentation
- **Controller**: `PersonController` coordinates interactions between model and views

### 2. **Generic Repository Pattern**
The `IRepository<T, TId>` interface uses advanced generics:
```csharp
public interface IRepository<T, TId>
    where T : class, IEntity<TId>      // T must be a class implementing IEntity
    where TId : notnull                 // Key type cannot be nullable
```

This design allows the same repository implementation to work with any entity type while maintaining type safety.

### 3. **Declarative Command Routing**
Commands are declared in `AppCommand` enum and routed via a dictionary:
```csharp
_routes = new Dictionary<AppCommand, Action<string?>>
{
    [AppCommand.List] = controller.List,
    [AppCommand.AddPerson] = controller.Add,
    // ... other commands
};
```

### 4. **Composition Root**
`Program.Main()` manually wires all dependencies—a simple alternative to full DI containers for console apps.

## 🚀 Getting Started

### Prerequisites
- .NET 11.0 or later
- Visual Studio, VS Code, or any C# IDE

### Running the Application

```bash
# Navigate to the project directory
cd MvcConsoleApp

# Run the application
dotnet run
```

### Using the CLI

The application presents an interactive prompt. Available commands:

| Command | Usage | Description |
|---------|-------|-------------|
| `list` | `list` | Display all persons |
| `add` | `add` | Add a new person (interactive) |
| `show` | `show [ID]` | Display details for a specific person |
| `update` | `update [ID]` | Update an existing person |
| `delete` | `delete [ID]` | Delete a person by ID |
| `help` | `help` | Show available commands |
| `exit` | `exit` | Exit the application |

### Example Session

```
> list
Listing all persons:
  [1] Ada Lovelace (ada@analytical.org)
  [2] Grace Hopper (grace@compiler.mil)

> add
Enter details for the new person:
First Name: Charles
Last Name: Babbage
Email: charles@analytical.org
Added 'Charles Babbage' with ID 3.

> show 3
Details for ID 3:
  Name: Charles Babbage
  Email: charles@analytical.org

> exit
Goodbye!
```

## 🔍 Code Highlights

### Thread-Safe ID Generation
The in-memory repository uses `Interlocked.Increment` for safe concurrent ID assignment:
```csharp
int nextId = 0;
IRepository<Person, int> personRepository =
    new InMemoryRepository<Person, int>(() => System.Threading.Interlocked.Increment(ref nextId));
```

### Type-Safe Command Parsing
Commands are strongly typed via the `AppCommand` enum and parsed with extension methods:
```csharp
if (!CommandExtensions.TryParseCommand(verb, out var command))
{
    _messageView.ShowError($"Unknown command '{verb}'.");
}
```

### Generic Constraints
The repository demonstrates why constraints matter:
- `where T : class` enables nullable returns (`T?`) for "not found" cases
- `where IEntity<TId>` guarantees access to the entity's `Id` property
- `where TId : notnull` ensures keys can be used in collections safely

## 📚 Learning Resources

The [docs/](MvcConsoleApp/docs/) folder contains additional articles:

### CommandRouter Pattern (Start Here!)
- **INDEX.md** – Master index and navigation guide for CommandRouter documentation
- **QUICK_START_ROUTING.md** – Quick 5-minute overview of the routing table pattern
- **ROUTING_FLOW_DIAGRAM.md** – Visual diagrams showing how commands flow through the system
- **ROUTING_PATTERN_EXPLANATION.md** – Deep technical explanation of why this pattern matters
- **UNDERSTANDING_COMMANDROUTER.md** – Complete reference guide with examples and extensions

### Architecture & Design Patterns
- **AboutExtensions.md** – Understanding extension methods and command parsing
- **csharp-enum-metadata-pattern.md** – Using enums with metadata for routing
- **refactorPgm.md** – Step-by-step refactoring guide
- **adaptingToEventDriveOrReactiveProgramming.md** – Modernizing the pattern for event-driven systems
- **abstractPeopleStore.md** – Generalizing the repository to other entity types
- **CICD-Guide.md** – Complete guide to setting up GitHub Actions for your own .NET projects

## 🏛️ Why This Matters

This project demonstrates:
1. **Clean architecture** – Clear separation of concerns makes code maintainable
2. **Testability** – The generic repository and controller can be tested in isolation
3. **Reusability** – The repository pattern works with any entity type
4. **Scalability** – The routing pattern easily extends to new commands
5. **Professional practices** – Proper interfaces, error handling, and thread safety

### Real-World Applications

While simplified for learning, these patterns scale to:
- Web APIs (using the same MVC concept with HTTP)
- Desktop applications
- Microservices
- Event-driven systems (see adaptiveEventDriveOrReactiveProgramming.md)

## 🔧 Extending the Application

### Adding a New Command

1. Add the command to `AppCommand` enum:
   ```csharp
   public enum AppCommand
   {
       // ... existing commands
       Search,
   }
   ```

2. Add parsing logic in `CommandExtensions.cs`:
   ```csharp
   "search" => AppCommand.Search,
   ```

3. Implement the action in `PersonController.cs`:
   ```csharp
   public void Search(string? arg)
   {
       // Implementation
   }
   ```

4. Register the route in `CommandRouter`:
   ```csharp
   [AppCommand.Search] = controller.Search,
   ```

### Swapping the Repository
To use a database instead of in-memory storage:
1. Create `DatabaseRepository : IRepository<Person, int>`
2. Update the composition root in `Program.Main()`
3. The controller and views remain unchanged

## ⚖️ License

This is an educational project. Feel free to use it as a learning resource or starting point for your own projects.

## 💡 Notes

- The application uses **implicit global usings** (see `GlobalUsings.cs`) to reduce repetitive imports
- **Nullable reference types** are enabled for compile-time null safety
- The in-memory repository stores data only during the session; data is lost on exit

## 🤝 Contributing

This is a learning project. If you'd like to suggest improvements or add additional documentation, feel free to reach out!

---

**Happy learning!** 🚀 This project is designed to teach MVC and software architecture principles in a digestible, hands-on way.
