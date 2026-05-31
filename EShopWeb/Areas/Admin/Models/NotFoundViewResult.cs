using Microsoft.AspNetCore.Mvc;

namespace EShopWeb.Areas.Admin.Models
{
    public class NotFoundViewResult : ViewResult
    {
        public NotFoundViewResult(string viewName)
        {
            ViewName = viewName;
        }
    }

    public class HttpStatusCodeWithBodyResult : ViewResult
    {
        public HttpStatusCodeWithBodyResult(int statusCode, string message)
        {
            ViewName = "~/Areas/Admin/Views/Shared/StatusCodeErrorView.cshtml";

        }
    }

}
