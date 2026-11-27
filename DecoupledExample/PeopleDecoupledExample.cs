using System;
using System.Collections.Generic;
using System.Linq;

namespace ConsoleAppkucation4.Decoupled;

// =============================================================================
// 1. MODEL & DATA ACCESS (With Interface for Dependency Injection)
// =============================================================================
public class Person
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    
    // Helpful for binding directly to UI ListBoxes or ComboBoxes
    public override string ToString() => $"{Id} - {FirstName} {LastName}";
}

// Interface enables Dependency Injection and Unit Testing
public interface IPeopleStore
{
    Person? GetPersonById(int id);
    void StorePerson(Person person);
    IEnumerable<Person> GetAllPeople();
}

public class PeopleStore : IPeopleStore
{
    private readonly LinkedList<Person> _people = new();

    public Person? GetPersonById(int id) => 
        _people.SingleOrDefault(p => p.Id == id);

    public void StorePerson(Person person)
    {
        person.Id = _people.Count;
        _people.AddLast(person);
    }

    public IEnumerable<Person> GetAllPeople() => 
        _people.ToArray();
}

// =============================================================================
// 2. VIEW INTERFACE (Abstracts UI Controls, Data, and Events)
// =============================================================================
public interface IPeopleView
{
    // --- Control Data (Properties representing TextBoxes / Inputs) ---
    string FirstNameInput { get; }
    string LastNameInput { get; }
    string SearchIdInput { get; }

    // --- Control Outputs (Methods to update Lists / Labels) ---
    void DisplayPeopleList(IEnumerable<Person> people);
    void DisplaySinglePerson(Person person);
    void ShowStatusMessage(string message);
    void ClearInputs();

    // --- Control Events (Representing Button Clicks / Dropdown Selections) ---
    event EventHandler? AddPersonClicked;
    event EventHandler? ShowPersonClicked;
    event EventHandler? ListPeopleClicked;
}

// =============================================================================
// 3. CONTROLLER / PRESENTER (The Brain - Zero UI Knowledge)
// =============================================================================
public class PeopleController
{
    private readonly IPeopleView _view;
    private readonly IPeopleStore _store;

    // Both the View and the Store are injected via the constructor
    public PeopleController(IPeopleView view, IPeopleStore store)
    {
        _view = view;
        _store = store;

        // Subscribe to the View's control events
        _view.AddPersonClicked += OnAddPersonClicked;
        _view.ShowPersonClicked += OnShowPersonClicked;
        _view.ListPeopleClicked += OnListPeopleClicked;
    }

    private void OnAddPersonClicked(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(_view.FirstNameInput) || 
            string.IsNullOrWhiteSpace(_view.LastNameInput))
        {
            _view.ShowStatusMessage("Please enter both First and Last Name.");
            return;
        }

        var person = new Person 
        { 
            FirstName = _view.FirstNameInput.Trim(), 
            LastName = _view.LastNameInput.Trim() 
        };

        _store.StorePerson(person);
        
        _view.ClearInputs();
        _view.ShowStatusMessage($"Saved: {person}");
        _view.DisplayPeopleList(_store.GetAllPeople()); // Automatically refresh list
    }

    private void OnShowPersonClicked(object? sender, EventArgs e)
    {
        // Validation moved out of Main() and into the Controller!
        if (!int.TryParse(_view.SearchIdInput, out int id))
        {
            _view.ShowStatusMessage("Invalid ID. Please enter a number.");
            return;
        }

        var person = _store.GetPersonById(id);
        if (person == null)
        {
            _view.ShowStatusMessage($"No person found with ID {id}.");
            return;
        }

        _view.DisplaySinglePerson(person);
        _view.ShowStatusMessage($"Loaded person ID {id}.");
    }

    private void OnListPeopleClicked(object? sender, EventArgs e)
    {
        var allPeople = _store.GetAllPeople();
        _view.DisplayPeopleList(allPeople);
        _view.ShowStatusMessage($"Showing {allPeople.Count()} people.");
    }
}

