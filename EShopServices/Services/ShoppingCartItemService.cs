using EShopModels;
using EShopModels.Repository;
using EShopModels.Services;

namespace EShopServices.Services 
{
    public class ShoppingCartItemService :IShoppingCartItemService
    {
        private readonly IShoppingCartItemRepository _shoppingCartItemRepository;

        public ShoppingCartItemService(IShoppingCartItemRepository shoppingCartItemRepository) 
        {
            _shoppingCartItemRepository = shoppingCartItemRepository;
        }

        public async Task<object> AddNewShoppingCartItemAsync(ShoppingCartItem cartItem,int InventoryID,int UserID)
        {
             return await _shoppingCartItemRepository.AddNewShoppingCartItemAsync(cartItem, InventoryID, UserID);            
        }         

        public async Task<object> DeleteCartItemAsync(int id)
        {
           return await _shoppingCartItemRepository.DeleteCartItemAsync(id);
        }

        public async Task<object> UpdateQuantityAsync(ShoppingCartItem cartItem,int UserID)
        {
            return await _shoppingCartItemRepository.UpdateCartItemQtyAsync(cartItem,UserID);
        }
    }
}
