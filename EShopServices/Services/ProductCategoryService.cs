using EShopModels;
using EShopModels.Repository;
using EShopModels.Services;

namespace EShopServices.Services
{
    public class ProductCategoryService : IProductCategoryService
    {
        private readonly IProductCategoryRepository _productCategoryRepository;
        public ProductCategoryService(IProductCategoryRepository productCategoryRepository)
        {
            _productCategoryRepository = productCategoryRepository;
        }

        public async Task<object> AddAsync(ProductCategory productCategory)
        {
            return await _productCategoryRepository.AddAsync(productCategory);
        }

        public async Task<object> GetAllSearchBoxItemsAsync()
        {
            return await _productCategoryRepository.GetAllSearchBoxItemsAsync();
        }

        public async Task<object> DeleteProductCategoryAsync(int id)
        {
             return await _productCategoryRepository.DeleteProductCategoryAsync(id);
        }  

        public async Task<object> GetSingleAsync(int id)
        {
            return await _productCategoryRepository.GetSingleAsync(id);
        }    

        public async Task<object> UpdateAsync(ProductCategory productCategory)
        {
            return await _productCategoryRepository.UpdateAsync(productCategory);
        }

        public async Task<object> GetCategoryAsync(int id)
        {
            return await _productCategoryRepository.GetCategoryAsync(id);
        }

        public async Task<object> SelectAllCategoryWithSubCategoryAsync()
        {
            return await _productCategoryRepository.SelectAllCategoryWithSubCategoryAsync();
        }

        public async Task<object> ProductCategoryListAsync()
        {
            return await _productCategoryRepository.ProductCategoryListAsync();
        }

        public async Task<object> GetAllSearchBoxItemsAsync(string searchProduct)
        {
            return await _productCategoryRepository.GetAllSearchBoxItemsAsync(searchProduct);
        }
    } 
}
