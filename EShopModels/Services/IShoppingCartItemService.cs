using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EShopModels.Services
{
    public interface IShoppingCartItemService 
    {
        Task<object> AddNewShoppingCartItemAsync(ShoppingCartItem cartItem,int InventoryID,int UserID); 
        Task<object> DeleteCartItemAsync(int id);
        Task<object> UpdateQuantityAsync(ShoppingCartItem cartItem, int UserID);
    }
}
