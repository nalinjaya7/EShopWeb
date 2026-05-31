using EShopModels;
using EShopModels.Services;
using EShopWeb.Common;
using EShopWeb.Models;
using Microsoft.AspNetCore.Mvc;

namespace EShopWeb.Components
{
    public class DynamicMenuViewComponent : ViewComponent
    {
        private readonly IProductCategoryService _productCategoryService;
         private readonly ILogger<DynamicMenuViewComponent> _logger;
        private readonly CryptoParamsProtector _cryptoParams;

        public DynamicMenuViewComponent(CryptoParamsProtector paramsProtector, ILogger<DynamicMenuViewComponent> logger, IProductCategoryService productCategoryService)
        { 
            _logger = logger;
            _productCategoryService = productCategoryService;
            _cryptoParams = paramsProtector;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            List<ProductCategory> models = (List<ProductCategory>) await _productCategoryService.SelectAllCategoryWithSubCategoryAsync();
            List<ProductCategoryViewModel> viewmodels = new List<ProductCategoryViewModel>();
            foreach (ProductCategory item in models)
            {
                viewmodels.Add(new ProductCategoryViewModel(item.ID, item.Name, item.RowVersion, _cryptoParams)
                {
                    ProductSubCategories = item.ProductSubCategories.Select(v => new ProductSubCategoryViewModel(v.ID, v.ProductCategoryID, v.Name, v.RowVersion, _cryptoParams)).ToList()
                });
            }
            return View(viewmodels);
        }
 
    }
}
