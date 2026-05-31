using EShopModels;
using EShopModels.Common;
using EShopModels.Services;
using EShopWeb.Common;
using EShopWeb.Filters;
using EShopWeb.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Net;

namespace EShopWeb.Controllers
{
    [EShopAuthorize(nameof(Roles.User))] 
    public class ProductsController : Controller
    {
        private readonly IProductService _productService; 
        private readonly IProductSubCategoryService _productSubCategoryService;
        private readonly IInventoryService _inventoryService; 
        private readonly CryptoParamsProtector _cryptoParams; 
        public ProductsController(ILogger<ProductsController> logger,IInventoryService inventoryService, 
             IProductService EShopUserService,IProductSubCategoryService productSubCategory,
            CryptoParamsProtector cryptoParamsProtector)
        {
            _productService = EShopUserService;
            _productSubCategoryService = productSubCategory;
            _cryptoParams = cryptoParamsProtector; 
            _inventoryService = inventoryService; 
        }

        public ActionResult ProductUpload()
        {
            ViewData["Title"] = "Upload Products";
            return View();
        } 
     
        [HttpGet]
        [AllowAnonymous]
        public async Task<JsonResult> GetProductSubCategories(int CategoryId)
        {
            List<ProductSubCategoryViewModel> ProductSubCategories = new();
            var listPaginated = (List<ProductSubCategory>)await _productSubCategoryService.GetSubCategoriesByCategoryAsync(CategoryId);
            foreach (ProductSubCategory item in listPaginated)
                {
                    ProductSubCategories.Add(new ProductSubCategoryViewModel(item.ID, CategoryId, item.Name,item.RowVersion, _cryptoParams)
                    {
                        
                    });
                }
             
            return Json(new { SubCategories = new SelectList(ProductSubCategories, "ID", "Name") });
        }
           
        [HttpGet]
        public async Task<JsonResult> GetInventoryByCode(string code)
        {
            Inventory response = (Inventory)await _inventoryService.GetSingleAsync(code);            
            return Json(new { Inventory = response });
        }

        [CryptoValueProvider]
        [AllowAnonymous]
        public async Task<ActionResult> Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeWithBodyResult((int)HttpStatusCode.BadRequest, "Products Error");
            }
            Product productObj = (Product)await _productService.GetByIDAsync(id.Value);
            if (productObj == null)
            {
                return new NotFoundViewResult("ProductsNotFound");
            }
            ProductViewModel product = new ProductViewModel(productObj.ID, productObj.ProductSubCategoryID, productObj.ProductCategoryID, productObj.Name, 0, false, 0, productObj.RowVersion, _cryptoParams)
            {
                ProductImage = productObj.ProductImage,
                ProductSubCategory = new ProductSubCategoryViewModel(productObj.ProductSubCategoryID, productObj.ProductCategoryID, "", new byte[0], _cryptoParams),
                IsDeleted = productObj.IsDeleted,
                BarCode = productObj.BarCode,
                ItemCode = productObj.ItemCode,
                Inventories = productObj.Inventories.Select(i => new InventoryViewModel(i.ID, i.Code, i.ProductID, i.UnitTypeID, i.Quantity, i.BatchID, i.SellingPrice, i.PurchasePrice, i.ReservedQuantity, i.RowVersion, _cryptoParams)
                {

                }).ToList()
            };

            ViewData["Title"] = productObj.Name;
            return View(product);
        } 

        [HttpGet]
        [CryptoValueProvider]
        public async Task<ActionResult> ProductDetails(int id)
        {
            return Ok(await _productService.GetProductDetailsAsync(id));
        }
    }
}
