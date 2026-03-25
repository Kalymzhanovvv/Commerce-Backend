using Microsoft.AspNetCore.Identity;

namespace CommerceBackend.Domain
{
    public class User: IdentityUser
    {
        public string? FirstName {  get; set; }
        public long? TelegramId { get; set; }
    }
}
