using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;

namespace MvcConsoleApp
{
    #region 1. Domain Models & Generic Entity Contracts

    /// <summary>
    /// Generic base contract for any entity with a strongly-typed primary key.
    /// Using <typeparamref name="TId"/> allows entities to use int, Guid, string, etc.,
    /// instead of hardcoding a single ID type.
    /// </summary>
    /// <typeparam name="TId">The type of the unique identifier (e.g., int, Guid).</typeparam>
    public interface IEntity<TId>
    {
        TId Id { get; set; }
    }

    /// <summary>
    /// Domain model representing a Person, implementing IEntity with an integer primary key.
    /// </summary>
    public class Person : IEntity<int>
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        public string FullName => $"{FirstName} {LastName}".Trim();
    }

    #endregion

    #region 2. Generic Repository Layer (Two-Parameter Constraints)

    /// <summary>
    /// Generic repository contract supporting both a custom entity type and a custom key type.
    /// 
    /// ANNOTATION — GENERIC CONSTRAINT SYNTAX & HOW IT WORKS:
    ///   where T   : class, IEntity<TId>
    ///   where TId : notnull
    /// 
    /// 1. 'where T : class'
    ///    Restricts T to reference types only (classes, records, interfaces). Structs/primitives
    ///    are rejected at compile time. This allows methods like GetById(TId id) to safely
    ///    return 'T?' (null when an item is not found) without boxing or nullable-struct ambiguity.
    /// 
    /// 2. 'IEntity<TId>' (on T)
    ///    Links the first type parameter (T) to the second type parameter (TId). It guarantees
    ///    to the compiler that any type T passed into the repository implements IEntity<TId>
    ///    and therefore exposes an 'Id' property of the exact type 'TId'.
    /// 
    /// 3. 'where TId : notnull'
    ///    Ensures the key type TId cannot be a nullable type (such as int? or string?).
    ///    This is required because ConcurrentDictionary<TKey, TValue> enforces a 'notnull'
    ///    constraint on TKey so dictionary lookups never receive a null key.
    /// </summary>
    /// <typeparam name="T">The domain entity type.</typeparam>
    /// <typeparam name="TId">The entity's primary key type.</typeparam>
    public interface IRepository<T, TId>
        where T : class, IEntity<TId>
        where TId : notnull
    {
        IEnumerable<T> GetAll();
        T? GetById(TId id);
        T Add(T entity);
        bool Update(T entity);
        bool Delete(TId id);
    }

    /// <summary>
    /// Thread-safe in-memory implementation of IRepository<T, TId>.
    /// 
    /// ANNOTATION — HOW THE CONSTRAINTS ENABLE THIS IMPLEMENTATION:
    /// - Because 'TId : notnull', we can pass TId directly into ConcurrentDictionary<TId, T>.
    /// - Because 'T : IEntity<TId>', we can read and assign 'entity.Id' inside Add() and Update()
    ///   without casting or reflection.
    /// - Because 'Func<TId> idGenerator' is injected via constructor, this repository works
    ///   with ANY key type (int auto-increment, Guid.NewGuid, custom string keys, etc.).
    /// </summary>
    public class InMemoryRepository<T, TId> : IRepository<T, TId>
        where T : class, IEntity<TId>
        where TId : notnull
    {
        private readonly ConcurrentDictionary<TId, T> _store = new();
        private readonly Func<TId> _idGenerator;

        /// <summary>
        /// Initializes the repository with a key-generation strategy (e.g., auto-incrementing int or Guid.NewGuid).
        /// </summary>
        public InMemoryRepository(Func<TId> idGenerator)
        {
            _idGenerator = idGenerator ?? throw new ArgumentNullException(nameof(idGenerator));
        }

        public IEnumerable<T> GetAll() => _store.Values.OrderBy(e => e.Id);

        public T? GetById(TId id)
        {
            // 'T : class' guarantees returning null here represents a missing reference object.
            _store.TryGetValue(id, out var entity);
            return entity;
        }

        public T Add(T entity)
        {
            ArgumentNullException.ThrowIfNull(entity);

            // Safe to assign entity.Id because 'T : IEntity<TId>' guarantees Id has type TId.
            entity.Id = _idGenerator();
            _store[entity.Id] = entity;
            return entity;
        }

        public bool Update(T entity)
        {
            ArgumentNullException.ThrowIfNull(entity);

            // Safe to use entity.Id as a dictionary key because 'TId : notnull'.
            if (!_store.ContainsKey(entity.Id))
                return false;

            _store[entity.Id] = entity;
            return true;
        }

        public bool Delete(TId id) => _store.TryRemove(id, out _);
    }

    #endregion

    #region 3. Command Metadata & Enum Extensions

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

    /// <summary>
    /// Extension methods for converting between CLI strings and AppCommand enum values.
    /// </summary>
    public static class CommandExtensions
    {
        public static string GetVerb(this AppCommand command)
        {
            var field = typeof(AppCommand).GetField(command.ToString());
            var attr = field?.GetCustomAttribute<DescriptionAttribute>();
            return attr?.Description ?? command.ToString().ToLowerInvariant();
        }

        public static CommandMetaAttribute? GetMeta(this AppCommand command)
        {
            var field = typeof(AppCommand).GetField(command.ToString());
            return field?.GetCustomAttribute<CommandMetaAttribute>();
        }

        public static bool TryParseCommand(string? input, out AppCommand command)
        {
            command = default;
            if (string.IsNullOrWhiteSpace(input))
                return false;

            var normalized = input.Trim().ToLowerInvariant();

            foreach (AppCommand candidate in Enum.GetValues<AppCommand>())
            {
                if (candidate.GetVerb().Equals(normalized, StringComparison.OrdinalIgnoreCase))
                {
                    command = candidate;
                    return true;
                }

                var meta = candidate.GetMeta();
                if (meta != null && meta.Alias.Equals(normalized, StringComparison.OrdinalIgnoreCase))
                {
                    command = candidate;
                    return true;
                }
            }

            return false;
        }
    }

    #endregion

    #region 4. Views (UI Presentation Layer)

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

    #endregion

    #region 5. Controller & Declarative Command Router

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

    /// <summary>
    /// Parses raw CLI lines into (Command, Argument) pairs and dispatches via a route table.
    /// </summary>
    public class CommandRouter
    {
        private readonly Dictionary<AppCommand, Action<string?>> _routes;
        private readonly MessageView _messageView;
        private bool _isRunning = true;

        public CommandRouter(PersonController controller, MessageView messageView)
        {
            _messageView = messageView;

            _routes = new Dictionary<AppCommand, Action<string?>>
            {
                [AppCommand.List]         = controller.List,
                [AppCommand.AddPerson]    = controller.Add,
                [AppCommand.ShowPerson]   = controller.Show,
                [AppCommand.UpdatePerson] = controller.Update,
                [AppCommand.DeletePerson] = controller.Delete,
                [AppCommand.Help]         = _ => _messageView.ShowHelp(),
                [AppCommand.Exit]         = _ =>
                {
                    _messageView.ShowInfo("Goodbye!");
                    _isRunning = false;
                }
            };
        }

        public void RunLoop()
        {
            _messageView.ShowWelcome();

            while (_isRunning)
            {
                Console.Write("> ");
                var line = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                var parts = line.Trim().Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
                var verb = parts[0];
                var arg = parts.Length > 1 ? parts[1] : null;

                if (!CommandExtensions.TryParseCommand(verb, out var command))
                {
                    _messageView.ShowError($"Unknown command '{verb}'. Type 'help' for options.");
                    continue;
                }

                if (_routes.TryGetValue(command, out var handler))
                {
                    handler(arg);
                }
            }
        }
    }

    #endregion

    #region 6. Application Entry Point (Composition Root)

    public static class Program
    {
        public static void Main()
        {
            // Key generator function passed into InMemoryRepository<Person, int>.
            // Using Interlocked.Increment ensures thread-safe auto-incrementing integer IDs.
            int nextId = 0;
            IRepository<Person, int> personRepository =
                new InMemoryRepository<Person, int>(() => System.Threading.Interlocked.Increment(ref nextId));

            // Seed initial sample records
            personRepository.Add(new Person { FirstName = "Ada", LastName = "Lovelace", Email = "ada@analytical.org" });
            personRepository.Add(new Person { FirstName = "Grace", LastName = "Hopper", Email = "grace@compiler.mil" });

            // Wire up Views, Controller, and Router
            var messageView = new MessageView();
            var personView = new PersonView();
            var controller = new PersonController(personRepository, personView, messageView);
            var router = new CommandRouter(controller, messageView);

            // Start the CLI loop
            router.RunLoop();
        }
    }

    #endregion
}
