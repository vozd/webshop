namespace WebshopCleanArchitecture.CMS.Web.Security;

public interface ICmsUserStore
{
    Task<CmsUser?> ValidateCredentialsAsync(string username, string password, CancellationToken cancellationToken = default);
}
