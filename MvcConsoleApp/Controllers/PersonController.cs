namespace MvcConsoleApp.Controllers;

/// <summary>
/// Coordinates user commands between the generic IRepository<Person, int> and the Views.
/// </summary>
public class PersonController
{
    private readonly IRepository<Person, int> _repository;
    private readonly PersonView _personView;
    private readonly MessageView _messageView;

    public PersonController(
        IRepository<Person, int> repository,
        PersonView personView,
        MessageView messageView)
    {
        _repository = repository;
        _personView = personView;
        _messageView = messageView;
    }

    public void List(string? _)
    {
        var people = _repository.GetAll();
        _personView.RenderList(people);
    }

    public void Add(string? _)
    {
        _messageView.ShowInfo("Enter details for the new person:");
        var firstName = _messageView.Prompt("First Name");
        var lastName = _messageView.Prompt("Last Name");
        var email = _messageView.Prompt("Email");

        if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName))
        {
            _messageView.ShowError("First name and last name are required.");
            return;
        }

        var created = _repository.Add(new Person
        {
            FirstName = firstName,
            LastName = lastName,
            Email = email
        });

        _messageView.ShowSuccess($"Added '{created.FullName}' with ID {created.Id}.");
    }

    public void Show(string? arg)
    {
        if (!TryResolveId(arg, out var id))
            return;

        var person = _repository.GetById(id);
        if (person is null)
        {
            _messageView.ShowError($"Person with ID {id} was not found.");
            return;
        }

        _personView.RenderDetails(person);
    }

    public void Update(string? arg)
    {
        if (!TryResolveId(arg, out var id))
            return;

        var existing = _repository.GetById(id);
        if (existing is null)
        {
            _messageView.ShowError($"Person with ID {id} was not found.");
            return;
        }

        _messageView.ShowInfo($"Updating '{existing.FullName}' (press Enter to keep current value):");
        existing.FirstName = _messageView.Prompt("First Name", existing.FirstName);
        existing.LastName = _messageView.Prompt("Last Name", existing.LastName);
        existing.Email = _messageView.Prompt("Email", existing.Email);

        if (_repository.Update(existing))
            _messageView.ShowSuccess($"Updated person ID {id}.");
        else
            _messageView.ShowError($"Failed to update person ID {id}.");
    }

    public void Delete(string? arg)
    {
        if (!TryResolveId(arg, out var id))
            return;

        if (_repository.Delete(id))
            _messageView.ShowSuccess($"Deleted person ID {id}.");
        else
            _messageView.ShowError($"Person with ID {id} was not found.");
    }

    private bool TryResolveId(string? arg, out int id)
    {
        var raw = string.IsNullOrWhiteSpace(arg)
            ? _messageView.Prompt("Enter Person ID")
            : arg;

        if (int.TryParse(raw, out id))
            return true;

        _messageView.ShowError($"'{raw}' is not a valid integer ID.");
        return false;
    }
}
