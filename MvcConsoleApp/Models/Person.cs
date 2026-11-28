namespace MvcConsoleApp.Models;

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
