using EShopModels.Repository;
using EShopModels.Services;

namespace EShopServices.Services
{
    public class ShoppingCartService : IShoppingCartService
    {
        private readonly IShoppingCartRepository _shoppingCartRepository;

        public ShoppingCartService(IShoppingCartRepository shoppingCartRepository) : base()
        {
            _shoppingCartRepository = shoppingCartRepository;
        }

        public async Task<object> CheckOutCartAsync(int id)
        {
            return await _shoppingCartRepository.CheckOutCartAsync(id);
        }

        public async Task<object> GetShoppingCartAsync(int userID)
        {
            return await _shoppingCartRepository.GetShoppingCartAsync(userID);
        } 
    }
}
