# Quick Start: Understanding CommandRouter

## What is CommandRouter?

**CommandRouter** is the "traffic cop" of your console application. It:

1. Listens for user input
2. Figures out which command the user typed
3. Calls the right handler method
4. Repeats until the user exits

Think of it like a restaurant:

- **User typing a command** = Customer ordering a dish
- **CommandRouter parsing** = Host understanding the order
- **Handler method** = Chef cooking the dish
- **MessageView** = Server explaining what happened

## The Three Main Parts

### 1️⃣ Input Parsing

```csharp
Console.Write("> ");
var line = Console.ReadLine();  // User types: "show-person 42"

var parts = line.Split(' ', 2);
var verb = parts[0];            // "show-person"
var arg = parts[1];             // "42"
```

**What it does:** Breaks the user's input into a command verb and an argument.

### 2️⃣ Command Lookup

```csharp
CommandExtensions.TryParseCommand(verb, out var command)
// Converts "show-person" string → AppCommand.ShowPerson enum

_routes.TryGetValue(command, out var handler)
// Finds handler in dictionary: AppCommand.ShowPerson → controller.Show
```

**What it does:** Converts the string command into an enum, then finds the right method to call.

### 3️⃣ Handler Execution

```csharp
handler(arg)  // Calls controller.Show("42")
```

**What it does:** Actually runs the handler method with the argument.

## The Routing Dictionary

This is the heart of the pattern. It's a lookup table:

```csharp
_routes = new Dictionary<AppCommand, Action<string?>>
{
    [AppCommand.List] = controller.List,          // list → show all
    [AppCommand.AddPerson] = controller.Add,      // add-person → add new
    [AppCommand.ShowPerson] = controller.Show,    // show-person → show one
    [AppCommand.UpdatePerson] = controller.Update, // update-person → edit
    [AppCommand.DeletePerson] = controller.Delete, // delete-person → remove
    [AppCommand.Help] = _ => _messageView.ShowHelp(),  // help → show commands
    [AppCommand.Exit] = _ => _isRunning = false,       // exit → stop loop
};
```

**Key insight:** Every line in this dictionary says "when user types X, call Y"

## Real Example: What Happens When You Type `add-person John`

```text
Step 1: Input Parsing
--------
User types: "add-person John"
         ↓
Split: ["add-person", "John"]
         ↓
verb = "add-person"
arg = "John"

Step 2: Command Lookup
--------
verb "add-person"
         ↓
TryParseCommand() searches AppCommand enum
         ↓
Finds [Description("add-person")] AddPerson
         ↓
command = AppCommand.AddPerson

Step 3: Routing
--------
_routes[AppCommand.AddPerson]
         ↓
Returns: controller.Add
         ↓
handler = controller.Add

Step 4: Execution
--------
handler("John")
         ↓
Calls: controller.Add("John")
         ↓
PersonController.Add() asks for more details
Controller adds the person to the repository
PersonView displays success message
```

## Command Aliases

You can type a command multiple ways:

```text
Full name: "list"       ← From [Description("list")]
Alias:     "ls"         ← From [CommandMeta("ls", "...")]
Both work!

Full name: "help"       ← From [Description("help")]
Alias:     "?"          ← From [CommandMeta("?", "...")]
Both work!
```

This is handled by `CommandExtensions.TryParseCommand()` which checks both the full name and all aliases.

## Why Use a Dictionary Instead of If/Else?

### ❌ Bad: If/Else Chain

```csharp
if (verb == "list") controller.List();
else if (verb == "add-person") controller.Add(arg);
else if (verb == "show-person") controller.Show(arg);
else if (verb == "update-person") controller.Update(arg);
else if (verb == "delete-person") controller.Delete(arg);
else if (verb == "help") messageView.ShowHelp();
else if (verb == "exit") running = false;
else Console.WriteLine("Unknown");
```

- 20+ lines of "else if"
- Adding a new command means editing this whole section
- Hard to understand at a glance
- Mixes command definition with implementation

### ✅ Good: Routing Dictionary

```csharp
_routes = new Dictionary<...>
{
    [AppCommand.List] = controller.List,
    [AppCommand.AddPerson] = controller.Add,
    [AppCommand.ShowPerson] = controller.Show,
    [AppCommand.UpdatePerson] = controller.Update,
    [AppCommand.DeletePerson] = controller.Delete,
    [AppCommand.Help] = _ => messageView.ShowHelp(),
    [AppCommand.Exit] = _ => running = false,
};

// Then:
if (_routes.TryGetValue(command, out var handler))
    handler(arg);
```

- 7 lines for the routing table (clear at a glance)
- Adding a new command: just one line to the dictionary
- Clear separation: "what commands exist" vs "how to handle them"
- Professional architecture pattern

## Adding a New Command

Let's say you want to add a "search" command.

**Step 1:** Add to the AppCommand enum (in AppCommand.cs)

```csharp
[Description("search")]
[CommandMeta("find", "Search for a person by name")]
Search,
```

**Step 2:** Add handler method to PersonController

```csharp
public void Search(string? query)
{
    var results = _repository.FindByName(query);
    _view.DisplaySearchResults(results);
}
```

**Step 3:** Add one line to the routing dictionary

```csharp
[AppCommand.Search] = controller.Search,
```

**Done!** No need to modify the parsing logic or the main loop.

## Common Patterns

### Pattern 1: Commands with Required Arguments

```csharp
// In AddPersonHandler
public void Add(string? arg)
{
    if (string.IsNullOrEmpty(arg))
    {
        // No argument provided, ask user interactively
        var name = Console.ReadLine();
        CreatePerson(name);
    }
    else
    {
        // Argument provided
        CreatePerson(arg);
    }
}
```

### Pattern 2: Commands with No Arguments

```csharp
// Using underscore to ignore the argument
[AppCommand.Help] = _ => _messageView.ShowHelp(),
```

### Pattern 3: Inline Logic for Simple Commands

```csharp
[AppCommand.Exit] = _ =>
{
    _messageView.ShowInfo("Goodbye!");
    _isRunning = false;
},
```

### Pattern 4: Delegating to Controller

```csharp
[AppCommand.List] = controller.List,  // Simple delegation
```

## The Flow Diagram (Simple Version)

```text
User Input
    ↓
Parse (verb + arg)
    ↓
Convert string → AppCommand enum
    ↓
Look up in _routes dictionary
    ↓
Get the handler method
    ↓
Call handler(arg)
    ↓
Handler does its work (business logic)
    ↓
Back to waiting for next input
```

## Key Takeaways

1. **CommandRouter is the dispatcher** - it routes commands to handlers
2. **\_routes dictionary is the routing table** - it maps commands to methods
3. **AppCommand enum defines available commands** - with metadata for aliases
4. **CommandExtensions does the string-to-enum conversion** - supporting aliases
5. **This pattern is scalable** - add new commands without touching the main loop
6. **This pattern is professional** - used in real web frameworks and applications

## For More Details

- See: `ROUTING_PATTERN_EXPLANATION.md` for deep dive
- See: `ROUTING_FLOW_DIAGRAM.md` for visual flows
- See: `CommandRouter.cs` comments for line-by-line explanation

---

**Remember:** This isn't a beginner trick—it's a professional pattern used in ASP.NET Core, Express.js, Django, and other frameworks. You're learning architecture!
