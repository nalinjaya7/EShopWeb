using EShopModels.Common;
using EShopModels.Services;
using EShopWeb.Common;
using EShopWeb.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace EShopWeb.Controllers
{
    [EShopAuthorize(nameof(Roles.User))]
    public class ProductSubCategoriesController : Controller
    {
        private readonly IProductSubCategoryService _productSubCategoryService; 
        private readonly EShopSystemConfig _options;
        public ProductSubCategoriesController(IProductSubCategoryService productSubCategoryService, CryptoParamsProtector cryptoParamsProtector, IOptions<EShopSystemConfig> options)
        {
            _productSubCategoryService = productSubCategoryService;
            _options = options.Value;
        }  
      
        [HttpGet]
        [Route("GetSubCategoriesByCategory/{CategoryID}")]
        public async Task<IActionResult> GetSubCategoriesByCategory(int CategoryID)
        {
            try
            {
                return Ok(await _productSubCategoryService.GetSubCategoriesByCategoryAsync(CategoryID));
            }
            catch (Exception ex)
            { 
                return StatusCode(500, ex);
            }
        }
 
        [HttpGet]
        [AllowAnonymous]  
        public ActionResult GetSubCategoryWithProduct(string name,int pageIndex, [ModelBinder(typeof(EncryptDataBinder))] int id)
        {  
            ViewData["SubCategoryID"] = id;
            ViewData["pageIndex"] =  pageIndex;
            ViewData["pageSize"] = _options.PageSize;
            ViewBag.Title = name;
            return View();
        }

        
    }
}