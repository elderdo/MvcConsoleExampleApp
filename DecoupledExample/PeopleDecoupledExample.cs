using System;
using System.Collections.Generic;
using System.Linq;

namespace ConsoleAppkucation4.Decoupled;

// =============================================================================
// 1. MODEL & DATA ACCESS LAYER
// =============================================================================
// What is the Model?
// The Model represents your core data and the rules for saving/retrieving it.
// Notice that this entire section has ZERO knowledge of buttons, textboxes, 
// or the console. It can be reused in a web app, desktop app, or mobile app.

/// <summary>
/// Represents a single person record in our application.
/// </summary>
public class Person
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    
    // Overriding ToString() controls how this object appears as plain text.
    // UI controls like ListBoxes or ComboBoxes automatically call ToString() 
    // when displaying objects!
    public override string ToString() => $"{Id} - {FirstName} {LastName}";
}

/// <summary>
/// THE CONTRACT FOR DATA STORAGE:
/// By defining an interface (starting with 'I'), we decouple *what* operations
/// are needed from *how* they are actually saved.
/// Today we save to memory; tomorrow we could swap in a SQL database without 
/// changing a single line of code in our Controller!
/// </summary>
public interface IPeopleStore
{
    Person? GetPersonById(int id);
    void StorePerson(Person person);
    IEnumerable<Person> GetAllPeople();
}

/// <summary>
/// Concrete implementation of IPeopleStore that stores people in RAM using a LinkedList.
/// </summary>
public class PeopleStore : IPeopleStore
{
    private readonly LinkedList<Person> _people = new();

    // Searches the list for a person matching the given ID, or returns null if not found.
    public Person? GetPersonById(int id) => 
        _people.SingleOrDefault(p => p.Id == id);

    // Assigns a sequential ID based on the current item count and appends the person.
    public void StorePerson(Person person)
    {
        person.Id = _people.Count;
        _people.AddLast(person);
    }

    // Returns a snapshot array of all stored people so callers cannot accidentally 
    // modify our internal LinkedList directly.
    public IEnumerable<Person> GetAllPeople() => 
        _people.ToArray();
}

// =============================================================================
// 2. VIEW INTERFACE (THE UI CONTRACT)
// =============================================================================
// Why do we need an IPeopleView interface?
// In traditional apps, the Controller directly references a Form or Window.
// That creates "tight coupling"—you can't run or test your logic without opening a window.
// Instead, IPeopleView defines a "remote control" contract:
//   - Properties = Textboxes the Controller can read from.
//   - Methods    = Labels/Lists the Controller can send data to.
//   - Events     = Buttons the user can click to notify the Controller.

public interface IPeopleView
{
    // --- Control Data (Inputs) ---
    // These properties represent what the user typed into textboxes on the screen.
    string FirstNameInput { get; }
    string LastNameInput { get; }
    string SearchIdInput { get; }

    // --- Control Outputs (Display) ---
    // The Controller calls these methods to push updated data back onto the screen.
    void DisplayPeopleList(IEnumerable<Person> people);
    void DisplaySinglePerson(Person person);
    void ShowStatusMessage(string message);
    void ClearInputs();

    // --- Control Events (User Actions) ---
    // Events follow the Observer (Publish/Subscribe) pattern:
    // The View "publishes" (raises) an event when a button is clicked.
    // The Controller "subscribes" (listens) to react to that click.
    event EventHandler? AddPersonClicked;
    event EventHandler? ShowPersonClicked;
    event EventHandler? ListPeopleClicked;
}

// =============================================================================
// 3. CONTROLLER / PRESENTER (THE BRAIN)
// =============================================================================
// What does the Controller do?
// It sits in the middle between the View (UI) and the Store (Data).
// 1. It listens for user events coming from IPeopleView.
// 2. It reads inputs from IPeopleView and validates them.
// 3. It asks IPeopleStore to save or fetch data.
// 4. It tells IPeopleView what to display on screen.

public class PeopleController
{
    // Private readonly fields hold references to our injected dependencies.
    private readonly IPeopleView _view;
    private readonly IPeopleStore _store;

