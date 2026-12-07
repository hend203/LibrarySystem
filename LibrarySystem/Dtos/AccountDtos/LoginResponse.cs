namespace LibrarySystem.Dtos.AccountDtos
{
    public sealed class LoginResponse
    {
        public string Token { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public DateTime ExpiresAtUtc { get; set; }
    }
}
