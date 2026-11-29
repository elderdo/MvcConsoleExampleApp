# CommandRouter Flow Diagram

## High-Level Architecture

```text
┌─────────────────────────────────────────────────────────────────┐
│                     Console Application                          │
└─────────────────────────────────────────────────────────────────┘
                              │
                              ↓
                    ┌──────────────────┐
                    │  CommandRouter   │  ← Main Loop Handler
                    └──────────────────┘
                              │
            ┌─────────────────┼─────────────────┐
            ↓                 ↓                 ↓
      ┌──────────┐     ┌─────────────┐  ┌──────────────┐
      │   Parse  │     │   Routing   │  │   Execute    │
      │   Input  │  →  │   Lookup    │  │   Handler    │
      └──────────┘     └─────────────┘  └──────────────┘
            │                 │                 │
        "show-person 42"      AppCommand.      controller.Show("42")
        "add John"            ShowPerson          or
        "list"                AppCommand.         _messageView.ShowHelp()
                              AddPerson
```

## Detailed Command Flow

```text
USER ENTERS: "show-person 42"
│
├─→ [1] RunLoop() reads line
│       Console.ReadLine() = "show-person 42"
│
├─→ [2] Split into parts
│       Split(' ', 2, RemoveEmptyEntries)
│       parts[0] = "show-person"  ← verb
│       parts[1] = "42"           ← arg
│
├─→ [3] Parse command string to enum
│       CommandExtensions.TryParseCommand("show-person", out command)
│       └─→ Loops through AppCommand enum values
│           └─→ Finds: [Description("show-person")] ShowPerson
│               └─→ Sets: command = AppCommand.ShowPerson
│
├─→ [4] Route lookup (find the handler)
│       _routes.TryGetValue(AppCommand.ShowPerson, out handler)
│       Dictionary key:   AppCommand.ShowPerson
│       Dictionary value: controller.Show  ← This is the handler
│
├─→ [5] Execute the handler
│       handler("42")  ← Call controller.Show with the argument
│       └─→ PersonController.Show("42")
│           └─→ Repository.FindById(42)
│               └─→ PersonView.Display(person)
│
└─→ [6] Loop back to prompt
        while (_isRunning) → true
        Console.Write("> ")
```

## The Routing Table in Detail

```text
┌──────────────────────────────────────────────────────────────────┐
│                        _routes Dictionary                         │
│  Maps AppCommand → Action<string?>  (command verb → handler)     │
├──────────────────────────────────────────────────────────────────┤
│                                                                    │
│  AppCommand.List          →  controller.List                     │
│  AppCommand.AddPerson     →  controller.Add                      │
│  AppCommand.ShowPerson    →  controller.Show                     │
│  AppCommand.UpdatePerson  →  controller.Update                   │
│  AppCommand.DeletePerson  →  controller.Delete                   │
│  AppCommand.Help          →  _ => _messageView.ShowHelp()       │
│  AppCommand.Exit          →  _ => { _messageView.ShowInfo(...);  │
│                               _isRunning = false; }              │
│                                                                    │
└──────────────────────────────────────────────────────────────────┘
```

## Command Parsing Details (Enum Metadata)

```text
AppCommand enum with metadata:

┌─────────────────────────────────────────────────────────┐
│ [Description("list")]                                   │
│ [CommandMeta("ls", "List all people...")]               │
│ List                                                    │
├─────────────────────────────────────────────────────────┤
│ User can type either:                                   │
│   • "list"      ← Full command name (from Description) │
│   • "ls"        ← Alias (from CommandMeta)             │
│                                                         │
│ Both get parsed to: AppCommand.List                     │
└─────────────────────────────────────────────────────────┘
```

## Class Interactions

