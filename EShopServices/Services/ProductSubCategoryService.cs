using EShopModels;
using EShopModels.Repository;
using EShopModels.Services;

namespace EShopServices.Services
{
    public class ProductSubCategoryService : IProductSubCategoryService
    {
        private readonly IProductSubCategoryRepository _productSubCategoryRepository;
        public ProductSubCategoryService(IProductSubCategoryRepository productSubCategoryRepository)
        {
            _productSubCategoryRepository = productSubCategoryRepository;
        }

        public async Task<object> AddAsync(ProductSubCategory productSubCategory)
        {
             return await _productSubCategoryRepository.AddAsync(productSubCategory);
        }

        public async Task<object> DeleteAsync(int id)
        {
            return await _productSubCategoryRepository.DeleteAsync(id);
        }
         
        public async Task<object> GetSingleAsync(int id)
        {
            return await _productSubCategoryRepository.GetSingleAsync(id);
        }
         
        public async Task<object> GetSubCategoriesByCategoryAsync(int categoryID)
        {
            return await _productSubCategoryRepository.GetSubCategoriesByCategoryAsync(categoryID);
        }

        public async Task<object> GetSubCategoryAndProductAsync(int productSubCategoryID)
        {
            return await _productSubCategoryRepository.GetSubCategoryAndProductAsync(productSubCategoryID);
        }

        public async Task<object> GetSubCategoryByIDAsync(int id,int pageSize,int PageIndex)
        {
            return await _productSubCategoryRepository.GetSubCategoryWithProductsAsync(id, pageSize, PageIndex);
        }

        public async Task<object> SearchAsync()
        {
            return await _productSubCategoryRepository.SearchAsync();
        }

        public async Task<object> UpdateSubCategoryAsync(ProductSubCategory productSubCategory)
        {
             return await _productSubCategoryRepository.UpdateSubCategoryAsync(productSubCategory);
        }
    } 
}
