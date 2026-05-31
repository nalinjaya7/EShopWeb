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
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Options;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.Net;

namespace EShopWeb.Areas.Admin.Controllers
{
    [EShopAuthorize(nameof(Roles.Admin))]
    [Area("Admin")]
    public class ProductsController : Controller
    {   
        private readonly CryptoParamsProtector _cryptoParams; 
        private readonly ILogger<ProductsController> _logger;
        private readonly IProductService _productService;
        private readonly EShopSystemConfig _options;
        private readonly IProductSubCategoryService _productSubCategoryService;
        private readonly IProductCategoryService _productCategoryService;
        private readonly IUnitTypeService _unitTypeService;
        private readonly IInventoryService _inventoryService;

        public ProductsController(IInventoryService inventoryService, IUnitTypeService unitTypeService, IProductCategoryService productCategoryservice,IOptions<EShopSystemConfig> options,IProductSubCategoryService subCategoryService,IProductService productService, CryptoParamsProtector paramsProtector, ILogger<ProductsController> logger)
        {
            _unitTypeService = unitTypeService;
            _cryptoParams = paramsProtector;
            _productService = productService;     
            _logger = logger;    
            _options = options.Value;
            _productSubCategoryService = subCategoryService;
            _productCategoryService = productCategoryservice;
            _inventoryService = inventoryService;
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<JsonResult> GetUnitTypes()
        {
            List<UnitType> unitTypeModels = (List<UnitType>)await _unitTypeService.GetAllActiveUnitTypesAsync();

            return Json(new { UnitTypes = unitTypeModels });
        }

        public ActionResult ProductUpload()
        {
            return View();
        }

        [HttpPost, HttpGet]
        public async Task<ActionResult> ProductList(int? pagenumber)
        {
            List<ProductViewModel> models = new();
            List<SelectListItem> ProductSubCategories = new();
            Product product = new(0, 0, "", 0, false, 0);

            List<ProductCategory> ProductSubCategoriesObj = (List<ProductCategory>)await _productCategoryService.SelectAllCategoryWithSubCategoryAsync();
            foreach (ProductCategory Categoryitem in ProductSubCategoriesObj)
            {
                SelectListGroup CategoryGroup = new SelectListGroup() { Name= Categoryitem.Name };
                foreach (ProductSubCategory itemObj in Categoryitem.ProductSubCategories)
                {
                    ProductSubCategories.Add(new SelectListItem(itemObj.Name, itemObj.ID.ToString(), (product.ProductSubCategoryID == itemObj.ID))
                    {
                      Group = CategoryGroup
                    }); 
                }
            } 

            ProductSubCategories.Insert(0, new SelectListItem("All", "0"));
            ViewData["ProductSubCategoryID"] = ProductSubCategories;
            return View("ProductList", models);
        }

        [HttpGet]
        public async Task<JsonResult> GetPagedProducts(int pageNo, int pageSize, int subcategoryId, string productName, string itemCode)
        {
            List<ProductViewModel> models = new();
            Product product = new(0, 0, "", 0, false, 0);
            product.ProductSubCategoryID = subcategoryId;
            product.Name = itemCode;
            Tuple<List<Product>, int> products = (Tuple<List<Product>, int>)await _productService.SearchAllAsync(pageNo, _options.PageSize, subcategoryId, productName, itemCode);
            foreach (Product item in products.Item1)
            {
                models.Add(new ProductViewModel(item.ID, item.ProductSubCategoryID, item.ProductCategoryID, item.Name,0, false, 0, item.RowVersion, _cryptoParams)
                {
                    IsDeleted = item.IsDeleted,
                    ProductImage = item.ProductImage,
                   BarCode = item.BarCode,
                   ItemCode = item.ItemCode
                });
            }
            return Json(new { products = models, totalItems = products.Item2 });
        }

        [CryptoValueProvider]
        public async Task<ActionResult> ProductDetails(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeWithBodyResult((int)HttpStatusCode.BadRequest, "Products Error");
            }
            var productObj = (Product)await _productService.GetSingleAsync(id.Value);
            if (productObj == null)
            {
                return new NotFoundViewResult("ProductsNotFound");
            }
            ProductViewModel product = new ProductViewModel(productObj.ID, productObj.ProductSubCategoryID, productObj.ProductCategoryID, productObj.Name, productObj.ReOrderLevel, false, productObj.TaxRate, productObj.RowVersion, _cryptoParams)
            {
                ProductImage = productObj.ProductImage,
                CreatedDate = productObj.CreatedDate,
                ModifiedDate = productObj.ModifiedDate,
                BarCode = productObj.BarCode,
                ItemCode = productObj.ItemCode,
                ProductSubCategory = new ProductSubCategoryViewModel(0, 0, productObj.ProductSubCategory.Name, new byte[0], _cryptoParams)
            }; 

            return View(product);
        }

