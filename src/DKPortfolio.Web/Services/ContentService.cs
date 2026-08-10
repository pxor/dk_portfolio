using Microsoft.EntityFrameworkCore;
using DKPortfolio.Web.Data;
using DKPortfolio.Web.Data.Models;

namespace DKPortfolio.Web.Services;

public class ContentService(ApplicationDbContext db) : IContentService
{
    public Task<AboutContent?> GetAboutAsync() =>
        db.AboutContents.FirstOrDefaultAsync();

    public async Task SaveAboutAsync(AboutContent about)
    {
        about.UpdatedAt = DateTime.UtcNow;
        if (about.Id == 0)
            db.AboutContents.Add(about);
        else
            db.AboutContents.Update(about);
        await db.SaveChangesAsync();
    }

    public Task<ContactInfo?> GetContactAsync() =>
        db.ContactInfos.FirstOrDefaultAsync();

    public async Task SaveContactAsync(ContactInfo contact)
    {
        contact.UpdatedAt = DateTime.UtcNow;
        if (contact.Id == 0)
            db.ContactInfos.Add(contact);
        else
            db.ContactInfos.Update(contact);
        await db.SaveChangesAsync();
    }
}
