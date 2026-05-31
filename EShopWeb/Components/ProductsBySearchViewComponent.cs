using EShopModels;
using EShopModels.Services;
using EShopWeb.Common;
using EShopWeb.Models;
using Microsoft.AspNetCore.Mvc;

namespace EShopWeb.Components
{
    public class ProductsBySearchViewComponent : ViewComponent
    {
        private readonly ILogger<ProductsBySearchViewComponent> _logger;
        private readonly CryptoParamsProtector _cryptoParams;
        private readonly IProductService _productService;
      
        public ProductsBySearchViewComponent(CryptoParamsProtector cryptoParams, IProductService productService, ILogger<ProductsBySearchViewComponent> logger) 
        {
            _logger = logger; 
            _cryptoParams = cryptoParams;
            _productService = productService;
        }

        public async Task<IViewComponentResult> InvokeAsync(string SearchText, int pageSize, int PageIndex)
        {
            List<ProductViewModel> model = new List<ProductViewModel>();
            Tuple<object,int> modelObjs = (Tuple<object, int>)await _productService.GetProductsBySearchTextAsync(SearchText, pageSize, PageIndex);

            foreach (Product item in (List<Product>)modelObjs.Item1)
            {
                model.Add(new ProductViewModel(item.ID, item.ProductSubCategoryID, item.ProductCategoryID, item.Name, 0, false, 0, item.RowVersion, _cryptoParams)
                {
                    ProductImage = item.ProductImage,
                    IsDeleted = item.IsDeleted,
                    BarCode = item.BarCode,
                    ItemCode = item.ItemCode,
                    Inventories = item.Inventories.Select(i => new InventoryViewModel(i.ID, i.Code, i.ProductID, i.UnitTypeID, i.Quantity, i.BatchID, i.SellingPrice, i.PurchasePrice, i.ReservedQuantity, i.RowVersion, _cryptoParams)
                    {
                        UnitType = new UnitTypeViewModel(0, i.UnitType.Code, i.UnitType.Name, false, new byte[0], _cryptoParams)
                    }).ToList()
                });
            }
            return View(new SearchProductsView() { Products = model,SearchText= SearchText, PageIndex = PageIndex, PageSize = pageSize, TotalRows = ((int)modelObjs.Item2) });
        }
    }
}
