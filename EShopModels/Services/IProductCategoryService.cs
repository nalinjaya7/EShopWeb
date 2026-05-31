using EShopModels.Common;
using System.Data;

namespace EShopModels.Services
{
    public interface IProductCategoryService 
    { 
        Task<object> AddAsync(ProductCategory productCategory);
        Task<object> GetAllSearchBoxItemsAsync();
        Task<object> GetSingleAsync(int id);
        Task<object> UpdateAsync(ProductCategory productCategory);
        Task<object> DeleteProductCategoryAsync(int id); 
        Task<object> GetCategoryAsync(int id);
        Task<object> SelectAllCategoryWithSubCategoryAsync();
        Task<object> ProductCategoryListAsync();
        Task<object> GetAllSearchBoxItemsAsync(string searchProduct);
    }
}
