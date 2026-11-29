# C# Enum Metadata Pattern: Custom Attributes, Reflection & Extension Methods

## Overview

This reference demonstrates an idiomatic C# pattern for attaching rich metadata (such as CLI command names and shortcuts) to `enum` members and reading that metadata dynamically at runtime.

It combines four intermediate-to-advanced C# features:

1. **Custom Attributes** (`[AttributeUsage]`, inheriting from `Attribute`)
2. **Reflection** (`typeof(...).GetField(...)`, `GetCustomAttribute<T>()`)
3. **Extension Methods** (`static class`, `this DosCommand command`)
4. **Modern Enum & String Utilities** (`Enum.GetValues<T>()`, LINQ `.Select()`, `out` parameters)

---

## Code Reference

```csharp
using System;
using System.Linq;
using System.Reflection;

// -----------------------------------------------------------------------------
// 1. CUSTOM ATTRIBUTE
// An "Attribute" is like a sticky note you can attach to code elements.
// Because C# enums can't hold text with hyphens (like "add-person"), we create
// this sticky note to hold both the full command name and a short shortcut.
// -----------------------------------------------------------------------------
[AttributeUsage(AttributeTargets.Field)] // Restricts this sticky note to enum items (fields) only
public class CommandAttribute : Attribute
{
    public string Name { get; }
    public string ShortName { get; }

    public CommandAttribute(string name, string shortName)
    {
        Name = name;
        ShortName = shortName;
    }
}

// -----------------------------------------------------------------------------
// 2. COMMAND ENUM
// A fixed list of all valid actions our app understands.
// Each item gets a [Command] sticky note defining what the user actually types.
// -----------------------------------------------------------------------------
public enum DosCommand
{
    [Command("list", "l")]
    List,

    [Command("add-person", "a")]
    AddPerson,

    [Command("show-person", "s")]
    ShowPerson,

    [Command("quit", "q")]
    Quit
}

// -----------------------------------------------------------------------------
// 3. EXTENSION & HELPER CLASS
// Must be "static" because it holds helper tools rather than object data.
// -----------------------------------------------------------------------------
public static class CommandExtensions
{
    // EXTENSION METHOD: Notice the keyword "this" before "DosCommand command".
    // That "this" keyword lets us call this method directly on any DosCommand variable,
    // like: myCommand.GetMetadata()
    public static CommandAttribute GetMetadata(this DosCommand command)
    {
        // Use Reflection to look up the specific enum item and read its [Command] sticky note
        var field = typeof(DosCommand).GetField(command.ToString());
        return field?.GetCustomAttribute<CommandAttribute>()
               ?? throw new InvalidOperationException($"Missing CommandAttribute on {command}");
    }

    // Automatically builds the menu text (e.g., "Commands: list or l, add-person or a...")
    // by looping through every item in DosCommand and reading its sticky note.
    public static string BuildPrompt()
    {
        var items = Enum.GetValues<DosCommand>()
                        .Select(c => c.GetMetadata()) // Uses our extension method above!
                        .Select(m => $"{m.Name} or {m.ShortName}");

        return $"Commands: {string.Join(", ", items)}: ";
    }

    // Checks if the text the user typed matches any command's Name or ShortName.
    // "out DosCommand result" hands back the matched enum value if found.
    public static bool TryParseCommand(string? input, out DosCommand result)
    {
        if (!string.IsNullOrWhiteSpace(input))
        {
            var trimmed = input.Trim(); // Remove accidental spaces before/after typing
            foreach (var cmd in Enum.GetValues<DosCommand>())
            {
                var meta = cmd.GetMetadata();

                // Compare ignoring uppercase/lowercase (so "L", "l", and "LIST" all work)
                if (trimmed.Equals(meta.Name, StringComparison.OrdinalIgnoreCase) ||
                    trimmed.Equals(meta.ShortName, StringComparison.OrdinalIgnoreCase))
                {
                    result = cmd;
                    return true;
                }
            }
        }

        result = default;
        return false; // No match found
    }
}
```

---

## Learning Resources & Tutorials

Because tutorials usually teach these concepts individually rather than all in one file, the best approach is to review resources covering **Attributes + Reflection** together and **Extension Methods on Enums** separately.

### Web Tutorials & Documentation

- **[Tutorial: Define and Read Custom Attributes (Microsoft Learn)](https://learn.microsoft.com/en-us/dotnet/csharp/advanced-topics/reflection-and-attributes/attribute-tutorial)** — Walks step-by-step through creating a class inheriting from `Attribute`, restricting it with `[AttributeUsage]`, and reading the metadata back at runtime using Reflection.
- **[Custom Attributes in C# and .NET (Code Maze)](https://code-maze.com/dotnet-custom-attributes/)** — Provides a practical, code-heavy walkthrough of declaring custom attributes with constructor parameters and properties, then extracting them via `GetCustomAttribute<T>()`.
- **[How to Create a New Method for an Enumeration (Microsoft Learn)](https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/classes-and-structs/how-to-create-a-new-method-for-an-enumeration)** — Specifically covers adding extension methods directly onto `enum` types inside a `static` helper class.
- **[Attributes and Reflection Overview (Microsoft Learn)](https://learn.microsoft.com/en-us/dotnet/csharp/advanced-topics/reflection-and-attributes/)** — A broader reference guide explaining how `.NET` stores attribute metadata in assemblies and how `System.Reflection` inspects fields, types, and members.

### YouTube Tutorials

- **[How To Create Extension Methods in C# — IAmTimCorey](http://www.youtube.com/watch?v=C_1DzspLy4Y)** — A thorough breakdown of `static` classes, the `this` parameter modifier, and best practices for extending existing types without modifying their source code.
- **[Decorating an Enum with the Description Attribute for Later Use — Webucator](http://www.youtube.com/watch?v=1aDSQ53PKyY)** — Shows the exact pattern in this snippet (attaching attributes to enum fields and using `GetField` + `GetCustomAttribute` via an extension method to read friendly names), using the built-in `[Description]` attribute instead of a custom one.
- **[Enumerating by Reflection — Coding Tutorials](http://www.youtube.com/watch?v=jkdHqGRJBU4)** — Focuses on iterating through `Enum` values and inspecting their field metadata dynamically at runtime.
- **[Getting Attributes of Enum's Value in C# — Coders Media](http://www.youtube.com/watch?v=ENfgINpofHg)** — A short, focused walkthrough of retrieving custom attributes attached to individual enum members.

---

## Further Exploration

To explore variations of this pattern (such as caching the reflection lookup for better performance or replacing reflection with C# Source Generators), search for:

- `"C# enum custom attribute extension method"`
- `"C# GetCustomAttribute enum reflection"`
- `"C# source generator enum metadata"` _(the modern, zero-reflection alternative to this pattern)_
