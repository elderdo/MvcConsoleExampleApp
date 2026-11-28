using System;
using System.Collections.Generic;
using System.Text;

using MvcConsoleApp.Models;

namespace MvcConsoleApp.Views;

/// <summary>
/// Handles domain-specific formatting for Person entities.
/// </summary>
public class PersonView
{
    public void RenderList(IEnumerable<Person> people)
    {
        var items = people.ToList();
        if (items.Count == 0)
        {
            Console.WriteLine("No records found.");
            return;
        }

        Console.WriteLine(new string('-', 62));
        foreach (var p in items)
        {
            Console.WriteLine($"{p.Id,-5} {p.FullName,-25} {p.Email,-30}");
        }
        Console.WriteLine();
    }

    public void RenderDetails(Person person)
    {
        Console.WriteLine("--- Person Details ---");
        Console.WriteLine($"  ID         : {person.Id}");
        Console.WriteLine($"  First Name : {person.FirstName}");
        Console.WriteLine($"  Last Name  : {person.LastName}");
        Console.WriteLine($"  Email      : {person.Email}");
        Console.WriteLine("----------------------");
    }
}

