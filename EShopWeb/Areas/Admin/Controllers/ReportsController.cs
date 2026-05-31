using EShopModels;
using EShopModels.Common;
using EShopModels.Services;
using EShopServices.Services;
using EShopWeb.Areas.Admin.Models;
using EShopWeb.Common;
using EShopWeb.Filters;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ServiceReference1;
using System.Net;
using System.Net.Http.Headers;
using System.ServiceModel;
using System.Text.Json;

namespace EShopWeb.Areas.Admin.Controllers
{
    [EShopAuthorize(nameof(Roles.Admin))]
    [Area("Admin")]
    public class ReportsController : Controller
    { 
        private readonly IHttpContextAccessor _contextAccessor; 
        private readonly JsonSerializerOptions options;
        private readonly IProductCategoryService _productCategoryService;
        private readonly IProductSubCategoryService _productSubCategoryService;
        private readonly IEShopUserService _eShopUserService;

        public ReportsController(IProductSubCategoryService productSubCategoryService, IProductCategoryService productCategoryService,IEShopUserService eShopUserService, CryptoParamsProtector paramsProtector,IHttpContextAccessor httpContext, ILogger<EShopUsersController> logger)
        {
            _productSubCategoryService = productSubCategoryService;
            _productCategoryService = productCategoryService;
            _eShopUserService = eShopUserService;
            _contextAccessor = httpContext; 
             options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                IncludeFields = false
            };
        }

