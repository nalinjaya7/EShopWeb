using EShopModels;
using EShopModels.Common;
using EShopModels.Services;
using EShopWeb.Areas.Admin.Models;
using EShopWeb.Common;
using EShopWeb.Filters;
using EShopWeb.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.Globalization;
using System.Net;

namespace EShopWeb.Areas.Admin.Controllers
{
    [EShopAuthorize(nameof(Roles.Admin))]
    [Area("Admin")]
    public class ProductCategoriesController : Controller
    {  
        private readonly IHttpContextAccessor _contextAccessor;
        private readonly CryptoParamsProtector _cryptoParams;
        private readonly ILogger<ProductCategoriesController> _logger;
        private readonly IProductCategoryService _productCategoryService;

        public ProductCategoriesController(IProductCategoryService productCategoryService, CryptoParamsProtector paramsProtector,IHttpContextAccessor httpContext, ILogger<ProductCategoriesController> logger)
        {
            _cryptoParams = paramsProtector;
            _contextAccessor = httpContext; 
            _logger = logger;
            _productCategoryService = productCategoryService;
        }

        public async Task<ActionResult> ProductCategoryList()
        {
            List<ProductCategoryViewModel> productCategories = new(); 
            List<ProductCategory> categories = (List<ProductCategory>)await _productCategoryService.ProductCategoryListAsync();

            foreach (var item in categories)
            {
                productCategories.Add(new ProductCategoryViewModel(item.ID, item.Name, item.RowVersion, _cryptoParams)
                {
                    IsDeleted = item.IsDeleted
                });
            }
            return View(productCategories);
        }
 
        public ActionResult ProductCategoryCreate()
        {
            return View("ProductCategoryCreate");
        }

        [HttpPost, ActionName("ProductCategoryCreate")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> CreateProductCategories()
        {
            FormValueProvider formValueProvider = new(BindingSource.Form, Request.Form, CultureInfo.InvariantCulture);
            ProductCategoryViewModel productCategory = new(0, "", Array.Empty<byte>(), _cryptoParams);
            await TryUpdateModelAsync(productCategory, "", formValueProvider, p => p.Name);

            if (ModelState.IsValid)
            {
                ProductCategory categoryobj = new ProductCategory(productCategory.Name.Trim());
                await _productCategoryService.AddAsync(categoryobj);
                return RedirectToAction("ProductCategoryList");
            }

            return View("ProductCategoryCreate", productCategory);
        }

        [CryptoValueProvider]
        public async Task<ActionResult> ProductCategoryEdit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeWithBodyResult((int)HttpStatusCode.BadRequest, "Product categories Error");
            }
            ProductCategoryViewModel productCategory = new(0, "",Array.Empty<byte>(),_cryptoParams);
            ProductCategory productCategoryobj = (ProductCategory)await _productCategoryService.GetSingleAsync(id.Value);
            productCategory = new(productCategoryobj.ID, productCategoryobj.Name, productCategoryobj.RowVersion , _cryptoParams);
             
            return View(productCategory);
        }

        [HttpPost, ActionName("ProductCategoryEdit")]
        [CryptoValueProvider]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit([ModelBinder(typeof(EncryptDataBinder))] int id)
        {
            ModelState.Clear();
            ProductCategoryViewModel productCategory = new(id, "", new byte[0], _cryptoParams);
            FormValueProvider formValProvider = new(BindingSource.Form, HttpContext.Request.Form, CultureInfo.InvariantCulture);
            await TryUpdateModelAsync<ProductCategoryViewModel>(productCategory, "", formValProvider, p => p.Name, p => p.RowVersion);
            TryValidateModel(productCategory);

            if (ModelState.IsValid)
            {
                await _productCategoryService.UpdateAsync(new ProductCategory(productCategory.Name.Trim()) {ID=id, ModifiedDate = DateTime.Now,RowVersion = productCategory.RowVersion });
                return RedirectToAction("ProductCategoryList");
            } 
            return View("ProductCategoryEdit", productCategory);
        }

        [CryptoValueProvider]
        public async Task<ActionResult> ProductCategoryDelete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeWithBodyResult((int)HttpStatusCode.BadRequest, "Product categories Error");
            }
             
            ProductCategory productCategoryObj = (ProductCategory)await _productCategoryService.GetSingleAsync(id.Value);
            if (productCategoryObj == null)
            {
                return new NotFoundViewResult("ProductCategoriesNotFound");
            }

            ProductCategoryViewModel productCategory = new(productCategoryObj.ID, productCategoryObj.Name, productCategoryObj.RowVersion, _cryptoParams)
            {
                IsDeleted = productCategoryObj.IsDeleted, 
                CreatedDate = productCategoryObj.CreatedDate,
                ModifiedDate = productCategoryObj.ModifiedDate
            };

            return View(productCategory);
        }

        [CryptoValueProvider]
        [HttpPost, ActionName("ProductCategoryDelete")]
        [ValidateAntiForgeryToken]
        public async Task<RedirectToActionResult> DeleteConfirmed(int id)
        {
            ProductCategoryViewModel productCategory = new(id, "", Array.Empty<byte>(), _cryptoParams);
            await _productCategoryService.DeleteProductCategoryAsync(id);
            return RedirectToAction("ProductCategoryList", "ProductCategories", new { area = "Admin" });
        }

        [CryptoValueProvider]
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> ProductCategoryWithSubCategory(int id)
        {
            ProductCategory category = (ProductCategory)await _productCategoryService.GetCategoryAsync(id);
            ProductCategoryViewModel model = new ProductCategoryViewModel(category.ID, category.Name, category.RowVersion, _cryptoParams);
            model.ProductSubCategories = new List<ProductSubCategoryViewModel>();
            foreach (ProductSubCategory item in category.ProductSubCategories)
            {
                model.ProductSubCategories.Add(new ProductSubCategoryViewModel(item.ID, item.ProductCategoryID, item.Name, item.RowVersion, _cryptoParams)
                {
                    IsDeleted =item.IsDeleted 
                });
            } 
            return View("ProductCategoryWithSubCategory", model);
        }
    }
}

