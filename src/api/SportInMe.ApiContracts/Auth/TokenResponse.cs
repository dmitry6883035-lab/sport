namespace SportInMe.ApiContracts.Auth;

public sealed class TokenResponse
{
    public string AccessToken { get; set; } = string.Empty;
    public int ExpiresIn { get; set; }
    public UserProfileDto User { get; set; } = null!;
}
