# What Are Extension Methods and Why Are They Important?

## What they are

In C#, extension methods let you "bolt on" new methods to existing types (like string, int, List`<T>`, or your DosCommand enum) without modifying the original type's code.
You create one by writing a static method inside a static class and placing the this keyword in front of the first parameter:
csharp
public static CommandAttribute GetMetadata(this DosCommand command)
Use code with caution.
Because of that this keyword, C# lets you write cmd.GetMetadata() instead of the clunkier CommandExtensions.GetMetadata(cmd).
Why they are important:

- Adding power to "closed" types: An enum cannot contain methods of its own, and you don't own the source code for built-in types like string or DateTime. Extension methods let you attach custom behaviors directly to them anyway.
- Cleaner, more readable code: Reading code left-to-right (cmd.GetMetadata()) feels natural and mirrors standard object-oriented syntax, rather than wrapping calls inside static helper classes (Helper.DoSomething(Helper.DoOtherThing(x))).
- The engine behind LINQ: Every .Select(), .Where(), and .ToList() call in your code (like in BuildPrompt() and DisplayPeopleView) is actually an extension method built into .NET that extends IEnumerable`<T>`.
