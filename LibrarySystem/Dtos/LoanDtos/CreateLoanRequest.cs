using System.ComponentModel.DataAnnotations;

namespace LibrarySystem.Dtos.LoanDtos
{
    public class CreateLoanRequest
    {
        [Range(1, int.MaxValue, ErrorMessage = "BookId must be greater than 0.")]
        public int BookId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "BorrowerId must be greater than 0.")]
        public int BorrowerId { get; set; }

        [Required(ErrorMessage = "Loan date is required.")]
        public DateTime LoanDate { get; set; }

        public DateTime? ReturnDate { get; set; }
    }
}
