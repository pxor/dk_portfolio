using Microsoft.EntityFrameworkCore;
using DKPortfolio.Web.Data;
using DKPortfolio.Web.Data.Models;

namespace DKPortfolio.Web.Services;

public class ContentService(IDbContextFactory<ApplicationDbContext> factory) : IContentService
{
    public async Task<AboutContent?> GetAboutAsync()
    {
        await using var db = await factory.CreateDbContextAsync();
        return await db.AboutContents.AsNoTracking().FirstOrDefaultAsync();
    }

    public async Task SaveAboutAsync(AboutContent about)
    {
        await using var db = await factory.CreateDbContextAsync();
        about.UpdatedAt = DateTime.UtcNow;
        if (about.Id == 0)
            db.AboutContents.Add(about);
        else
            db.AboutContents.Update(about);
        await db.SaveChangesAsync();
    }

    public async Task<ContactInfo?> GetContactAsync()
    {
        await using var db = await factory.CreateDbContextAsync();
        return await db.ContactInfos.AsNoTracking().FirstOrDefaultAsync();
    }

    public async Task SaveContactAsync(ContactInfo contact)
    {
        await using var db = await factory.CreateDbContextAsync();
        contact.UpdatedAt = DateTime.UtcNow;
        if (contact.Id == 0)
            db.ContactInfos.Add(contact);
        else
            db.ContactInfos.Update(contact);
        await db.SaveChangesAsync();
    }
}
