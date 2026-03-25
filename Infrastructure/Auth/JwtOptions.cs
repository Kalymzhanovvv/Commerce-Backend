namespace CommerceBackend.Infrastructure.Auth
{
    public sealed class JwtOptions
    {
        public string Secret { get; init; } = null!;
        public string ValidIssuer { get; init; } = null!;
        public string ValidAudience { get; init; } = null!;
        public int ExpireMinutes { get; init; }
    }
}
