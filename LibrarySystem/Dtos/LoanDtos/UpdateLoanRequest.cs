namespace LibrarySystem.Dtos.LoanDtos
{
    public class UpdateLoanRequest
    {
        // null معناها الكتاب لسه مع المستعير
        public DateTime? ReturnDate { get; set; }
    }
}