        [HttpGet] 
        public async Task<ActionResult> ProductCreate()
        {
            List<SelectListItem> ProductSubCategories = new();
            List<ProductCategory> ProductSubCategoriesObj = (List<ProductCategory>)await _productCategoryService.SelectAllCategoryWithSubCategoryAsync();
            foreach (ProductCategory Categoryitem in ProductSubCategoriesObj)
            {
                SelectListGroup CategoryGroup = new SelectListGroup() { Name = Categoryitem.Name };
                foreach (ProductSubCategory itemObj in Categoryitem.ProductSubCategories)
                {
                    ProductSubCategories.Add(new SelectListItem(itemObj.Name, itemObj.ID.ToString(),false)
                    {
                        Group = CategoryGroup
                    });
                }
            }

            ProductSubCategories.Insert(0, new SelectListItem("Select Category", "0"));
            ViewData["ProductSubCategoryID"] = ProductSubCategories;

            ProductViewModel model = new(0,0,0,"", 0, false,0,Array.Empty<byte>(),_cryptoParams); 
            return View("ProductCreate", model);
        }

        [HttpPost, ActionName("ProductCreate")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> CreateProduct(IFormFile ProductImage)
        {
            FormValueProvider formValueProvider = new(BindingSource.Form, Request.Form, CultureInfo.InvariantCulture);
            ProductViewModel product = new(0, 0,0, "", 0, false, 0,new byte[0],_cryptoParams); 
            product.RowVersion = new byte[0];
  
            await TryUpdateModelAsync<ProductViewModel>(product, "", formValueProvider, p => p.ProductImage, p => p.ProductSubCategoryID,p => p.ProductCategoryID, p => p.Name, p => p.BarCode, p => p.ItemCode, p => p.RowVersion, p => p.ReOrderLevel, p => p.TaxInclude, p => p.TaxRate);
            if (ProductImage.ContentType != "image/jpeg")
            {
                ModelState.AddModelError("", "Image should be jpg file");
            }
            else if (Request.Form.Files["ProductImage"] != null)
            {
                product.ProductImage = ConvertImageToByteArray(ProductImage, 100, 100);
            }
            product.ProductCategoryID = product.ProductSubCategoryID;
            TryValidateModel(product); 
            ModelState.Remove("ProductCategoryID");
            ModelState.Remove("ProductImage");

            if (ModelState.IsValid)
            {               
                Product obj = new Product(product.ProductSubCategoryID,product.ProductCategoryID,product.Name.Trim(),  product.ReOrderLevel, product.TaxInclude, product.TaxRate);
                obj.BarCode = product.BarCode;
                obj.ItemCode = product.ItemCode;
                obj.ProductImage = product.ProductImage;
                await _productService.AddAsync(obj);
                var productID = obj.ID;
            }
            else
            {
                List<SelectListItem> ProductSubCategories = new();
                List<ProductCategory> ProductSubCategoriesObj = (List<ProductCategory>)await _productCategoryService.SelectAllCategoryWithSubCategoryAsync();
                foreach (ProductCategory Categoryitem in ProductSubCategoriesObj)
                {
                    SelectListGroup CategoryGroup = new SelectListGroup() { Name = Categoryitem.Name };
                    foreach (ProductSubCategory itemObj in Categoryitem.ProductSubCategories)
                    {
                        ProductSubCategories.Add(new SelectListItem(itemObj.Name, itemObj.ID.ToString(), false)
                        {
                            Group = CategoryGroup
                        });
                    }
                }

                ProductSubCategories.Insert(0, new SelectListItem("Select Category", "0"));
                ViewData["ProductSubCategoryID"] = ProductSubCategories;
                return View("ProductCreate", product);
            }
            return RedirectToAction("ProductList", "Products");
        }

        [CryptoValueProvider]
        public async Task<ActionResult> ProductEdit(int? id)
        {            
            if (id == null)
            {
                return new HttpStatusCodeWithBodyResult((int)HttpStatusCode.BadRequest, "Products Error");
            }
             
            var productObj = (Product)await _productService.GetSingleAsync(id.Value);
            if (productObj == null)
            {
                return new NotFoundViewResult("ProductsNotFound");
            }
            ProductViewModel product = new ProductViewModel(productObj.ID, productObj.ProductSubCategoryID, productObj.ProductCategoryID, productObj.Name, productObj.ReOrderLevel, productObj.TaxInclude, productObj.TaxRate, productObj.RowVersion, _cryptoParams)
            {
                CreatedDate = productObj.CreatedDate,
                ProductImage = productObj.ProductImage,
                BarCode = productObj.BarCode,
                ItemCode = productObj.ItemCode
            }; 
            product.ProductCategoryID = productObj.ProductCategoryID;
            product.ProductSubCategoryID = productObj.ProductSubCategoryID;

            List<SelectListItem> ProductSubCategories = new();
            List<ProductCategory> ProductSubCategoriesObj = (List<ProductCategory>)await _productCategoryService.SelectAllCategoryWithSubCategoryAsync();
            foreach (ProductCategory Categoryitem in ProductSubCategoriesObj)
            {
                SelectListGroup CategoryGroup = new SelectListGroup() { Name = Categoryitem.Name };
                foreach (ProductSubCategory itemObj in Categoryitem.ProductSubCategories)
                {
                    ProductSubCategories.Add(new SelectListItem(itemObj.Name, itemObj.ID.ToString(), false)
                    {
                        Group = CategoryGroup
                    });
                }
            }

            ProductSubCategories.Insert(0, new SelectListItem("Select Category", "0"));
            ViewData["ProductSubCategoryID"] = ProductSubCategories;
            return View("ProductEdit", product);
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<JsonResult> GetProductSubCategories(int CategoryId)
        {
            Thread.Sleep(2000);
            List<SelectListItem> selectLists = new List<SelectListItem>();

            List<ProductSubCategory> listPaginated =(List<ProductSubCategory>) await _productSubCategoryService.GetSubCategoriesByCategoryAsync(CategoryId);
            foreach (ProductSubCategory item in listPaginated)
            {
                selectLists.Add(new SelectListItem() { Text= item.Name,Value= item.ID.ToString() }); 
            } 
            return Json(new { subCategories = selectLists });
        }
 
        [HttpPost, ActionName("ProductEdit")]
        [ValidateAntiForgeryToken]
        [CryptoValueProvider]
        public async Task<ActionResult> EditProduct([ModelBinder(typeof(EncryptDataBinder))] int id)
        {
            FormValueProvider formValProvider = new(BindingSource.Form, HttpContext.Request.Form, CultureInfo.InvariantCulture);
            ProductViewModel product = new(id, 0, 0, "", 0, false, 0.00m, new byte[0], _cryptoParams);
            IFormFile? ProductImage = Request.Form.Files["ProductImage"];
            await TryUpdateModelAsync<ProductViewModel>(product, "", formValProvider, p => p.Name, p => p.ProductSubCategoryID, p => p.ProductCategoryID,
                p => p.CreatedDate, p => p.BarCode, p => p.RowVersion, p => p.ItemCode, p => p.ReOrderLevel, p => p.TaxInclude, p => p.TaxRate);
            
            if (ProductImage != null && ProductImage.ContentType != "image/jpeg")
            {
                ModelState.AddModelError("","Image should be jpg file");
            }
            else if (Request.Form.Files["ProductImage"] != null)
            {
                product.ProductImage = ConvertImageToByteArray(ProductImage, 100, 100);
            }

            product.ProductCategoryID = product.ProductSubCategoryID;
            ModelState.Remove("ProductImage");
            ModelState.Remove("ProductCategoryID");

            TryValidateModel(product);
            if (ModelState.IsValid)
            {
                await _productService.UpdateAsync(id, new Product(product.ProductSubCategoryID, product.ProductCategoryID, product.Name, product.ReOrderLevel, product.TaxInclude, product.TaxRate)
                {
                    ID = id,
                    ModifiedDate = product.ModifiedDate,
                    RowVersion = product.RowVersion,
                    ProductImage = product.ProductImage,
                    BarCode = product.BarCode,
                    ItemCode = product.ItemCode
                });
                return RedirectToAction("ProductList","Products");
            }
            else
            {
                List<SelectListItem> ProductSubCategories = new();
                List<ProductCategory> ProductSubCategoriesObj = (List<ProductCategory>)await _productCategoryService.SelectAllCategoryWithSubCategoryAsync();
                foreach (ProductCategory Categoryitem in ProductSubCategoriesObj)
                {
                    SelectListGroup CategoryGroup = new SelectListGroup() { Name = Categoryitem.Name };
                    foreach (ProductSubCategory itemObj in Categoryitem.ProductSubCategories)
                    {
                        ProductSubCategories.Add(new SelectListItem(itemObj.Name, itemObj.ID.ToString(), false)
                        {
                            Group = CategoryGroup
                        });
                    }
                }

                ProductSubCategories.Insert(0, new SelectListItem("Select Category", "0"));
                ViewData["ProductSubCategoryID"] = ProductSubCategories;
                Product productObj = (Product)await _productService.GetSingleAsync(id);                
                product.ProductImage = productObj.ProductImage; 
            }
            return View("ProductEdit", product);
        }
   
        [CryptoValueProvider]
        public async Task<ActionResult> ProductDelete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeWithBodyResult((int)HttpStatusCode.BadRequest, "Products Error");
            }
                     
            Product productObj = (Product)await _productService.GetSingleAsync(id.Value);

            if (productObj == null)
            {
                return new NotFoundViewResult("ProductsNotFound");
            }

            ProductViewModel product = new ProductViewModel(productObj.ID, productObj.ProductSubCategoryID, productObj.ProductCategoryID, productObj.Name, productObj.ReOrderLevel, productObj.TaxInclude, productObj.TaxRate, productObj.RowVersion, _cryptoParams)
            {
                CreatedDate = productObj.CreatedDate,
                IsDeleted = productObj.IsDeleted,
                BarCode =productObj.BarCode,
                ItemCode = productObj.ItemCode,
                ProductImage = productObj.ProductImage
            }; 
            return View(product);
        }

