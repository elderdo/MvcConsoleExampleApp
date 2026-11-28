namespace MvcConsoleApp.Models;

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


