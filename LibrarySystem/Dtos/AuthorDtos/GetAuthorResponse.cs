namespace LibrarySystem.Dtos.AuthorDtos
{
    public class GetAuthorResponse
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public DateTime BirthDate { get; set; }
        public DateTime? CreatedAt { get; set; }
    }
}
