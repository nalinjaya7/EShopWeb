using EShopModels;
using EShopModels.Services;
using EShopWeb.Common;
using EShopWeb.Models;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using System.Security.Claims;

namespace EShopWeb.Components
{
    public class SearchBoxViewComponent : ViewComponent
    {
        private readonly CryptoParamsProtector cryptoParams;
        private readonly IProductCategoryService _productCategoryService; 
        private readonly ILogger<SearchBoxViewComponent> _logger; 
        public SearchBoxViewComponent(CryptoParamsProtector paramsProtector,IProductCategoryService productCategoryService, ILogger<SearchBoxViewComponent> logger)
        {  
            _logger = logger;
            cryptoParams = paramsProtector;
            _productCategoryService = productCategoryService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            List<SearchBoxModel> models = new();
            DataTable dt = (DataTable)await _productCategoryService.GetAllSearchBoxItemsAsync();
            foreach (DataRow rowitem in dt.Rows)
            {
                models.Add(new SearchBoxModel((int)rowitem["ProductID"],(string)rowitem["ProductName"],EShopModels.Common.SearchBoxType.Product, cryptoParams) { Price = new Price() { AvailableQty = (decimal)rowitem["Quantity"], UnitName = (string)rowitem["UnitTypeName"], UnitPrice = (decimal)rowitem["SellingPrice"] } });
            }
            return View(models);
        }         
    }
}