        [CryptoValueProvider]
        [HttpPost, ActionName("ProductDelete")]
        [ValidateAntiForgeryToken]
        public async Task<RedirectToActionResult> DeleteConfirmed(int id)
        { 
            await _productService.DeleteAsync(id);
            return RedirectToAction("ProductList");
        }

        [CryptoValueProvider]
        public async Task<ActionResult> ProductInventory(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeWithBodyResult((int)HttpStatusCode.BadRequest, "Products Error");
            } 
            Product productObj = (Product)await _productService.ProductInventoryAsync(id.Value);

            if (productObj == null)
            {
                return new NotFoundViewResult("ProductsNotFound");
            }

            ProductViewModel product = new ProductViewModel(productObj.ID, productObj.ProductSubCategoryID, productObj.ProductCategoryID, productObj.Name, productObj.ReOrderLevel, productObj.TaxInclude, 0, productObj.RowVersion, _cryptoParams)
            {
                CreatedDate = productObj.CreatedDate,
                IsDeleted = productObj.IsDeleted,
                BarCode = productObj.BarCode,
                ItemCode = productObj.ItemCode,
                ProductImage = productObj.ProductImage
            };
            foreach (Inventory item in productObj.Inventories)
            {
                product.Inventories.Add(new InventoryViewModel(item.ID, item.Code, item.ProductID, item.UnitTypeID, item.Quantity, item.BatchID, item.SellingPrice, item.PurchasePrice, item.ReservedQuantity, item.RowVersion, _cryptoParams) { UnitType = new UnitTypeViewModel(item.UnitType.ID, item.UnitType.Code, item.UnitType.Name, item.UnitType.IsBaseUnit, item.UnitType.RowVersion, _cryptoParams) });
            }

