namespace LibrarySystem.Entities;

public class Borrower : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public DateTime MembershipDate { get; set; }

    // Many-to-Many: Borrower <-> Book (من خلال Loan)
    public virtual ICollection<Loan> Loans { get; set; } = new List<Loan>();
    public virtual ICollection<Book> Books { get; set; } = new List<Book>(); // skip navigation
}
