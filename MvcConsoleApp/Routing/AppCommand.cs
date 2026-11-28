using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
using System.Text;

namespace MvcConsoleApp.Routing;

/// <summary>
/// Custom attribute attaching short aliases and help descriptions to enum commands.
/// </summary>
[AttributeUsage(AttributeTargets.Field)]
public sealed class CommandMetaAttribute : Attribute
{
    public string Alias { get; }
    public string HelpText { get; }

    public CommandMetaAttribute(string alias, string helpText)
    {
        Alias = alias;
        HelpText = helpText;
    }
}


/// <summary>
/// Strongly-typed application commands using [Description] for hyphenated CLI verbs.
/// </summary>
public enum AppCommand
{
    [Description("list")]
    [CommandMeta("ls", "List all people in the repository")]
    List,

    [Description("add-person")]
    [CommandMeta("add", "Add a new person interactively")]
    AddPerson,

    [Description("show-person")]
    [CommandMeta("show", "Show details for a person (e.g., show-person 1)")]
    ShowPerson,

    [Description("update-person")]
    [CommandMeta("edit", "Update an existing person (e.g., update-person 1)")]
    UpdatePerson,

    [Description("delete-person")]
    [CommandMeta("del", "Delete a person by ID (e.g., delete-person 1)")]
    DeletePerson,

    [Description("help")]
    [CommandMeta("?", "Display available commands")]
    Help,

    [Description("exit")]
    [CommandMeta("quit", "Exit the application")]
    Exit
}

