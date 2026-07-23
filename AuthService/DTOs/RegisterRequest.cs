namespace AuthService.DTOs
{
    public class RegisterRequest
    {
        public string userName { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
    }
}
