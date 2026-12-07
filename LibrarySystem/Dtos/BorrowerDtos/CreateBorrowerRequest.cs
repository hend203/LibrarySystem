using System.ComponentModel.DataAnnotations;

namespace LibrarySystem.Dtos.BorrowerDtos
{
    public class CreateBorrowerRequest
    {
        [Required(ErrorMessage = "Name is required.")]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Membership date is required.")]
        public DateTime MembershipDate { get; set; }
    }
}
