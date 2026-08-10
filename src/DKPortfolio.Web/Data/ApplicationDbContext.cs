using Microsoft.EntityFrameworkCore;
using DKPortfolio.Web.Data.Models;

namespace DKPortfolio.Web.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<Collection> Collections => Set<Collection>();
    public DbSet<CollectionItem> CollectionItems => Set<CollectionItem>();
    public DbSet<AboutContent> AboutContents => Set<AboutContent>();
    public DbSet<ContactInfo> ContactInfos => Set<ContactInfo>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CollectionItem>()
            .HasOne(i => i.Collection)
            .WithMany(c => c.Items)
            .HasForeignKey(i => i.CollectionId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<CollectionItem>()
            .HasIndex(i => new { i.CollectionId, i.Order });

        modelBuilder.Entity<Collection>()
            .HasIndex(c => c.IsPublished);
    }
}
