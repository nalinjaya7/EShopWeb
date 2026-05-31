using EShopWeb.Areas.Admin.Models;
using EShopWeb.Common;
using EShopWeb.Components;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Security.Claims;
using System.Text.Json;

namespace EShopWeb.Areas.Admin.Components
{
    public class ProductReportsViewComponent : ViewComponent
    {
        private readonly CryptoParamsProtector cryptoParams;
        private readonly JsonSerializerOptions options;
        private readonly ILogger<DynamicMenuViewComponent> _logger; 
        public ProductReportsViewComponent(CryptoParamsProtector paramsProtector, ILogger<DynamicMenuViewComponent> logger)
        {
            cryptoParams = paramsProtector; 
            _logger = logger;
            options = new JsonSerializerOptions();
            options.PropertyNameCaseInsensitive = true;
            options.IncludeFields = false;
        }

        public async Task<IViewComponentResult> InvokeAsync(int ProductID,DateTime FromDate,DateTime ToDate)
        {
            ProductsReportModel model = new ProductsReportModel(0,ProductID, FromDate, ToDate);
            return View(model);
        }

        public async Task ErrorMessages(HttpResponseMessage response)
        {
            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                ModelState.AddModelError("", "Not Found");
            }
            else if (response.StatusCode == HttpStatusCode.InternalServerError)
            {
                ModelState.AddModelError("", "Server Error");
            }
            else if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                ModelState.AddModelError("", "Un authorized");
            }
            else if (response.StatusCode == HttpStatusCode.ServiceUnavailable)
            {
                ModelState.AddModelError("", "Service Unavailable");
            }
            string USERNAME = ""; string EMAILID = ""; string Name = "";
            string exception = await response.Content.ReadAsStringAsync();
            if (HttpContext.User.Identity != null && HttpContext.User.Identity.IsAuthenticated)
            {
                Claim claim = HttpContext.User.Claims.Where(b => b.Type == "USERNAME").First();
                USERNAME = claim.Value;

                claim = HttpContext.User.Claims.Where(b => b.Type == "EMAILID").First();
                EMAILID = claim.Value;

                Name = HttpContext.User.Identity.Name;
            }
            _logger.Log(LogLevel.Error, new Exception(exception), "{Name},{USERNAME},{EMAILID},{TypeName}", new object[] { Name, USERNAME, EMAILID, this.GetType().Name });
        }
    }
}