    /// <summary>
    /// DEPENDENCY INJECTION (Constructor Injection):
    /// Notice that PeopleController does NOT use the 'new' keyword to create 
    /// a View or a Store. Instead, they are passed ("injected") into the constructor.
    /// This makes the Controller completely independent of any specific UI or database.
    /// </summary>
    public PeopleController(IPeopleView view, IPeopleStore store)
    {
        _view = view;
        _store = store;

        // Wire up event listeners: "When the View raises AddPersonClicked, 
        // run my OnAddPersonClicked method."
        _view.AddPersonClicked += OnAddPersonClicked;
        _view.ShowPersonClicked += OnShowPersonClicked;
        _view.ListPeopleClicked += OnListPeopleClicked;
    }

    // Event handler triggered when the user clicks the "Add Person" button.
    private void OnAddPersonClicked(object? sender, EventArgs e)
    {
        // Step 1: Validate the user's input from the View's textboxes.
        if (string.IsNullOrWhiteSpace(_view.FirstNameInput) || 
            string.IsNullOrWhiteSpace(_view.LastNameInput))
        {
            _view.ShowStatusMessage("Please enter both First and Last Name.");
            return; // Stop early if validation fails
        }

        // Step 2: Build a clean Model object using the validated input.
        var person = new Person 
        { 
            FirstName = _view.FirstNameInput.Trim(), 
            LastName = _view.LastNameInput.Trim() 
        };

        // Step 3: Save the new person using the injected data store.
        _store.StorePerson(person);
        
        // Step 4: Update the UI controls to reflect the new state.
        _view.ClearInputs();
        _view.ShowStatusMessage($"Saved: {person}");
        _view.DisplayPeopleList(_store.GetAllPeople()); // Automatically refresh the list
    }

    // Event handler triggered when the user clicks the "Show Person" button.
    private void OnShowPersonClicked(object? sender, EventArgs e)
    {
        // Step 1: Validate that the SearchId textbox actually contains a number.
        // Keeping validation here prevents UI code from getting cluttered with business rules.
        if (!int.TryParse(_view.SearchIdInput, out int id))
        {
            _view.ShowStatusMessage("Invalid ID. Please enter a number.");
            return;
        }

        // Step 2: Query the data store for that ID.
        var person = _store.GetPersonById(id);
        if (person == null)
        {
            _view.ShowStatusMessage($"No person found with ID {id}.");
            return;
        }

        // Step 3: Tell the View to show the found person.
        _view.DisplaySinglePerson(person);
        _view.ShowStatusMessage($"Loaded person ID {id}.");
    }

    // Event handler triggered when the user clicks the "List All People" button.
    private void OnListPeopleClicked(object? sender, EventArgs e)
    {
        var allPeople = _store.GetAllPeople();
        _view.DisplayPeopleList(allPeople);
        _view.ShowStatusMessage($"Showing {allPeople.Count()} people.");
    }
}

