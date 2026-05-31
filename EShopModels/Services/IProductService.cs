
using System.Data;

namespace EShopModels.Services
{
    public interface IProductService 
    {    
        Task<object> UpdateAsync(int ProductID, object obj); 
        Task<object> AddAsync(Product product);
        Task<object> GetSingleAsync(int id); 
        Task<Tuple<List<Product>,int>> SearchAllAsync(int pageNo, int pageSize, int subcategoryId, string productName, string itemCode);
        Task<object> DeleteAsync(int id);
        Task<object> GetByIDAsync(int id);
        Task<object> ProductInventoryAsync(int value);
        Task<object?> GetProductDetailsAsync(int id);
        Task<object> SearchProductsAsync(string querytext);
        Task<object> GetAllSearchBoxItemsAsync(string autocompleteField); 
        Task<object> GetProductsBySearchTextAsync(string searchText, int pageSize, int pageIndex);
    }
}
