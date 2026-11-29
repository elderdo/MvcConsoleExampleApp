# Understanding the CommandRouter Pattern

## Overview

The `CommandRouter` class implements a **Routing Table Pattern** for console applications. Instead of using traditional `if/else` or `switch` statements to handle different user commands, it uses a dictionary to map commands to handler methods.

## The Traditional Approach (Before)

Most beginner console apps look like this:

```csharp
while (running)
{
    var input = Console.ReadLine();

    if (input == "list")
    {
        controller.List();
    }
    else if (input == "add-person")
    {
        controller.Add(argument);
    }
    else if (input == "show-person")
    {
        controller.Show(argument);
    }
    else if (input == "exit")
    {
        running = false;
    }
    else
    {
        Console.WriteLine("Unknown command");
    }
}
```

**Problems with this approach:**

- As you add more commands, the if/else chain becomes a "wall of code" that's hard to maintain
- Logic is scattered throughout the method
- Difficult to test individual command handling
- Adding new commands requires editing the entire method

## The Routing Table Approach (Our Implementation)

Instead, `CommandRouter` uses a **dictionary** to decouple command parsing from command execution:

```csharp
_routes = new Dictionary<AppCommand, Action<string?>>
{
    [AppCommand.List] = controller.List,
    [AppCommand.AddPerson] = controller.Add,
    [AppCommand.ShowPerson] = controller.Show,
    [AppCommand.Exit] = _ => { running = false; }
};
```

Then in the main loop, it simply:

1. Parse the command string
2. Look it up in the dictionary
3. Call the handler

```csharp
if (_routes.TryGetValue(command, out var handler))
{
    handler(arg);
}
```

## Key Concepts

### 1. **Action<string?>** - The Handler Type

An `Action<string?>` is a **delegate** (a type-safe function pointer). It represents a method that:

- Takes an optional string argument (like a person ID)
- Returns void (doesn't return a value)
- Can be stored in a variable and called later

```csharp
// These are all Action<string?>:
controller.List          // Takes string, does something
controller.Add           // Takes string (person data)
_ => _messageView.ShowHelp()  // Lambda: ignore input, show help
```

### 2. **Enum Metadata Pattern**

The `AppCommand` enum doesn't just hold command names—it's enhanced with metadata:

```csharp
[Description("list")]           // The formal command name
[CommandMeta("ls", "List...")]  // Short alias and help text
List,
```

This allows:

- Full command: `list`
- Short alias: `ls`
- Help description: `"List all people in the repository"`

The `CommandExtensions` class reads this metadata to convert user input ("list" or "ls") into the enum value (`AppCommand.List`).

### 3. **Separation of Concerns**

The pattern separates three distinct responsibilities:

| Component            | Responsibility                                          |
| -------------------- | ------------------------------------------------------- |
| **CommandRouter**    | Runs the loop, parses input, dispatches to handlers     |
| **PersonController** | Contains business logic (adding/listing/showing people) |
| **MessageView**      | Displays messages (welcome, errors, help)               |
| **AppCommand**       | Defines available commands with metadata                |

## Advantages of This Approach

### ✅ **Scalability**

Adding a new command requires only ONE line in the dictionary:

```csharp
[AppCommand.NewCommand] = controller.NewMethod,
```

No need to modify the parsing logic at all.

### ✅ **Maintainability**

The routing table is a **declarative** list of "what commands exist and what they do." It's easy to scan and understand at a glance.

### ✅ **Testability**

Each handler is independent and can be tested separately:

```csharp
// Easy to test: just call the method directly
controller.List(null);  // Test: does it list all people?
controller.Show("42");  // Test: does it show person with ID 42?
```

### ✅ **Flexibility**

You can:

- Change which handler handles a command (by updating the dictionary)
- Add middleware (pre/post processing) around handlers
- Create command aliases without code duplication
- Use short aliases ("ls") alongside full names ("list")

### ✅ **Professional Structure**

This is how real web frameworks work:

- **ASP.NET Core**: Maps HTTP routes to controller actions
- **Express.js (Node.js)**: Uses routing tables for API endpoints
- **Django (Python)**: Uses URL routing patterns

By learning this pattern in a console app, you're building skills that transfer to larger applications.

## Real-World Example

Let's trace what happens when a user types: `show-person 42`

```text
1. User types: "show-person 42"
   ↓
2. RunLoop() reads the line and splits it:
   verb = "show-person"
   arg = "42"
   ↓
3. CommandExtensions.TryParseCommand("show-person", out var command)
   - Looks through AppCommand enum values
   - Finds AppCommand.ShowPerson with [Description("show-person")]
   - Sets command = AppCommand.ShowPerson
   ↓
4. _routes.TryGetValue(AppCommand.ShowPerson, out var handler)
   - Finds controller.Show in the dictionary
   - Sets handler = controller.Show
   ↓
5. handler("42")
   - Calls controller.Show("42")
   - Controller fetches person with ID 42 from repository
   - View displays the person's details
   ↓
6. Loop continues, shows prompt again
```

## When NOT to Use This Pattern

For very simple scripts with just 2-3 commands, a simple if/else might be fine. But as soon as you're building something with:

- More than a handful of commands
- Need for future expansion
- Testing requirements

...the routing table pattern becomes invaluable.

## Extension Ideas

Once you understand this pattern, you can extend it:

### 1. Command Validation

```csharp
// Map commands to their required arguments
private readonly Dictionary<AppCommand, bool> _requiresArgument = new()
{
    [AppCommand.ShowPerson] = true,   // Requires a person ID
    [AppCommand.List] = false,        // No arguments needed
};
```

### 2. Command History

```csharp
private readonly List<string> _history = new();
// Store each executed command to replay or undo
```

### 3. Async Commands

```csharp
private readonly Dictionary<AppCommand, Func<string?, Task>> _asyncRoutes;
// Support long-running operations like API calls
```

### 4. Command Middleware

```csharp
// Log all commands, measure execution time, etc.
private T ExecuteWithMetrics<T>(AppCommand cmd, Func<T> handler)
{
    var sw = Stopwatch.StartNew();
    try
    {
        return handler();
    }
    finally
    {
        Console.WriteLine($"Command {cmd} took {sw.ElapsedMilliseconds}ms");
    }
}
```

## Summary

The CommandRouter pattern:

- Uses a **dictionary** (routing table) instead of if/else chains
- Maps **strongly-typed commands** to **handler methods**
- Cleanly separates **parsing** from **execution**
  f- Makes the codebase **scalable** and **maintainable**
- Is a **professional pattern** used in real frameworks

This is a small but powerful example of how **design patterns** improve code quality!
