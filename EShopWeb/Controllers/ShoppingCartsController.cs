using EShopModels;
using EShopModels.Common;
using EShopModels.Services;
using EShopWeb.Common;
using EShopWeb.Filters;
using EShopWeb.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Security.Claims;

namespace EShopWeb.Controllers
{
    [EShopAuthorize(nameof(Roles.User))]
    public class ShoppingCartsController : Controller
    {
        private readonly CryptoParamsProtector _cryptoParams;
        private readonly IShoppingCartItemService _shoppingCartItemService;
        private readonly IShoppingCartService _ShoppingCartService;

        public ShoppingCartsController(IShoppingCartService shoppingCartService, IShoppingCartItemService itemService, CryptoParamsProtector paramsProtector, IHttpContextAccessor httpContext)
        {
            _ShoppingCartService = shoppingCartService;
            _shoppingCartItemService = itemService;
            _cryptoParams = paramsProtector;
        }

        [HttpGet]
        public async Task<ActionResult> AddToCart()
        {
            await Task.CompletedTask;
            return PartialView();
        }

        [HttpPost]
        [CryptoValueProvider]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> PostAddToCart([FromBody] AddToCartModel addToCartModel, int id)
        {
            ShoppingCartItem cart = new ShoppingCartItem(0, 0, addToCartModel.UnitTypeID, 0, 0, addToCartModel.Quantity);
            cart.RowVersion = new byte[1];
            string result = "";

            if (ModelState.IsValid)
            {
                Claim? userIDClaim = HttpContext.User.Claims.Where(j => j.Type == "EShopUserID").FirstOrDefault();
                try
                {
                    if (((int)await _shoppingCartItemService.AddNewShoppingCartItemAsync(cart, id, Convert.ToInt32(userIDClaim?.Value))) > 0)
                    {
                        return StatusCode(200, "Successfully Added");
                    }
                    else
                    {
                        return StatusCode(500, "Internal Server Error");
                    }
                }
                catch (Exception)
                {
                    return StatusCode(500, "Internal Server Error");
                }
            }
            else
            {
                result = "";
                foreach (var item in ModelState.Values)
                {
                    if (item.Errors.Count > 0)
                    {
                        foreach (var error in item.Errors)
                        {
                            result += error.ErrorMessage;
                        }
                    }
                }
                return StatusCode(400, result);
            }
        }

        [HttpGet]
        public async Task<ActionResult> ShoppingCart()
        {
            Claim? userdata = HttpContext.User.Claims.Where(f => f.Type == "EShopUserID").FirstOrDefault();
            ShoppingCart shoppingCartObj = (ShoppingCart)await _ShoppingCartService.GetShoppingCartAsync(Convert.ToInt32(userdata?.Value));
            if (shoppingCartObj == null)
            {
                return View(new ShoppingCartViewModel(0, Convert.ToInt32(userdata?.Value), 0, 0, 0, _cryptoParams));
            }
            ShoppingCartViewModel shoppingCartView = new ShoppingCartViewModel(shoppingCartObj.ID, shoppingCartObj.UserID, shoppingCartObj.GrossAmount, shoppingCartObj.DiscountAmount, shoppingCartObj.TaxAmount, _cryptoParams)
            {
                IsDeleted = shoppingCartObj.IsDeleted,
                CreatedDate = shoppingCartObj.CreatedDate,
                ModifiedDate = shoppingCartObj.ModifiedDate
            };
            foreach (var item in shoppingCartObj.ShoppingCartItems)
            {
                shoppingCartView.Items.Add(new ShoppingCartItemViewModel(item.ID, item.ShoppingCartID, item.ProductID, item.UnitTypeID, item.UnitPrice, item.LineDiscount, item.Quantity, _cryptoParams)
                {
                    Product = new ProductViewModel(item.Product.ID, item.Product.ProductSubCategoryID, item.Product.ProductCategoryID, item.Product.Name, 0, false, 0, item.Product.RowVersion, _cryptoParams)
                    {
                        ProductImage = item.Product.ProductImage,
                        BarCode = item.Product.BarCode,
                        ItemCode = item.Product.ItemCode
                    },
                    UnitType = new UnitTypeViewModel(item.UnitType.ID, item.UnitType.Code, item.UnitType.Name, item.UnitType.IsBaseUnit, item.UnitType.RowVersion, _cryptoParams)
                });
            }
            ViewData["Title"] = "Shopping Cart";
            return View(shoppingCartView);
        }

