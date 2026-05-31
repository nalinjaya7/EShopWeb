using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace EShopWeb.Areas.Admin.Controllers
{ 
    public class ErrorController : Controller
    {       
        public ErrorController() 
        {
            
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            base.OnActionExecuting(context);
        }

        [AllowAnonymous]
        [Route("/Admin/Error")]
        public IActionResult Error()
        { 
            ViewData["message"] = "Internal server error";  
            return View("Error");
        }

        public ActionResult AccessDenied()
        {
            return View();
        }
    }
 
}