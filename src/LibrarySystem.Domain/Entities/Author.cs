namespace LibrarySystem.Domain.Entities;

public class Author
{
    private Author() { }    //Prevents from creating an empty author and setting data manually.
                            //but EF Core can use it later when it loads data from the database.
    public void Rename(string fullName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(fullName);
        FullName = fullName.Trim();
    }

    public Author(string fullName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(fullName); //If fullName is null, empty (""),
                                                             //or only spaces (" "), throw an exception.
        this.FullName = fullName.Trim();
    }

    public int Id { get; private set; } // Anyone can read the value but cannot modify it.
    public string FullName { get; private set; } = string.Empty; //Everyone can read it, only the Author class can change it,
                                                                 //and it starts as an empty string.
    public ICollection<Book> Books { get; private set; } = new List<Book>(); //List of Book objects that belong to
                                                                             //this author.
}
