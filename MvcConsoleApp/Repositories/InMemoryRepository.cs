

namespace MvcConsoleApp.Repositories;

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
