using Microsoft.EntityFrameworkCore;
using DKPortfolio.Web.Data;
using DKPortfolio.Web.Data.Models;

namespace DKPortfolio.Web.Services;

/// <summary>
/// Uses a short-lived DbContext per operation. Admin pages live in one long-running
/// Blazor circuit, and a shared tracked context would serve stale or half-edited entities.
/// </summary>
public class CollectionService(IDbContextFactory<ApplicationDbContext> factory) : ICollectionService
{
    public async Task<List<Collection>> GetPublishedAsync()
    {
        await using var db = await factory.CreateDbContextAsync();
        return await db.Collections.AsNoTracking()
            .Where(c => c.IsPublished)
            .OrderByDescending(c => c.Year)
            .ThenBy(c => c.Season)
            .ToListAsync();
    }

    public async Task<List<Collection>> GetAllAsync()
    {
        await using var db = await factory.CreateDbContextAsync();
        return await db.Collections.AsNoTracking()
            .Include(c => c.Items)
            .OrderByDescending(c => c.Year)
            .ThenBy(c => c.Season)
            .ToListAsync();
    }

    public async Task<Collection?> GetByIdAsync(int id)
    {
        await using var db = await factory.CreateDbContextAsync();
        return await db.Collections.AsNoTracking()
            .Include(c => c.Items.OrderBy(i => i.Order))
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<Collection> CreateAsync(Collection collection)
    {
        await using var db = await factory.CreateDbContextAsync();
        collection.Id = 0;
        collection.CreatedAt = DateTime.UtcNow;
        db.Collections.Add(collection);
        await db.SaveChangesAsync();
        return collection;
    }

    public async Task UpdateAsync(Collection collection)
    {
        await using var db = await factory.CreateDbContextAsync();
        var existing = await db.Collections.FindAsync(collection.Id);
        if (existing is null) return;

        existing.Name = collection.Name;
        existing.Year = collection.Year;
        existing.Season = collection.Season;
        existing.Description = collection.Description;
        existing.CoverImageUrl = collection.CoverImageUrl;
        existing.IsPublished = collection.IsPublished;
        await db.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        await using var db = await factory.CreateDbContextAsync();
        await db.CollectionItems.Where(i => i.CollectionId == id).ExecuteDeleteAsync();
        await db.Collections.Where(c => c.Id == id).ExecuteDeleteAsync();
    }

    public async Task AddItemAsync(CollectionItem item)
    {
        await using var db = await factory.CreateDbContextAsync();
        var maxOrder = await db.CollectionItems
            .Where(i => i.CollectionId == item.CollectionId)
            .MaxAsync(i => (int?)i.Order) ?? -1;
        item.Id = 0;
        item.Order = maxOrder + 1;
        db.CollectionItems.Add(item);
        await db.SaveChangesAsync();
    }

    public async Task UpdateItemAsync(CollectionItem item)
    {
        await using var db = await factory.CreateDbContextAsync();
        await db.CollectionItems.Where(i => i.Id == item.Id)
            .ExecuteUpdateAsync(s => s
                .SetProperty(i => i.Title, item.Title)
                .SetProperty(i => i.Description, item.Description));
    }

    public async Task DeleteItemAsync(int itemId)
    {
        await using var db = await factory.CreateDbContextAsync();
        await db.CollectionItems.Where(i => i.Id == itemId).ExecuteDeleteAsync();
    }

    public async Task ReorderItemsAsync(int collectionId, List<int> orderedItemIds)
    {
        await using var db = await factory.CreateDbContextAsync();
        var items = await db.CollectionItems
            .Where(i => i.CollectionId == collectionId)
            .ToListAsync();

        for (int i = 0; i < orderedItemIds.Count; i++)
        {
            var item = items.FirstOrDefault(x => x.Id == orderedItemIds[i]);
            if (item is not null)
                item.Order = i;
        }

        await db.SaveChangesAsync();
    }
}
