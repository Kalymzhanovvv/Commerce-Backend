namespace CommerceBackend.Contracts.Auth
{
    public sealed class LoginResponse
    {
        public string AccessToken { get; init; } = null!;
    }
}
