using EShopModels;
using EShopModels.Services;
using EShopServices.Services;
using EShopWeb.Common;
using EShopWeb.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System.Data;

namespace EShopWeb.Controllers
{ 
    public class HomeController : Controller
    {
        private readonly CryptoParamsProtector cryptoParams;
        private readonly IDefaultUsers _defaultUsers;
        private readonly IEShopUserService _EShopUserService;
        private readonly IProductCategoryService _ProductCategoryService;
        private readonly IProductService _productService;
        private readonly EShopSystemConfig _options;

        public HomeController(IOptions<EShopSystemConfig> systemConfig,CryptoParamsProtector paramsProtector,IDefaultUsers defaultUsers, IEShopUserService eShopUserService, IProductCategoryService productCategoryService, IProductService productService)
        {
            cryptoParams = paramsProtector;
            _defaultUsers = defaultUsers;
            _EShopUserService = eShopUserService;
            _ProductCategoryService = productCategoryService;
            _productService = productService;
            _options = systemConfig.Value;
        }

        public async Task<ActionResult> Index()
        {
            ViewData["Title"] = "Home";
            await _defaultUsers.InvokeAsync();            
            return View();
        }

        public IActionResult AccessDenied()
        {
            ViewData["Title"] = "Privacy Policy";
            return View();
        }

        [HttpGet]
        public ActionResult Search(string autocompleteField)
        {
            ViewData["Title"] = autocompleteField;
            ViewData["SearchWord"] = autocompleteField;
            ViewData["pageIndex"] = 0;
            ViewData["pageSize"] = _options.PageSize;
            return View();
        }

        [HttpPost]
        public async Task<ActionResult> Search(string autocompleteField,int pageIndex)
        {
            ViewData["Title"] = autocompleteField;
            ViewData["SearchWord"] = autocompleteField; 
            ViewData["pageIndex"] = pageIndex;
            ViewData["pageSize"] = _options.PageSize;           
            return View(); 
        }
 
        public async Task<JsonResult> SearchProduct(string id)
        {
            List<Product> arr = (List<Product>)await _productService.SearchProductsAsync(id);
            List<ProductViewModel> products = new List<ProductViewModel>();
            foreach (var item in arr)
            {
                var prd = new ProductViewModel(item.ID, 0, 0, item.Name, 0, false, 0.00m, new byte[0], cryptoParams);
                prd.ProductUrl = Url.ActionLink("Details", "Products", new { id = prd.EnID });                
                products.Add(prd);
            }
            return Json(products);
        }
    }     
}