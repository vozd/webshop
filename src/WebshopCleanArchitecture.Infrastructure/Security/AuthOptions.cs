namespace WebshopCleanArchitecture.Infrastructure.Security;

public sealed class AuthOptions
{
    public List<AuthSeedUser> SeedUsers { get; set; } = [];
}

public sealed class AuthSeedUser
{
    public string Username { get; set; } = string.Empty;
    public string? PasswordSecretKey { get; set; }
    public string DisplayName { get; set; } = string.Empty;
    public List<string> Roles { get; set; } = [];
}
