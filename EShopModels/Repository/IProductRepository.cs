
namespace EShopModels.Repository
{
    public interface IProductRepository  
    {  
        Task<object> UpdateAsync(int ProductID,object obj); 
        Task<object> InsertProductAsync(object product);
        Task<Tuple<List<Product>,int>> SearchAllAsync(int pageNo, int pageSize, int subcategoryId, string productName, string itemCode);
        Task<object> GetSingleAsync(int id);
        Task<object> DeleteAsync(int id);
        Task<object> GetByIDAsync(int id);
        Task<object> ProductInventoryAsync(object id);
        Task<object?> GetProductDetailsAsync(int id);
        Task<object> SearchProductsAsync(string querytext);
        Task<object> GetAllSearchBoxItemsAsync(string querytext); 
        Task<object> GetProductsBySearchTextAsync(string searchText, int pageSize, int pageIndex);
    }
}
