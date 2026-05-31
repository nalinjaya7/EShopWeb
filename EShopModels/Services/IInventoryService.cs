namespace EShopModels.Services
{
    public interface IInventoryService  
    {
        Task<object> AddInventoryAsync(Inventory inventory);
        Task<object> GetSingleAsync(string code);       
    }
}
