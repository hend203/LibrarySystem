namespace LibrarySystem.Entities;

public class Book : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string ISBN { get; set; } = string.Empty;

    // Many-to-One: Book -> Author
    public int AuthorId { get; set; }
    public virtual Author Author { get; set; } = null!;

    // Many-to-Many: Book <-> Borrower (من خلال Loan)
    public virtual ICollection<Loan> Loans { get; set; } = new List<Loan>();
    public virtual ICollection<Borrower> Borrowers { get; set; } = new List<Borrower>(); // skip navigation
}
