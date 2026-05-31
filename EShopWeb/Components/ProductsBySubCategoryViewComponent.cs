using EShopModels;
using EShopModels.Services;
using EShopWeb.Common;
using EShopWeb.Models;
using Microsoft.AspNetCore.Mvc;
using System.Text.RegularExpressions;

namespace EShopWeb.Components
{
    public class ProductsBySubCategoryViewComponent : ViewComponent
    {
        private readonly CryptoParamsProtector _cryptoParams;
        private readonly ILogger<ProductsBySubCategoryViewComponent> _logger;
        private readonly IProductSubCategoryService _subCategoryService;
        public ProductsBySubCategoryViewComponent(CryptoParamsProtector paramsProtector, IProductSubCategoryService productSubCategoryService,ILogger<ProductsBySubCategoryViewComponent> logger)
        {
            _cryptoParams = paramsProtector; 
            _logger = logger;
            _subCategoryService = productSubCategoryService;
        }

        public async Task<IViewComponentResult> InvokeAsync(int SubCategoryID, int pageSize, int PageIndex)
        {
            ProductSubCategoryViewModel model = new ProductSubCategoryViewModel(SubCategoryID, 0, "", new byte[0], _cryptoParams);
            Tuple<object, int> productSubCategory = (Tuple<object, int>)await _subCategoryService.GetSubCategoryByIDAsync(SubCategoryID, pageSize, PageIndex);
            model.Name = ((ProductSubCategory)productSubCategory.Item1).Name;
            model.Products = new List<ProductViewModel>();

                model.ProductCategory = new ProductCategoryViewModel(SubCategoryID, ((ProductSubCategory)productSubCategory.Item1).ProductCategory.Name, new byte[0], _cryptoParams);
            
 
            foreach (Product item in ((ProductSubCategory)productSubCategory.Item1).Products)
            {
                model.Products.Add(new ProductViewModel(item.ID, SubCategoryID, item.ProductCategoryID, item.Name, 0, false, 0, item.RowVersion, _cryptoParams)
                {
                    ProductImage = item.ProductImage,
                    IsDeleted = item.IsDeleted,
                    BarCode = item.BarCode,
                    ItemCode = item.ItemCode,
                    Inventories = item.Inventories.Select(i => new InventoryViewModel(i.ID, i.Code, i.ProductID, i.UnitTypeID, i.Quantity, i.BatchID, i.SellingPrice, i.PurchasePrice, i.ReservedQuantity, i.RowVersion, _cryptoParams)
                    {
                        UnitType = new UnitTypeViewModel(0, i.UnitType.Code, i.UnitType.Name, false, new byte[0], _cryptoParams)
                    }).ToList()
                });
            }

            return View(new ProductSubCategoryView() { SubCategoryModel = model, PageIndex = PageIndex, PageSize = pageSize, TotalRows = ((int)productSubCategory.Item2) });
        }      
    }
}
