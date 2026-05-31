namespace EShopModels.Repository
{
    public interface IProductSubCategoryRepository 
    { 
        Task<object> SearchAsync(); 
        Task<object> GetSubCategoriesByCategoryAsync(int categoryID); 
        Task<object> GetSingleAsync(int id);
        Task<object> AddAsync(ProductSubCategory productSubCategory);
        Task<object> DeleteAsync(int id);
        Task<object> UpdateSubCategoryAsync(ProductSubCategory productSubCategory);
        Task<object> GetSubCategoryWithProductsAsync(int id, int pageSize, int PageIndex);
        Task<object> GetSubCategoryAndProductAsync(int productSubCategoryID);
    }
}
