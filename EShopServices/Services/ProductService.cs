using EShopModels;
using EShopModels.Repository;
using EShopModels.Services;

namespace EShopServices.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;
        public ProductService(IProductRepository productRepository) : base()
        {
            _productRepository = productRepository;
        }

        public async Task<object> GetByIDAsync(int id)
        {
            return await _productRepository.GetByIDAsync(id);
        }
 
        public async Task<object> UpdateAsync(int ProductID, object obj)
        {
            return await _productRepository.UpdateAsync(ProductID, obj);
        }
  
        public async Task<object> AddAsync(Product product)
        {
            return await _productRepository.InsertProductAsync(product);
        }

        public async Task<object> GetSingleAsync(int id)
        {
            return await _productRepository.GetSingleAsync(id);
        }
 
        public async Task<Tuple<List<Product>, int>> SearchAllAsync(int pageNo, int pageSize, int subcategoryId, string productName, string itemCode)
        {
            return await _productRepository.SearchAllAsync(pageNo, pageSize, subcategoryId, productName, itemCode);
        }

        public async Task<object> DeleteAsync(int id)
        {
            return await _productRepository.DeleteAsync(id);
        }

        public async Task<object> ProductInventoryAsync(int value)
        {
            return await _productRepository.ProductInventoryAsync(value);
        }

        public async Task<object?> GetProductDetailsAsync(int id)
        {
            return await _productRepository.GetProductDetailsAsync(id);
        }

        public async Task<object> SearchProductsAsync(string querytext)
        { 
            return await _productRepository.SearchProductsAsync(querytext);
        }

        public async Task<object> GetAllSearchBoxItemsAsync(string querytext)
        {
            return await _productRepository.GetAllSearchBoxItemsAsync(querytext);
        }
 
        public async Task<object> GetProductsBySearchTextAsync(string searchText, int pageSize, int pageIndex)
        {
            return await _productRepository.GetProductsBySearchTextAsync(searchText, pageSize, pageIndex);
        }
    } 
}
