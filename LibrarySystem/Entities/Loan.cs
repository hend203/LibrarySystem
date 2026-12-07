namespace LibrarySystem.Entities;

// Join entity with payload (LoanDate, ReturnDate)
// بقى ليه Id خاص بيه (زي BaseEntity في مشروع DEPI) + Unique index على (BookId, BorrowerId, LoanDate)
// عشان نفس المستعير يقدر يستعير نفس الكتاب أكتر من مرة في تواريخ مختلفة
public class Loan : BaseEntity
{
    public int BookId { get; set; }
    public virtual Book Book { get; set; } = null!;

    public int BorrowerId { get; set; }
    public virtual Borrower Borrower { get; set; } = null!;

    public DateTime LoanDate { get; set; }
    public DateTime? ReturnDate { get; set; } // null = لسه مااترجّعش
}
