using System;
using System.Collections.Generic;
using System.Text;

using MvcConsoleApp.Models;

namespace MvcConsoleApp.Repositories;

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