```text
                        ┌──────────────┐
                        │  Program.cs  │
                        │  (Entry)     │
                        └──────┬───────┘
                               │ new CommandRouter()
                               ↓
                    ┌──────────────────────┐
                    │   CommandRouter      │
                    │  - RunLoop()         │
                    │  - _routes (dict)    │
                    └──────┬──────┬────────┘
                           │      │
                           │      └────→ Receives
                           ↓             PersonController
            ┌──────────────────────┐    & MessageView
            │ PersonController     │    in Constructor
            │ - List()             │
            │ - Add()              │
            │ - Show()             │
            │ - Update()           │
            │ - Delete()           │
            │       │              │
            │       ↓              │
            │  ┌────────────────┐  │
            │  │ Repository     │  │
            │  │ (data access)  │  │
            │  └────────────────┘  │
            │       ↓              │
            │  ┌────────────────┐  │
            │  │ Person Model   │  │
            │  │ IEntity        │  │
            │  └────────────────┘  │
            └──────────────────────┘
                           ▲
                           │
            ┌──────────────────────┐
            │   MessageView        │
            │ - ShowWelcome()      │
            │ - ShowError()        │
            │ - ShowHelp()         │
            │ - ShowInfo()         │
            └──────────────────────┘
```

## Loop State Management

```text
                     _isRunning = true
                            │
                            ↓
                    ┌───────────────┐
                    │ while(running)│
                    └───────┬───────┘
                            │
            ┌───────────────┼───────────────┐
            │               │               │
            ↓               ↓               ↓
        Normal      "help"  │       "exit" command
        Commands    command │
        (List,      │       │
         Add, etc)  │       └─→ _messageView.ShowInfo("Goodbye!")
            │       │           │
            │       └───────────┼─→ _isRunning = false
            │                   │
            └───────────────────┼──→ Continue
                                │
                                ↓
                        while(_isRunning)
                        evaluates to FALSE
                                │
                                ↓
                        Exit the loop
                        Return from RunLoop()
                                │
                                ↓
                        Application ends
```

## Comparison: Traditional vs Routing Table

### Traditional If/Else Approach

```csharp
while (running)
{
    var input = Console.ReadLine();

    if (input == "list")
        controller.List(null);
    else if (input == "add-person")
        controller.Add(arg);
    else if (input == "show-person")
        controller.Show(arg);
    else if (input == "help")
        messageView.ShowHelp();
    else if (input == "exit")
    {
        running = false;
    }
    else
        Console.WriteLine("Unknown");
}
// 20+ lines of if/else chain
// Hard to maintain
// Logic mixed with parsing
```

### Routing Table Approach (What We Use)

```csharp
_routes = new Dictionary<AppCommand, Action<string?>>
{
    [AppCommand.List] = controller.List,
    [AppCommand.AddPerson] = controller.Add,
    [AppCommand.ShowPerson] = controller.Show,
    [AppCommand.Help] = _ => messageView.ShowHelp(),
    [AppCommand.Exit] = _ => _isRunning = false,
};

while (_isRunning)
{
    var (verb, arg) = ParseInput();
    if (_routes.TryGetValue(verb, out var handler))
        handler(arg);
}
// Clean, declarative
// Easy to maintain
// Logic separated from parsing
```

## Extension Points

This pattern makes it easy to extend functionality:

```text
┌─────────────────────────────────────────┐
│  Potential Extensions                   │
├─────────────────────────────────────────┤
│                                          │
│  1. Pre-execution validation             │
│     ┌────────────────────────────────┐   │
│     │ if (NeedsArg && arg == null)   │   │
│     │   ShowError(...)               │   │
│     └────────────────────────────────┘   │
│                                          │
│  2. Command history/undo                 │
│     ┌────────────────────────────────┐   │
│     │ _history.Add(command)          │   │
│     │ _undoStack.Push(...)           │   │
│     └────────────────────────────────┘   │
│                                          │
│  3. Logging/metrics                      │
│     ┌────────────────────────────────┐   │
│     │ _logger.LogCommand(verb, arg)  │   │
│     │ _metrics.RecordExecutionTime() │   │
│     └────────────────────────────────┘   │
│                                          │
│  4. Permission checks                    │
│     ┌────────────────────────────────┐   │
│     │ if (!user.CanExecute(cmd))     │   │
│     │   ShowError("Access denied")   │   │
│     └────────────────────────────────┘   │
│                                          │
│  5. Async operations                     │
│     ┌────────────────────────────────┐   │
│     │ Task<Result> handler(arg) { }  │   │
│     │ await handler(arg)             │   │
│     └────────────────────────────────┘   │
│                                          │
└─────────────────────────────────────────┘
```

This architecture demonstrates a **scalable, maintainable pattern** that you'll see in professional applications!
