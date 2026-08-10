using DKPortfolio.Web.Data.Models;

namespace DKPortfolio.Web.Services;

public interface IContentService
{
    Task<AboutContent?> GetAboutAsync();
    Task SaveAboutAsync(AboutContent about);
    Task<ContactInfo?> GetContactAsync();
    Task SaveContactAsync(ContactInfo contact);
}
