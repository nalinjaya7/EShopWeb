using EShopModels.Common;

namespace EShopModels.Repository
{
    public interface IProductCategoryRepository 
    { 
        Task<object> GetSingleAsync(int id);
        Task<object> GetAllSearchBoxItemsAsync();
        Task<object> DeleteProductCategoryAsync(int id);
        Task<object> AddAsync(ProductCategory productCategory);
        Task<object> UpdateAsync(ProductCategory productCategory);
        Task<object> GetCategoryAsync(int id);
        Task<object> SelectAllCategoryWithSubCategoryAsync();
        Task<object> ProductCategoryListAsync();
        Task<object> GetAllSearchBoxItemsAsync(string searchProduct);
    }
}