        public async Task<IActionResult> Products()
        {
            List<SelectListItem> ProductCategories = new List<SelectListItem>();
            List<ProductCategory> modelsObj = (List<ProductCategory>)await _productCategoryService.SelectAllCategoryWithSubCategoryAsync();

            foreach (ProductCategory item in modelsObj)
            {
                var newgroup = new SelectListGroup { Name = item.Name };
                foreach (ProductSubCategory Subitem in item.ProductSubCategories)
                {
                    ProductCategories.Add(new SelectListItem() { Text = Subitem.Name, Value = Subitem.ID.ToString(), Selected = false, Group = newgroup });
                }
            }
            ProductCategories.Add(new SelectListItem() { Text = "Select Category", Value = "0", Selected = true });
            ViewBag.ProductSubCategoryID = new SelectList(ProductCategories, "Value", "Text", 0);

            List<SelectListItem> products = new List<SelectListItem>();
            products.Add(new SelectListItem() { Text = "Select Product", Value = "0", Selected = true });
            ViewBag.ProductID = new SelectList(products, "Value", "Text", 0);

            ProductsReportModel model = new ProductsReportModel(0, 0, DateTime.Now, DateTime.Now);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Products(int ProductSubCategoryID,int ProductID, DateTime FromDate, DateTime ToDate)
        {
            List<SelectListItem> ProductCategories = new List<SelectListItem>();
            List<ProductCategory> modelsObj = (List<ProductCategory>)await _productCategoryService.SelectAllCategoryWithSubCategoryAsync();

            foreach (ProductCategory item in modelsObj)
            {
                var newgroup = new SelectListGroup { Name = item.Name };
                foreach (ProductSubCategory Subitem in item.ProductSubCategories)
                {
                    ProductCategories.Add(new SelectListItem() { Text = Subitem.Name, Value = Subitem.ID.ToString(), Selected = false, Group = newgroup });
                }
            }
            ProductCategories.Add(new SelectListItem() { Text = "Select Category", Value = "0", Selected = (ProductSubCategoryID == 0) });
            ViewBag.ProductSubCategoryID = new SelectList(ProductCategories, "Value", "Text", ProductSubCategoryID);

            ProductSubCategory modelobj = (ProductSubCategory)await _productSubCategoryService.GetSubCategoryAndProductAsync(ProductSubCategoryID);
            List<SelectListItem> products = new List<SelectListItem>();
            foreach (var item in modelobj.Products)
            {
                products.Add(new SelectListItem() { Text = item.Name, Value = item.ID.ToString(), Selected = (item.ID == ProductID) });
            }
            products.Add(new SelectListItem() { Text = "Select Product", Value = "0", Selected = (ProductID == 0) });
            ViewBag.ProductID = new SelectList(products, "Value", "Text", ProductID);

            ProductsReportModel model = new ProductsReportModel(ProductSubCategoryID, ProductID,FromDate, ToDate);
            return View(model);
        }

        public IActionResult ProductsPdfView(DateTime FromDate, DateTime ToDate, int ProductID)
        {
            ServiceReference1.ParameterValue[] parameters = new ServiceReference1.ParameterValue[3];
            parameters[0] = new ParameterValue();
            parameters[0].Name = "FromDate";
            parameters[0].Value = FromDate.ToShortDateString();
            parameters[0].Label = FromDate.ToShortDateString();

            parameters[1] = new ParameterValue();
            parameters[1].Name = "ToDate";
            parameters[1].Value = ToDate.ToShortDateString();
            parameters[1].Label = ToDate.ToShortDateString();
                        
            parameters[2] = new ParameterValue();
            parameters[2].Name = "ProductID";
            parameters[2].Value = ProductID.ToString();
            parameters[2].Label = ProductID.ToString();

            ServiceReference1.RenderRequest request = new ServiceReference1.RenderRequest();
            request.Format = "PDF";
            request.ExecutionHeader = new ServiceReference1.ExecutionHeader();

            ServiceReference1.SetExecutionParametersRequest paraRequest = new ServiceReference1.SetExecutionParametersRequest();
            paraRequest.Parameters = parameters;
            paraRequest.ExecutionHeader = new ServiceReference1.ExecutionHeader();
            paraRequest.ParameterLanguage = "en-US";
            paraRequest.TrustedUserHeader = new ServiceReference1.TrustedUserHeader();

            BasicHttpBinding rsBinding = new BasicHttpBinding();
            rsBinding.Security.Mode = BasicHttpSecurityMode.TransportCredentialOnly;
            rsBinding.MaxReceivedMessageSize = Int32.MaxValue;
            rsBinding.Security.Transport.ClientCredentialType = HttpClientCredentialType.Ntlm;
            rsBinding.SendTimeout = TimeSpan.FromMinutes(3);

            EndpointAddress rsEndpointAddress = new EndpointAddress("http://laptop-2s6fkcs9/ReportServer2019/ReportExecution2005.asmx");
            ServiceReference1.ReportExecutionServiceSoapClient client = new ServiceReference1.ReportExecutionServiceSoapClient(rsBinding, rsEndpointAddress);

            ServiceReference1.LoadReportResponse res = client.LoadReport(new ServiceReference1.LoadReportRequest() { Report = "/Report-Project/ProductReport-jwt" });
            paraRequest.ExecutionHeader.ExecutionID = res.executionInfo.ExecutionID;
            request.ExecutionHeader.ExecutionID = res.executionInfo.ExecutionID;
            client.SetExecutionParameters(paraRequest);

            byte[] result = client.Render(request).Result;
            var response = new HttpResponseMessage(HttpStatusCode.OK);
            response.Content = new ByteArrayContent(result);
            response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/pdf");

            System.IO.Stream contentStream2 = response.Content.ReadAsStreamAsync().Result;
            return new FileStreamResult(contentStream2, "application/pdf");
        }

        [HttpGet]
        public async Task<IActionResult> ShoppingCarts()
        {
            List<SelectListItem> users = new List<SelectListItem>();
            List<EShopUser> listPaginated = (List<EShopUser>)await _eShopUserService.GetAllUsersAsync();
            foreach (EShopUser item in listPaginated)
            {
                users.Add(new SelectListItem() { Text = item.FirstName + " " + item.LastName, Value = item.ID.ToString(), Selected = false });
            }
            users.Add(new SelectListItem() { Selected = true, Text = "All Users", Value = "0" });
            ViewData["UserID"] = new SelectList(users, "Value", "Text");
            SalesReportModel model = new SalesReportModel(DateTime.Now, DateTime.Now, 0);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ShoppingCarts(int UserID, DateTime FromDate, DateTime ToDate)
        {
            List<SelectListItem> users = new List<SelectListItem>();
            List<EShopUser> listPaginated = (List<EShopUser>)await _eShopUserService.GetAllUsersAsync();
            foreach (EShopUser item in listPaginated)
            {
                users.Add(new SelectListItem() { Text = item.FirstName + " " + item.LastName, Value = item.ID.ToString(), Selected = false });
            }
            users.Add(new SelectListItem() { Selected = true, Text = "All Users", Value = "0" });

            ViewData["UserID"] = new SelectList(users, "Value", "Text");
            SalesReportModel model = new SalesReportModel(FromDate, ToDate, UserID);
            return View(model);
        }

        public IActionResult ShoppingCartsPdfView(DateTime FromDate,DateTime ToDate,int UserID)
        {
            ServiceReference1.ParameterValue[] parameters = new ServiceReference1.ParameterValue[3];
            parameters[0] = new ParameterValue();
            parameters[0].Name = "FromDate";
            parameters[0].Value = FromDate.ToShortDateString();
            parameters[0].Label = FromDate.ToShortDateString();

            parameters[1] = new ParameterValue();
            parameters[1].Name = "ToDate";
            parameters[1].Value = ToDate.ToShortDateString();
            parameters[1].Label = ToDate.ToShortDateString();

            parameters[2] = new ParameterValue();
            parameters[2].Name = "UserID";
            parameters[2].Value = UserID.ToString();
            parameters[2].Label = UserID.ToString(); 

            ServiceReference1.RenderRequest request = new ServiceReference1.RenderRequest();
            request.Format = "PDF";
            request.ExecutionHeader = new ServiceReference1.ExecutionHeader();
              
            ServiceReference1.SetExecutionParametersRequest paraRequest = new ServiceReference1.SetExecutionParametersRequest();
            paraRequest.Parameters = parameters;
            paraRequest.ExecutionHeader = new ServiceReference1.ExecutionHeader();
            paraRequest.ParameterLanguage = "en-US";
            paraRequest.TrustedUserHeader = new ServiceReference1.TrustedUserHeader();

            BasicHttpBinding rsBinding = new BasicHttpBinding();
            rsBinding.Security.Mode = BasicHttpSecurityMode.TransportCredentialOnly;
            rsBinding.MaxReceivedMessageSize = Int32.MaxValue;
            rsBinding.Security.Transport.ClientCredentialType = HttpClientCredentialType.Ntlm;
            rsBinding.SendTimeout = TimeSpan.FromMinutes(3);

            EndpointAddress rsEndpointAddress = new EndpointAddress("http://laptop-2s6fkcs9/ReportServer2019/ReportExecution2005.asmx");

            ServiceReference1.ReportExecutionServiceSoapClient client = new ServiceReference1.ReportExecutionServiceSoapClient(rsBinding, rsEndpointAddress);
                        
            ServiceReference1.LoadReportResponse res = client.LoadReport(new ServiceReference1.LoadReportRequest() { Report = "/Report-Project/ShoppingCartReport-jwt" });
            paraRequest.ExecutionHeader.ExecutionID = res.executionInfo.ExecutionID;
            request.ExecutionHeader.ExecutionID = res.executionInfo.ExecutionID;
            client.SetExecutionParameters(paraRequest);
     
            byte[] result = client.Render(request).Result;
            var response = new HttpResponseMessage(HttpStatusCode.OK);
            response.Content = new ByteArrayContent(result);
            response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/pdf");

            System.IO.Stream contentStream2 = response.Content.ReadAsStreamAsync().Result;
            return new FileStreamResult(contentStream2, "application/pdf");
        }

        public IActionResult Users()
        {
            return View();
        }

        public IActionResult ViewUserPdf()
        {
            ServiceReference1.RenderRequest request = new ServiceReference1.RenderRequest();
            request.Format = "PDF";
            request.ExecutionHeader = new ServiceReference1.ExecutionHeader();

            BasicHttpBinding rsBinding = new BasicHttpBinding(BasicHttpSecurityMode.TransportCredentialOnly); 
            rsBinding.MaxReceivedMessageSize = Int32.MaxValue;
            rsBinding.MaxBufferSize = int.MaxValue;
            rsBinding.Security.Transport.ClientCredentialType = HttpClientCredentialType.Ntlm;

            EndpointAddress rsEndpointAddress = new EndpointAddress("http://laptop-2s6fkcs9/ReportServer2019/ReportExecution2005.asmx");
            ServiceReference1.ReportExecutionServiceSoapClient client = new ServiceReference1.ReportExecutionServiceSoapClient(rsBinding, rsEndpointAddress);
            ServiceReference1.LoadReportResponse res = client.LoadReport(new ServiceReference1.LoadReportRequest() { Report = "/Report-Project/UsersReport-jwt" });
            request.ExecutionHeader.ExecutionID = res.executionInfo.ExecutionID;

            byte[] result = client.Render(request).Result;
            var response = new HttpResponseMessage(HttpStatusCode.OK);
            response.Content = new ByteArrayContent(result);
            response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/pdf");

            System.IO.Stream contentStream2 = response.Content.ReadAsStreamAsync().Result;
            return new FileStreamResult(contentStream2, "application/pdf");
        }
    }
}
