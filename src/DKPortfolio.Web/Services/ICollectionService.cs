using DKPortfolio.Web.Data.Models;

namespace DKPortfolio.Web.Services;

public interface ICollectionService
{
    Task<List<Collection>> GetPublishedAsync();
    Task<List<Collection>> GetAllAsync();
    Task<Collection?> GetByIdAsync(int id);
    Task<Collection> CreateAsync(Collection collection);
    Task UpdateAsync(Collection collection);
    Task DeleteAsync(int id);
    Task AddItemAsync(CollectionItem item);
    Task UpdateItemAsync(CollectionItem item);
    Task DeleteItemAsync(int itemId);
    Task ReorderItemsAsync(int collectionId, List<int> orderedItemIds);
}
