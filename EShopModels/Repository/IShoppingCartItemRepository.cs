namespace EShopModels.Repository
{
    public interface IShoppingCartItemRepository  
    {
        Task<object> AddNewShoppingCartItemAsync(ShoppingCartItem cartItem,int InventoryID, int UserID); 
        Task<object> DeleteCartItemAsync(int id);
        Task<object> UpdateCartItemQtyAsync(ShoppingCartItem cartItem,int UserID);
    }
}
