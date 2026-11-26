using System.ComponentModel;

namespace ConsoleAppkucation4;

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

public enum DosCommand
{
    [Description("list")]
    List,
    [Description("add-person")]
    AddPerson,
    [Description("show-person")]
    ShowPerson
}
class Program
{
    static void Main(string[] args)
    {
        var personModel = new PeopleStore();
        var personController = new PeopleController(personModel);

        personController.ListPeople();
        const string ListCmd = "list";
        const string ListCmdShort = "l";
        const string AddPersonCmd = "add-person";
        const string AddPersonCmdShort = "a";
        const string ShowPersonCmd = "show-person";
        const string ShowPersonCmdShort = "s";
        const string QuitCmd = "quit";
        const string QuitCmdShort = "q";
        while (true)
        {
            Console.Write($"Commands: {ListCmd} or {ListCmdShort}, {AddPersonCmd} or {AddPersonCmdShort}, {ShowPersonCmd} or {ShowPersonCmdShort}, {QuitCmd} or {QuitCmdShort}: ");
            var input = Console.ReadLine();
            if (input == ListCmd || input == ListCmdShort)
                personController.ListPeople().Render();
            else if (input == AddPersonCmd || input == AddPersonCmdShort)
            {
                Console.Write("Enter First Name: ");
                var firstName = Console.ReadLine();
                Console.Write("Enter Last Name: ");
                var lastName = Console.ReadLine();
                personController.AddPerson(firstName, lastName).Render();
            }
            else if (input == ShowPersonCmd || input == ShowPersonCmdShort)
            {
                Console.Write("Enter Person's GUID: ");
                var id = (int) Convert.ToInt32(Console.ReadLine());
                personController.DisplayPeople(id).Render();
            } 
            else if (input == QuitCmd || input == QuitCmdShort) {
                break;
            }

        }
        Console.ReadKey();
    }
}
