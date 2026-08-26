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
                Bio = "Born in the interstitial space between architecture and the body, DK's work is a sustained meditation on absence.\n\nTrained in structural engineering before turning to fashion, the designer approaches fabric the way a sculptor approaches void — as something to be carved away rather than added. Each collection begins with a single material constraint: one fabric, one colour, one silhouette. What remains after reduction is the collection.\n\nBased between Berlin and Antwerp, DK has shown at Paris Fashion Week since 2019. The atelier accepts no commissions. Each piece is made once.",
                DesignerStatement = "The garment is not clothing. It is the space between the body and the world — and that space should be as precise as a surgical cut."
            });
        }

        if (!db.ContactInfos.Any())
        {
            db.ContactInfos.Add(new ContactInfo
            {
                Email = "studio@dk-atelier.com",
                Instagram = "dk.atelier",
                AgencyName = "ARCHIVE Representation",
                AgencyEmail = "press@archiverepresentation.com",
                ContactNote = "For press, editorial and institutional inquiries only. The atelier does not respond to styling or personal shopping requests."
            });
        }

        if (!db.Collections.Any())
        {
            var collections = new List<Collection>
            {
                new()
                {
                    Name = "Memento Mori",
                    Year = 2025,
                    Season = "AW",
                    Description = "A study in compression. Eight looks constructed entirely from a single bolt of heavyweight Japanese wool crepe. The silhouettes reference medieval mourning dress — swollen shoulders, collapsed torsos, hems that drag — reinterpreted through the lens of Brutalist architecture. Black is not a colour here. It is an absence of choice.",
                    CoverImageUrl = "https://images.unsplash.com/photo-1509631179647-0177331693ae?w=900&q=80",
                    IsPublished = true,
                    Items =
                    [
                        new CollectionItem { ImageUrl = "https://images.unsplash.com/photo-1509631179647-0177331693ae?w=900&q=80", Title = "Look 01", Order = 0 },
                        new CollectionItem { ImageUrl = "https://images.unsplash.com/photo-1558618666-fcd25c85cd64?w=900&q=80", Title = "Look 02", Order = 1 },
                        new CollectionItem { ImageUrl = "https://images.unsplash.com/photo-1515886657613-9f3515b0c78f?w=900&q=80", Title = "Look 03", Order = 2 },
                        new CollectionItem { ImageUrl = "https://images.unsplash.com/photo-1469334031218-e382a71b716b?w=900&q=80", Title = "Look 04", Order = 3 },
                    ]
                },
                new()
                {
                    Name = "White Noise",
                    Year = 2025,
                    Season = "SS",
                    Description = "The inverse of the previous collection. Twelve looks in raw unbleached cotton and washed silk — all white, or what passes for white when fabric has been allowed to exist in time. Seams are exposed, hems are raw, lining is exterior. The collection asks what a garment looks like when there is nothing left to hide.",
                    CoverImageUrl = "https://images.unsplash.com/photo-1751973016433-377b96694b0a?w=900&q=80",
                    IsPublished = true,
                    Items =
                    [
                        new CollectionItem { ImageUrl = "https://images.unsplash.com/photo-1751973016433-377b96694b0a?w=900&q=80", Title = "Look 01", Order = 0 },
                        new CollectionItem { ImageUrl = "https://images.unsplash.com/photo-1485968579580-b6d095142e6e?w=900&q=80", Title = "Look 02", Order = 1 },
                        new CollectionItem { ImageUrl = "https://images.unsplash.com/photo-1496747611176-843222e1e57c?w=900&q=80", Title = "Look 03", Order = 2 },
                    ]
                },
                new()
                {
                    Name = "Concrete Garden",
                    Year = 2024,
                    Season = "AW",
                    Description = "Shot in an abandoned water treatment plant outside Plovdiv. The collection explores the tension between organic form and industrial material — leather as bark, PVC as petals, galvanized steel boning in place of crinoline. Nature reclaiming architecture, or architecture reclaiming nature. It was unclear during production which was winning.",
                    CoverImageUrl = "https://images.unsplash.com/photo-1627546838454-c0deca0d41cd?w=900&q=80",
                    IsPublished = true,
                    Items =
                    [
                        new CollectionItem { ImageUrl = "https://images.unsplash.com/photo-1627546838454-c0deca0d41cd?w=900&q=80", Title = "Look 01", Order = 0 },
                        new CollectionItem { ImageUrl = "https://images.unsplash.com/photo-1554412933-514a83d2f3c8?w=900&q=80", Title = "Look 02", Order = 1 },
                    ]
                },
                new()
                {
                    Name = "Threshold",
                    Year = 2024,
                    Season = "SS",
                    Description = "Work in progress.",
                    CoverImageUrl = null,
                    IsPublished = false
                }
            };

            db.Collections.AddRange(collections);
        }

        await db.SaveChangesAsync();
    }
}
