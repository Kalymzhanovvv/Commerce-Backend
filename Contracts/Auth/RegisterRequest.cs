namespace CommerceBackend.Contracts.Auth
{
    public class RegisterRequest
    {
        public string? Email { get; set; }
        public string? Name { get; set; }
        public string? Login { get; set; }
        public string? Password { get; set; }
        public string? ConfirmPassword { get; set; }
        public string? PhoneNumber { get; set; }
    }                                    
}
