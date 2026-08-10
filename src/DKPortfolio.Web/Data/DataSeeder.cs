using DKPortfolio.Web.Data.Models;

namespace DKPortfolio.Web.Data;

public static class DataSeeder
{
    public static async Task SeedAsync(ApplicationDbContext db)
    {
        if (!db.AboutContents.Any())
        {
            db.AboutContents.Add(new AboutContent
            {
                Bio = "Welcome to my portfolio. Edit this bio from the admin panel.",
                DesignerStatement = "Fashion is not just clothing — it is identity, culture, and art."
            });
        }

        if (!db.ContactInfos.Any())
        {
            db.ContactInfos.Add(new ContactInfo
            {
                Email = "designer@example.com",
                ContactNote = "For press inquiries and collaborations, get in touch."
            });
        }

        await db.SaveChangesAsync();
    }
}
