namespace WebshopCleanArchitecture.CMS.Web.Security;

public sealed class CmsUser
{
    public string Username { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public List<string> Roles { get; set; } = [];
}
