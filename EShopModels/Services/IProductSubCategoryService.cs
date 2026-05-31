namespace EShopModels.Services
{
    public interface IProductSubCategoryService  
    { 
        Task<object> SearchAsync(); 
        Task<object> GetSubCategoriesByCategoryAsync(int categoryID);
        Task<object> GetSubCategoryAndProductAsync(int productSubCategoryID);
        Task<object> GetSubCategoryByIDAsync(int id,int pageSize,int PageIndex);
        Task<object> AddAsync(ProductSubCategory productSubCategory); 
        Task<object> GetSingleAsync(int id); 
        Task<object> DeleteAsync(int id);
        Task<object> UpdateSubCategoryAsync(ProductSubCategory productSubCategory);
    }
}
