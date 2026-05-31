using EShopModels.Common;
using EShopWeb.Filters;
using Microsoft.AspNetCore.Mvc;

namespace EShopWeb.Controllers
{
    [EShopAuthorize(nameof(Roles.User))]
    public class ProductCategoriesController : Controller
    { 
        public ProductCategoriesController() { 
        }      
        public IActionResult Index()
        {
            return View();
        }  
    }
}
