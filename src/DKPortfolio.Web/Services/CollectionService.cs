using Microsoft.EntityFrameworkCore;
using DKPortfolio.Web.Data;
using DKPortfolio.Web.Data.Models;

namespace DKPortfolio.Web.Services;

public class CollectionService(ApplicationDbContext db) : ICollectionService
{
    public Task<List<Collection>> GetPublishedAsync() =>
        db.Collections
            .Where(c => c.IsPublished)
            .OrderByDescending(c => c.Year)
            .ThenBy(c => c.Season)
            .Include(c => c.Items.OrderBy(i => i.Order))
            .ToListAsync();

    public Task<List<Collection>> GetAllAsync() =>
        db.Collections
            .OrderByDescending(c => c.Year)
            .ThenBy(c => c.Season)
            .ToListAsync();

    public Task<Collection?> GetByIdAsync(int id) =>
        db.Collections
            .Include(c => c.Items.OrderBy(i => i.Order))
            .FirstOrDefaultAsync(c => c.Id == id);

    public async Task<Collection> CreateAsync(Collection collection)
    {
        db.Collections.Add(collection);
        await db.SaveChangesAsync();
        return collection;
    }

    public async Task UpdateAsync(Collection collection)
    {
        collection.CreatedAt = db.Entry(collection).OriginalValues.GetValue<DateTime>(nameof(Collection.CreatedAt));
        db.Collections.Update(collection);
        await db.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var collection = await db.Collections.FindAsync(id);
        if (collection is not null)
        {
            db.Collections.Remove(collection);
            await db.SaveChangesAsync();
        }
    }

    public async Task AddItemAsync(CollectionItem item)
    {
        var maxOrder = await db.CollectionItems
            .Where(i => i.CollectionId == item.CollectionId)
            .MaxAsync(i => (int?)i.Order) ?? -1;
        item.Order = maxOrder + 1;
        db.CollectionItems.Add(item);
        await db.SaveChangesAsync();
    }

    public async Task UpdateItemAsync(CollectionItem item)
    {
        db.CollectionItems.Update(item);
        await db.SaveChangesAsync();
    }

    public async Task DeleteItemAsync(int itemId)
    {
        var item = await db.CollectionItems.FindAsync(itemId);
        if (item is not null)
        {
            db.CollectionItems.Remove(item);
            await db.SaveChangesAsync();
        }
    }

    public async Task ReorderItemsAsync(int collectionId, List<int> orderedItemIds)
    {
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
