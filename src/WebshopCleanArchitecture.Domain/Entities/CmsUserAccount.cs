namespace WebshopCleanArchitecture.Domain.Entities;

public sealed class CmsUserAccount
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string RolesCsv { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;

    public IEnumerable<string> GetRoles()
    {
        return RolesCsv
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Distinct(StringComparer.OrdinalIgnoreCase);
    }
}