// =============================================================================
// 4. REAL UI VIEW EXAMPLE (COMMENTED OUT FOR REFERENCE)
// =============================================================================
// Below is how a real Windows Forms screen implements IPeopleView.
// Notice how "dumb" (thin) this UI class is: it contains ZERO 'if' statements,
// ZERO validation, and ZERO database logic. It just passes clicks and text along.
/* 
public partial class PeopleForm : Form, IPeopleView
{
    // Interface events that the Controller subscribes to
    public event EventHandler? AddPersonClicked;
    public event EventHandler? ShowPersonClicked;
    public event EventHandler? ListPeopleClicked;

    public PeopleForm()
    {
        InitializeComponent();

        // Translate real WinForms Button Clicks into IPeopleView events.
        // 'Invoke(this, EventArgs.Empty)' notifies any subscribed Controller.
        btnAdd.Click += (s, e) => AddPersonClicked?.Invoke(this, EventArgs.Empty);
        btnShow.Click += (s, e) => ShowPersonClicked?.Invoke(this, EventArgs.Empty);
        btnList.Click += (s, e) => ListPeopleClicked?.Invoke(this, EventArgs.Empty);
    }

    // Map IPeopleView input properties directly to WinForms TextBox controls
    public string FirstNameInput => txtFirstName.Text;
    public string LastNameInput => txtLastName.Text;
    public string SearchIdInput => txtSearchId.Text;

    // Update WinForms controls when the Controller calls output methods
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
// 5. SIMULATED CONSOLE VIEW (RUNNABLE TEST HARNESS)
// =============================================================================
// Because we don't have a graphical window open in a Console project, 
// SimulatedControlView pretends to be a graphical screen!
// - Its string properties act like TextBoxes.
// - Its Simulate...Click() methods act like a user pressing buttons with a mouse.
// - Its Display...() methods print to the console instead of drawing pixels.

public class SimulatedControlView : IPeopleView
{
    // Simulated TextBoxes
    public string FirstNameInput { get; set; } = string.Empty;
    public string LastNameInput { get; set; } = string.Empty;
    public string SearchIdInput { get; set; } = string.Empty;

    // Interface Events
    public event EventHandler? AddPersonClicked;
    public event EventHandler? ShowPersonClicked;
    public event EventHandler? ListPeopleClicked;

    // Helper methods to mimic a user clicking buttons on a form.
    // Calling AddPersonClicked?.Invoke(...) fires the event so the Controller reacts!
    public void SimulateAddButtonClick() => AddPersonClicked?.Invoke(this, EventArgs.Empty);
    public void SimulateShowButtonClick() => ShowPersonClicked?.Invoke(this, EventArgs.Empty);
    public void SimulateListButtonClick() => ListPeopleClicked?.Invoke(this, EventArgs.Empty);

    // Simulated ListBox output
    public void DisplayPeopleList(IEnumerable<Person> people)
    {
        Console.WriteLine("--- People List Control ---");
        foreach (var p in people)
        {
            Console.WriteLine($"  {p}");
        }
    }

    // Simulated Details Label output
    public void DisplaySinglePerson(Person person) => 
        Console.WriteLine($"[Details Box]: {person}");

    // Simulated Status Bar output
    public void ShowStatusMessage(string message) => 
        Console.WriteLine($"[Status Bar]: {message}");

    // Clears the simulated textboxes after a person is successfully saved
    public void ClearInputs()
    {
        FirstNameInput = string.Empty;
        LastNameInput = string.Empty;
    }
}

// =============================================================================
// 6. COMPOSITION ROOT (APPLICATION STARTUP & SIMULATION)
// =============================================================================
// The "Composition Root" is the single place at application startup where all
// independent pieces (Model, View, Controller) are created and wired together.

public class Program
{
    public static void Main()
    {
        // STEP 1: Instantiate the concrete Model (Data Store) and View (UI).
        // (In production apps, a DI container like Microsoft.Extensions.DependencyInjection
        // often automates Steps 1 and 2 for you.)
        IPeopleStore store = new PeopleStore();
        var view = new SimulatedControlView();
        
        // STEP 2: Inject both dependencies into the Controller.
        // As soon as this line runs, the Controller subscribes to the View's events.
        var controller = new PeopleController(view, store);

        // STEP 3: Run the UI Simulation!
        // Watch how we ONLY interact with 'view' below—we never call methods on 
        // 'controller' or 'store' directly. Everything happens through events!

        // Action A: User types "Ada Lovelace" and clicks the "Add" button.
        Console.WriteLine(">> User types 'Ada Lovelace' and clicks Add...");
        view.FirstNameInput = "Ada";
        view.LastNameInput = "Lovelace";
        view.SimulateAddButtonClick(); // Fires AddPersonClicked -> Controller saves & updates UI!
        Console.WriteLine();

        // Action B: User types "Alan Turing" and clicks the "Add" button.
        Console.WriteLine(">> User types 'Alan Turing' and clicks Add...");
        view.FirstNameInput = "Alan";
        view.LastNameInput = "Turing";
        view.SimulateAddButtonClick();
        Console.WriteLine();

        // Action C: User searches for ID "0" (Ada) and clicks "Show".
        Console.WriteLine(">> User types '0' in Search Box and clicks Show...");
        view.SearchIdInput = "0";
        view.SimulateShowButtonClick(); // Fires ShowPersonClicked -> Controller finds & displays Ada!
        Console.WriteLine();

        // Action D: User searches for ID "99" (doesn't exist) and clicks "Show".
        Console.WriteLine(">> User types '99' in Search Box and clicks Show...");
        view.SearchIdInput = "99";
        view.SimulateShowButtonClick(); // Controller catches missing ID & displays friendly status message!
    }
}
