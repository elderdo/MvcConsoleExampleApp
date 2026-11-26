using System.ComponentModel;

namespace ConsoleAppkucation4;

using System.Reflection;

[AttributeUsage(AttributeTargets.Field)]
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

public static class CommandExtensions
{
    public static CommandAttribute GetMetadata(this DosCommand command)
    {
        var field = typeof(DosCommand).GetField(command.ToString());
        return field?.GetCustomAttribute<CommandAttribute>()
               ?? throw new InvalidOperationException($"Missing CommandAttribute on {command}");
    }

    public static string BuildPrompt()
    {
        var items = Enum.GetValues<DosCommand>()
                        .Select(c => c.GetMetadata())
                        .Select(m => $"{m.Name} or {m.ShortName}");

        return $"Commands: {string.Join(", ", items)}: ";
    }

    public static bool TryParseCommand(string? input, out DosCommand result)
    {
        if (!string.IsNullOrWhiteSpace(input))
        {
            var trimmed = input.Trim();
            foreach (var cmd in Enum.GetValues<DosCommand>())
            {
                var meta = cmd.GetMetadata();
                if (trimmed.Equals(meta.Name, StringComparison.OrdinalIgnoreCase) ||
                    trimmed.Equals(meta.ShortName, StringComparison.OrdinalIgnoreCase))
                {
                    result = cmd;
                    return true;
                }
            }
        }

        result = default;
        return false;
    }
}

class Person
{
    public int Id { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
}

class PeopleStore
{
    private readonly LinkedList<Person> people;

    public PeopleStore()
    {
        people = new LinkedList<Person>();
    }

    public Person GetPersonById(int id)
    {
        return people.SingleOrDefault(p => p.Id == id);
    }

    public void StorePerson(Person person)
    {
        person.Id = people.Count;
        people.AddLast(person);
    }

    public IEnumerable<Person> GetAllPeople()
    {
        return people.ToArray();
    }
}

interface IView
{
    void Render();
}

class DisplayPersonView : IView
{
    private readonly Person person;

    public DisplayPersonView(Person person)
    {
        this.person = person;
    }

    public void Render()
    {
        Console.WriteLine("{0} - {1} - {2}", person.Id, person.FirstName, person.LastName);
    }
}

class ConfirmPersonView : IView
{
    private readonly Person person;

    public ConfirmPersonView(Person person)
    {
        this.person = person;
    }

    public void Render()
    {
        Console.WriteLine($"{person.Id} - {person.FirstName} - {person.LastName}");
    }
}

class DisplayPeopleView : IView
{
    private readonly IEnumerable<Person> people;
    
    public DisplayPeopleView(IEnumerable<Person> people)
    {
        this.people = people;        
    }

    public void Render()
    {
        people.Select(p => new DisplayPersonView(p)).ToList().ForEach(p => p.Render());
    }
}

class PeopleController
{
    private readonly PeopleStore store;

    public PeopleController(PeopleStore store)
    {
        this.store = store;    
    }

    public IView ListPeople()
    {
        return new DisplayPeopleView(store.GetAllPeople());
    }
    public IView AddPerson(string firstName, string lastName)
    {
        var person = new Person { FirstName = firstName, LastName = lastName };
        store.StorePerson(person);
        return new ConfirmPersonView(person);
    }

    public IView DisplayPeople(int id)
    {
        var person = store.GetPersonById(id);
        return new DisplayPersonView(person);
    }
}

class Program
{
    static void Main(string[] args)
    {
        var personModel = new PeopleStore();
        var personController = new PeopleController(personModel);

        string prompt = CommandExtensions.BuildPrompt();

        while (true)
        {
            Console.Write(prompt);
            var input = Console.ReadLine();

            if (!CommandExtensions.TryParseCommand(input, out var command))
            {
                Console.WriteLine("Invalid command. Please try again.");
                continue;
            }

            switch (command)
            {
                case DosCommand.List:
                    personController.ListPeople().Render();
                    break;

                case DosCommand.AddPerson:
                    Console.Write("Enter First Name: ");
                    var firstName = Console.ReadLine() ?? string.Empty;
                    Console.Write("Enter Last Name: ");
                    var lastName = Console.ReadLine() ?? string.Empty;
                    personController.AddPerson(firstName, lastName).Render();
                    break;

                case DosCommand.ShowPerson:
                    Console.Write("Enter Person's ID: ");
                    if (int.TryParse(Console.ReadLine(), out int id))
                    {
                        var person = personModel.GetPersonById(id);
                        if (person != null)
                            personController.DisplayPeople(id).Render();
                        else
                            Console.WriteLine($"No person found with ID {id}.");
                    }
                    else
                    {
                        Console.WriteLine("Invalid ID. Please enter a number.");
                    }
                    break;

                case DosCommand.Quit:
                    return;
            }
        }
    }
}