            List<UnitType> unitTypesObj = (List<UnitType>)await _unitTypeService.GetAllActiveUnitTypesAsync();
            SelectList unitTypes = new SelectList(unitTypesObj, "ID", "Name");

            ViewData["unitTypes"] = unitTypes;
            return View(product);
        }
         
        [CryptoValueProvider]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> InsertInventory(int id, [FromBody] Inventory inventory)
        {
            Thread.Sleep(2500);
            inventory.ProductID = id;
            Inventory inv = new Inventory("rr", id, inventory.UnitTypeID, inventory.Quantity, 0, inventory.SellingPrice, inventory.PurchasePrice, 0);
            inv.RowVersion = new byte[1];

            inventory.Batch = new Batch();  
            inventory.Batch.RowVersion = new byte[0];
            if (((int)await _inventoryService.AddInventoryAsync(inventory)) > 0)
            {
                return Ok("Successfully Added");
            }
            else
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "Internal Server Error" });
            } 
        }

        public Byte[] ConvertImageToByteArray(IFormFile ProductImage, int Width,int Height)
        {
            using var memoryStream = new MemoryStream();
            if (ProductImage != null)
            {
                try
                {
                     using (Image img = Image.FromStream(ProductImage.OpenReadStream(),false,true))
                    {
                        Bitmap newImage = new(Width, Height);
                        using (Graphics g = Graphics.FromImage(newImage))
                        {
                            g.DrawImage(img, 0, 0, Width, Height);
                        }
                        newImage.Save(memoryStream, ImageFormat.Jpeg);
                    }
                }
                catch (Exception ex)
                {

                    throw ex;
                }
               
                return memoryStream.ToArray();
            }
            else
            {
                using (Image img = Image.FromFile("wwwroot\\images\\NoImage.jpg"))
                {
                    Bitmap newImage = new(Width, Height);
                    using (Graphics g = Graphics.FromImage(newImage))
                    {
                        g.DrawImage(img, 0, 0, Width, Height);
                    }
                    newImage.Save(memoryStream, ImageFormat.Jpeg);
                }
                return memoryStream.ToArray();
            }
        }
    }
}
