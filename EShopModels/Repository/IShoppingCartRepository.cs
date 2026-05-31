namespace EShopModels.Repository
{
    public interface IShoppingCartRepository  
    {
        Task<object> CheckOutCartAsync(int id);
        Task<object> GetShoppingCartAsync(int userID);
    }
}
