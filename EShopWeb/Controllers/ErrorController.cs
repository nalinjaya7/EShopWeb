using EShopWeb.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace EShopWeb.Controllers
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
         
        [Route("/Error/Error")]
        public IActionResult error(int? statusCode)
        { 
            ErrorViewModel errorView = new ErrorViewModel();
            errorView.ExceptionMessage = "Internal Server Error";
            errorView.RequestId = "1";
            return View(errorView); 
        }

        public ActionResult AccessDenied()
        {
            return View();
        }
         
    }

    public class NotFoundViewResult : ViewResult
    {
        public NotFoundViewResult(string viewName)
        {
            ViewName = viewName;            
        }
    }

    public class HttpStatusCodeWithBodyResult : ViewResult
    { 
        public HttpStatusCodeWithBodyResult(int statusCode,string message)
        {          
            ViewName = "~/Views/Shared/StatusCodeErrorView.cshtml";
        }         
    }
}