namespace CommerceBackend.Contracts.Auth
{
    public class TelegramAuthRequest
    {
        public long? TelegramId { get; set; }
        public string? UserName { get; set; }
    }
}