        [CryptoValueProvider]
        public async Task<ActionResult> DeleteCartItem(int id)
        {
            try
            {
                if (((int)await _shoppingCartItemService.DeleteCartItemAsync(id)) > 0)
                {
                    return StatusCode(200, "Quantity Updated");
                }
                else
                {
                    return StatusCode(500, "Internal Server Error");
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Internal Server Error");
            }
        }

        [HttpPost]
        [CryptoValueProvider]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> UpdateQuantity([FromBody] ShoppingItemQtyUpdate shoppingItem, int id)
        {
            Claim? userdata = HttpContext.User.Claims.Where(f => f.Type == "EShopUserID").FirstOrDefault();
            ShoppingCartItem cartItem = new ShoppingCartItem(0, shoppingItem.ProductId, shoppingItem.UnitTypeID, 0, 0, shoppingItem.NewQuantity);
            cartItem.RowVersion = new byte[0];
            cartItem.ID = id;
            string result = "";
            try
            {
                int output = (int)await _shoppingCartItemService.UpdateQuantityAsync(cartItem, Convert.ToInt32(userdata?.Value));
                if (output > 0)
                {
                    result = "Quantity Updated";
                    return StatusCode(200, result);
                }
                else
                {
                    result = "Error On Update";
                    return StatusCode(500, result);
                }

            }
            catch (Exception ex)
            {
                if (ex is ArgumentException)
                {
                    result = ex.Message;
                }
                else
                {
                    result = "Internal Server Error";
                }
                return StatusCode(500, result);
            }
        }

        [CryptoValueProvider]
        public async Task<ActionResult> CheckOutForm()
        {
            Claim? userdata = HttpContext.User.Claims.Where(f => f.Type == "EShopUserID").FirstOrDefault();
            ShoppingCart shoppingCartObj = (ShoppingCart)await _ShoppingCartService.GetShoppingCartAsync(Convert.ToInt32(userdata?.Value));
            if (shoppingCartObj == null)
            {
                return View(new ShoppingCartViewModel(0, Convert.ToInt32(userdata?.Value), 0, 0, 0, _cryptoParams));
            }
            ShoppingCartViewModel shoppingCartView = new ShoppingCartViewModel(shoppingCartObj.ID, shoppingCartObj.UserID, shoppingCartObj.GrossAmount, shoppingCartObj.DiscountAmount, shoppingCartObj.TaxAmount, _cryptoParams)
            {
                IsDeleted = shoppingCartObj.IsDeleted,
                CreatedDate = shoppingCartObj.CreatedDate,
                ModifiedDate = shoppingCartObj.ModifiedDate
            };
            foreach (var item in shoppingCartObj.ShoppingCartItems)
            {
                shoppingCartView.Items.Add(new ShoppingCartItemViewModel(item.ID, item.ShoppingCartID, item.ProductID, item.UnitTypeID, item.UnitPrice, item.LineDiscount, item.Quantity, _cryptoParams)
                {
                    Product = new ProductViewModel(item.Product.ID, item.Product.ProductSubCategoryID, item.Product.ProductCategoryID, item.Product.Name, 0, false, 0, item.Product.RowVersion, _cryptoParams)
                    {
                        ProductImage = item.Product.ProductImage,
                        BarCode = item.Product.BarCode,
                        ItemCode = item.Product.ItemCode
                    },
                    UnitType = new UnitTypeViewModel(item.UnitType.ID, item.UnitType.Code, item.UnitType.Name, item.UnitType.IsBaseUnit, item.UnitType.RowVersion, _cryptoParams)
                });
            }
            return View(shoppingCartView);
        }

        [HttpPost]
        [CryptoValueProvider]
        public async Task<ActionResult> CheckOutCart(int id)
        { 
            if ((int)await _ShoppingCartService.CheckOutCartAsync(id) > 0) 
            {
                return Redirect("/Home/Index");
            }
            else
            { 
                return StatusCode(500, "Error on CheckedOut");
            }
        }
    }
}
