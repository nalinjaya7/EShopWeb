using EShopModels;
using EShopModels.Common;
using EShopModels.Services;
using EShopServices.Services;
using EShopWeb.Areas.Admin.Models;
using EShopWeb.Common;
using EShopWeb.Filters;
using EShopWeb.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Globalization;
using System.Net;

namespace EShopWeb.Areas.Admin.Controllers
{
    [EShopAuthorize(nameof(Roles.Admin))]
    [Area("Admin")]
    public class ProductSubCategoriesController : Controller
    {  
        private readonly CryptoParamsProtector _cryptoParams;
        private readonly ILogger<ProductSubCategoriesController> _logger;
        private readonly IProductSubCategoryService _subCategoryService;
        private readonly IProductCategoryService _productCategoryService;
        private readonly IProductSubCategoryService _productSubCategoryService;

        public ProductSubCategoriesController(IProductSubCategoryService productSubCategoryService, IProductCategoryService productCategoryService, IProductSubCategoryService categoryService, CryptoParamsProtector paramsProtector, IHttpContextAccessor httpContext, ILogger<ProductSubCategoriesController> logger)
        {
            _productSubCategoryService = productSubCategoryService;
            _cryptoParams = paramsProtector; 
            _logger = logger;
            _subCategoryService = categoryService;
            _productCategoryService = productCategoryService;
        }


        [CryptoValueProvider]
        public ActionResult SubCategoryCreate(int id)
        { 
            ProductSubCategoryViewModel subcategory = new ProductSubCategoryViewModel(0, id, "", new byte[0], _cryptoParams);
            subcategory.ProductCategory = new ProductCategoryViewModel(id, "", new byte[0], _cryptoParams);
            return View("SubCategoryCreate", subcategory);
        }

        [CryptoValueProvider]
        [HttpPost, ActionName("SubCategoryCreate")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> CreateProductSubCategory(int id)
        {
            FormValueProvider formValueProvider = new(BindingSource.Form, Request.Form, CultureInfo.InvariantCulture);
            ProductSubCategoryViewModel productSubCategory = new(0, id, "", Array.Empty<byte>(), _cryptoParams);
            await TryUpdateModelAsync(productSubCategory, "", formValueProvider, p => p.ProductCategoryID, p => p.Name);
            ProductCategoryViewModel catModel = new ProductCategoryViewModel(id, "", Array.Empty<byte>(), _cryptoParams);
            if (ModelState.IsValid)
            {
               await _subCategoryService.AddAsync(new ProductSubCategory(productSubCategory.ProductCategoryID, productSubCategory.Name.Trim()));
               return RedirectToAction("ProductCategoryWithSubCategory", "ProductCategories", new { id = catModel.EnID });
            }  
              
            return View("SubCategoryCreate", productSubCategory);
        }

        [CryptoValueProvider]
        public async Task<ActionResult> SubCategoryEdit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeWithBodyResult((int)HttpStatusCode.BadRequest, "Product sub categories Error");
            } 

            var productSubCategoryObj = (ProductSubCategory)await _subCategoryService.GetSingleAsync(id.Value);
            if (productSubCategoryObj == null)
            {
                return new NotFoundViewResult("ProductSubCategoriesNotFoud");
            }
            ProductSubCategoryViewModel productSubCategory = new ProductSubCategoryViewModel(productSubCategoryObj.ID, productSubCategoryObj.ProductCategoryID, productSubCategoryObj.Name, productSubCategoryObj.RowVersion, _cryptoParams)
            {
                Name = productSubCategoryObj.Name,
                ProductCategoryID = productSubCategoryObj.ProductCategoryID,
                IsDeleted = productSubCategoryObj.IsDeleted,
                RowVersion = productSubCategoryObj.RowVersion
            }; 

             productSubCategory.ProductCategory = new ProductCategoryViewModel(productSubCategory.ProductCategoryID, "", Array.Empty<byte>(), _cryptoParams);
           
            return View(productSubCategory);
        }

        [HttpPost, ActionName("SubCategoryEdit")]
        [ValidateAntiForgeryToken]
        [CryptoValueProvider]
        public async Task<ActionResult> SubCategoryUpdate(int id)
        {
            FormValueProvider formValueProvider = new(BindingSource.Form,Request.Form,CultureInfo.InvariantCulture);
            ProductSubCategoryViewModel productSubCategory = new(id, 0, "", new byte[0], _cryptoParams);
            await TryUpdateModelAsync(productSubCategory, "", formValueProvider, p => p.ProductCategoryID, p => p.Name, p => p.RowVersion,p=>p.IsDeleted);
            ProductCategoryViewModel catModel = new ProductCategoryViewModel(productSubCategory.ProductCategoryID, "", Array.Empty<byte>(), _cryptoParams);
            if (ModelState.IsValid)
            {
                await _subCategoryService.UpdateSubCategoryAsync(new ProductSubCategory(productSubCategory.ProductCategoryID, productSubCategory.Name.Trim())
                {
                    RowVersion = productSubCategory.RowVersion,
                    IsDeleted = productSubCategory.IsDeleted,
                    ID = id
                });
                return RedirectToAction("ProductCategoryWithSubCategory","ProductCategories", new { id = catModel.EnID });
            } 
 
            return View("SubCategoryEdit", productSubCategory);
        }

        [CryptoValueProvider]
        public async Task<ActionResult> SubCategoryDelete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeWithBodyResult((int)HttpStatusCode.BadRequest, "Product sub categories Error");
            }
            
            ProductSubCategory productSubCategoryObj = (ProductSubCategory)await _subCategoryService.GetSingleAsync(id.Value);

            if (productSubCategoryObj == null)
            {
                return new NotFoundViewResult("ProductSubCategoriesNotFoud");
            }
            ProductSubCategoryViewModel productSubCategory = new ProductSubCategoryViewModel(productSubCategoryObj.ID, productSubCategoryObj.ProductCategoryID, productSubCategoryObj.Name, productSubCategoryObj.RowVersion, _cryptoParams)
            {
                IsDeleted = productSubCategoryObj.IsDeleted,
                RowVersion = productSubCategoryObj.RowVersion
            }; 
        
            productSubCategory.ProductCategory = new ProductCategoryViewModel(productSubCategory.ProductCategoryID, "", Array.Empty<byte>(), _cryptoParams);
            return View(productSubCategory);
        }

        [CryptoValueProvider]
        [HttpPost, ActionName("SubCategoryDelete")]
        [ValidateAntiForgeryToken]
        public async Task<RedirectToActionResult> DeleteConfirmed(int id)
        { 
            ProductSubCategory subCategory = (ProductSubCategory)await _subCategoryService.DeleteAsync(id);           
            ProductCategoryViewModel model = new ProductCategoryViewModel(subCategory.ProductCategoryID, "", new byte[0], _cryptoParams);
            return RedirectToAction("ProductCategoryWithSubCategory", "ProductCategories", new { id = model.EnID });
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult> GetSubCategoryAndProduct(int id)
        {            
            ProductSubCategory modelobj = (ProductSubCategory)await _productSubCategoryService.GetSubCategoryAndProductAsync(id);
            
            List<SelectListItem> products = new List<SelectListItem>();
            foreach (var item in modelobj.Products)
            {
                products.Add(new SelectListItem() { Text = item.Name, Value = item.ID.ToString(), Selected = false });
            }
            if (modelobj.Products.Count > 0)
            {
                products.Add(new SelectListItem() { Text = "Select Product", Value = "0", Selected = false });
            }

            return Json(new { products = products });

        }
    }
}
