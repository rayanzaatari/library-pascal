namespace LibrarySystem.Domain.Entities;

public class Category
{
    private Category() { }   // used by EF Core

    public void Rename(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        Name = name.Trim();
    }

    public Category(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        this.Name = name.Trim();
    }

    public int Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public ICollection<Book> Books { get; private set; } = new List<Book>();
}