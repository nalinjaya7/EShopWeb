
namespace EShopModels.Repository
{
    public interface IUnitTypeRepository 
    { 
        Task<object> InsertUnitTypeAsync(UnitType unitType);
        Task<object> UpdateUnitTypeAsync(UnitType unitType);
        Task<object> GetAllAsync();
        Task<object> GetSingleAsync(int id);
        Task<object> DeleteAsync(int id);
        Task<object> GetAllActiveUnitTypesAsync();
    }
}
