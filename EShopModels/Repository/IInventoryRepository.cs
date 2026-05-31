namespace EShopModels.Repository
{
    public interface IInventoryRepository  
    {
        Task<object> AddInventoryAsync(Inventory inventory);
        Task<object> GetSingleAsync(string code);
    }
}
