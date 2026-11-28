using System;
using System.Collections.Generic;
using System.Text;

using MvcConsoleApp;

namespace MvcConsoleApp.Views;

/// <summary>
/// Handles general application chrome, banners, prompts, help menus, and color-coded status feedback.
/// </summary>
public class MessageView
{
    public void ShowWelcome()
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("==========================================================");
        Console.WriteLine("   Person Manager CLI (Generic IRepository<T, TId> MVC)   ");
        Console.WriteLine("==========================================================");
        Console.ResetColor();
        Console.WriteLine("Type 'help' or '?' to view available commands.");
    }

    public void ShowHelp()
    {
        Console.WriteLine("Available Commands:");
        Console.WriteLine(new string('-', 66));
        foreach (AppCommand cmd in Enum.GetValues<AppCommand>())
        {
            var verb = cmd.GetVerb();
            var meta = cmd.GetMeta();
            var alias = meta != null ? $"({meta.Alias})" : string.Empty;
            var desc = meta?.HelpText ?? string.Empty;
            Console.WriteLine($"  {verb,-16} {alias,-8} {desc}");
        }
        Console.WriteLine(new string('-', 66));
    }

    public void ShowSuccess(string message) => WriteColored($"[OK] {message}", ConsoleColor.Green);

    public void ShowError(string message) => WriteColored($"[ERROR] {message}", ConsoleColor.Red);

    public void ShowInfo(string message) => WriteColored($"[INFO] {message}", ConsoleColor.Yellow);

    public string Prompt(string label, string? defaultValue = null)
    {
        if (!string.IsNullOrEmpty(defaultValue))
            Console.Write($"{label} [{defaultValue}]: ");
        else
            Console.Write($"{label}: ");

        var input = Console.ReadLine()?.Trim();
        return string.IsNullOrEmpty(input) && defaultValue != null ? defaultValue : (input ?? string.Empty);
    }

    private static void WriteColored(string text, ConsoleColor color)
    {
        Console.ForegroundColor = color;
        Console.WriteLine(text);
        Console.ResetColor();
    }
}
