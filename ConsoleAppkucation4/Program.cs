using System.Reflection; // Needed to read custom [Command] labels attached to our enum

namespace ConsoleAppkucation4;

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

// see https://www.youtube.com/watch?v=DzDAjbBBRyI&t=260s regarding the
// MVC tech - the dos commands were add-ons to the YouTube course
// -----------------------------------------------------------------------------
// 4. MODEL (DATA & STORAGE)
// Represents the raw data and how it is saved in memory.
// -----------------------------------------------------------------------------
class Person
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
}

class PeopleStore
{
    private readonly LinkedList<Person> people;

    public PeopleStore()
    {
        people = new LinkedList<Person>();
    }

    // Searches the list for a person with a matching ID, or returns null if not found
    public Person? GetPersonById(int id)
    {
        return people.SingleOrDefault(p => p.Id == id);
    }

    // Assigns a sequential ID (0, 1, 2...) and adds the person to the end of the list
    public void StorePerson(Person person)
    {
        person.Id = people.Count;
        people.AddLast(person);
    }

    // Returns a safe snapshot array of everyone currently stored
    public IEnumerable<Person> GetAllPeople()
    {
        return people.ToArray();
    }
}

// -----------------------------------------------------------------------------
// 5. VIEWS (DISPLAY / UI)
// Responsible ONLY for printing information to the console screen.
// -----------------------------------------------------------------------------
interface IView
{
    void Render(); // Every view promises to have a Render() method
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
        Console.WriteLine($"{person.Id} - {person.FirstName} - {person.LastName}");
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
        Console.WriteLine($"Saved: {person.Id} - {person.FirstName} - {person.LastName}");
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
        // Wraps each Person in a DisplayPersonView and prints them one by one
        people.Select(p => new DisplayPersonView(p))
              .ToList()
              .ForEach(view => view.Render());
    }
}

// -----------------------------------------------------------------------------
// 6. CONTROLLER (BRAIN / MIDDLEMAN)
// Connects user actions to the data store and decides which View to show back.
// -----------------------------------------------------------------------------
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
        var person = store.GetPersonById(id)!;
        return new DisplayPersonView(person);
    }
}

// -----------------------------------------------------------------------------
// 7. MAIN ENTRY POINT (APPLICATION LOOP)
// -----------------------------------------------------------------------------
class Program
{
    static void Main(string[] args)
    {
        // Set up our data storage and controller
        var personModel = new PeopleStore();
        var personController = new PeopleController(personModel);

        // Build the prompt string once before the loop starts
        string prompt = CommandExtensions.BuildPrompt();

        // Infinite loop: keeps asking for commands until the user chooses Quit
        while (true)
        {
            Console.Write(prompt);
            var input = Console.ReadLine();

            // Try to match what the user typed to a valid DosCommand
            if (!CommandExtensions.TryParseCommand(input, out var command))
            {
                Console.WriteLine("Invalid command. Please try again.");
                continue; // Jump back to the top of the while loop
            }

            // Route the valid command to the right action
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
                    // TryParse safely checks if the user actually typed a valid integer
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
                    return; // Exits Main(), which cleanly closes the program
            }
        }
    }
}
