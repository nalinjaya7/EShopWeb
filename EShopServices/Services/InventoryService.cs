using EShopModels;
using EShopModels.Repository;
using EShopModels.Services;

namespace EShopServices.Services
{
    public class InventoryService : IInventoryService
    {
        private readonly IInventoryRepository _inventoryRepository;

        public InventoryService(IInventoryRepository inventoryRepository) 
        {
            _inventoryRepository = inventoryRepository;
        }

        public async Task<object> AddInventoryAsync(Inventory inventory)
        {
            return await _inventoryRepository.AddInventoryAsync(inventory);
        }

        public async Task<object> GetSingleAsync(string code)
        {
            return await _inventoryRepository.GetSingleAsync(code);
        }
    
    } 
}