// =============================================================================
// 4. CONCRETE VIEW EXAMPLE (How a Windows Form or UI Class Implements It)
// =============================================================================
/* 
// Example of how a WinForms Form wires its controls to IPeopleView:

public partial class PeopleForm : Form, IPeopleView
{
    public event EventHandler? AddPersonClicked;
    public event EventHandler? ShowPersonClicked;
    public event EventHandler? ListPeopleClicked;

    public PeopleForm()
    {
        InitializeComponent();

        // Forward raw button click events to the interface events
        btnAdd.Click += (s, e) => AddPersonClicked?.Invoke(this, EventArgs.Empty);
        btnShow.Click += (s, e) => ShowPersonClicked?.Invoke(this, EventArgs.Empty);
        btnList.Click += (s, e) => ListPeopleClicked?.Invoke(this, EventArgs.Empty);
    }

    // Bind interface properties directly to TextBox controls
    public string FirstNameInput => txtFirstName.Text;
    public string LastNameInput => txtLastName.Text;
    public string SearchIdInput => txtSearchId.Text;

    // Update UI controls when the Controller tells the View to display data
    public void DisplayPeopleList(IEnumerable<Person> people)
    {
        lstPeople.DataSource = people.ToList();
    }

    public void DisplaySinglePerson(Person person)
    {
        lblSelectedPerson.Text = person.ToString();
    }

    public void ShowStatusMessage(string message)
    {
        lblStatus.Text = message;
    }

    public void ClearInputs()
    {
        txtFirstName.Clear();
        txtLastName.Clear();
    }
}
*/

// =============================================================================
// 5. SIMULATED CONSOLE VIEW (To run this immediately in your Console App!)
// =============================================================================
public class SimulatedControlView : IPeopleView
{
    public string FirstNameInput { get; set; } = string.Empty;
    public string LastNameInput { get; set; } = string.Empty;
    public string SearchIdInput { get; set; } = string.Empty;

    public event EventHandler? AddPersonClicked;
    public event EventHandler? ShowPersonClicked;
    public event EventHandler? ListPeopleClicked;

    // Methods to simulate a user clicking buttons on a screen
    public void SimulateAddButtonClick() => AddPersonClicked?.Invoke(this, EventArgs.Empty);
    public void SimulateShowButtonClick() => ShowPersonClicked?.Invoke(this, EventArgs.Empty);
    public void SimulateListButtonClick() => ListPeopleClicked?.Invoke(this, EventArgs.Empty);

    public void DisplayPeopleList(IEnumerable<Person> people)
    {
        Console.WriteLine("--- People List Control ---");
        foreach (var p in people) Console.WriteLine($"  {p}");
    }

    public void DisplaySinglePerson(Person person) => 
        Console.WriteLine($"[Details Box]: {person}");

    public void ShowStatusMessage(string message) => 
        Console.WriteLine($"[Status Bar]: {message}");

    public void ClearInputs()
    {
        FirstNameInput = string.Empty;
        LastNameInput = string.Empty;
    }
}

// =============================================================================
// 6. COMPOSITION ROOT (Wiring Dependencies Together)
// =============================================================================
public class Program
{
    public static void Main()
    {
        // 1. Create dependencies (In larger apps, a DI Container does this automatically)
        IPeopleStore store = new PeopleStore();
        var view = new SimulatedControlView();
        
        // 2. Inject dependencies into the Controller
        var controller = new PeopleController(view, store);

        // 3. Simulate User Interactions with Controls
        view.FirstNameInput = "Ada";
        view.LastNameInput = "Lovelace";
        view.SimulateAddButtonClick(); // Triggers AddPersonClicked event!

        view.FirstNameInput = "Alan";
        view.LastNameInput = "Turing";
        view.SimulateAddButtonClick();

        view.SearchIdInput = "0";
        view.SimulateShowButtonClick(); // Triggers ShowPersonClicked event!

        view.SearchIdInput = "99";
        view.SimulateShowButtonClick(); // Triggers validation error cleanly!
    }
}
