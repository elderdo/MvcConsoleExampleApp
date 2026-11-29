# Abstract PeopleStore - i.e. the Repo

Abstracting PeopleStore behind an interface is a great move, though a specific IPeopleStore interface is usually better here than a fully generic IRepository`<T>`.
In Program_hVe5XZ.cs, PeopleController is directly tied to the concrete PeopleStore class, and Main() also reaches directly into personModel.GetPersonById(id). Introducing an interface decouples your controller from how data is saved (an in-memory LinkedList, SQLite, or a mock in a unit test).

Specific Interface (IPeopleStore) vs. Generic Repository (IRepository`<T>`)

Approach Pros Trade-offs When to Use
Specific Interface (IPeopleStore / IPersonRepository) Clear intent; easy to add person-specific queries later (e.g., FindByLastName); avoids unused CRUD methods. Requires a separate interface per entity type. Best for this app and most modern .NET apps (especially if you later use Entity Framework Core, which already acts as a generic repository).

Generic Repository (IRepository<T, TId>) Eliminates boilerplate if you have 10+ models needing identical GetById, Add, and GetAll methods. Forces every entity to share the same ID type and method signatures; tends to leak database details or become bloated. Large projects with many simple lookup tables that share identical CRUD behavior.

## How to Refactor PeopleStore

- Option 1: Recommended — Specific Interface (IPeopleStore)

  Rename the methods to clean, standard verbs (GetById, Add, GetAll) while keeping the contract focused on Person:

```csharp
public interface IPeopleStore
{
  Person? GetById(int id);
  void Add(Person person);
  IEnumerable<Person> GetAll();
}
public class PeopleStore : IPeopleStore
{
  private readonly LinkedList<Person> \_people = new();

  public Person? GetById(int id) =>
      _people.SingleOrDefault(p => p.Id == id);

  public void Add(Person person)
  {
      person.Id = _people.Count;
      _people.AddLast(person);
  }

  public IEnumerable<Person> GetAll() =>
      _people.ToArray();
}
```

- Option 2: Generic Repository (IRepository`<T>`)

  If you plan to expand this app to store other entities (like Order or Product) with integer IDs, define a base entity interface and a generic repository:

  ```csharp
  public interface IEntity
  {
    int Id { get; set; }
  }

  public class Person : IEntity
  {
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
  }

  public interface IRepository<T> where T : class, IEntity
  {
    T? GetById(int id);
    void Add(T entity);
    IEnumerable<T> GetAll();
  }

  public class InMemoryRepository<T> : IRepository<T> where T : class, IEntity
  {
    private readonly LinkedList<T> \_items = new();

    public T? GetById(int id) =>
        _items.SingleOrDefault(item => item.Id == id);

    public void Add(T entity)
    {
        entity.Id = _items.Count;
        _items.AddLast(entity);
    }

    public IEnumerable<T> GetAll() =>
        _items.ToArray();
  }
  ```

## One Cleanup to Make in PeopleController

In your current Program_hVe5XZ.cs, Main() checks personModel.GetPersonById(id) != null before calling personController.DisplayPeople(id). Once you switch to an interface, keep all data access inside PeopleController so Main() never touches the store directly:

```csharp
public IView DisplayPerson(int id)
{
  var person = \_store.GetById(id);
  return person is not null
  ? new DisplayPersonView(person)
  : new MessageView($"No person found with ID {id}.");
}
```

If you'd like to apply this refactoring to your file, let me know:
• Whether you prefer IPeopleStore or the generic IRepository`<T>`
• If you want an updated, annotated Program.cs download with MessageView and clean controller routing included
