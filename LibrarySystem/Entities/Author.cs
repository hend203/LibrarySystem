namespace LibrarySystem.Entities;

public class Author : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public DateTime BirthDate { get; set; }

    // One-to-Many: Author -> Books
    public virtual ICollection<Book> Books { get; set; } = new List<Book>();
}
