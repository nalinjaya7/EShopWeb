using EShopModels;
using EShopModels.Repository;
using EShopModels.Services;

namespace EShopServices.Services
{
    public class UnitTypeService : IUnitTypeService
    {
        private readonly IUnitTypeRepository _unitTypeRepository;
        public UnitTypeService(IUnitTypeRepository unitTypeRepository) 
        {
            _unitTypeRepository = unitTypeRepository;
        }

        public async Task<object> DeleteAsync(int id)
        {
            return await _unitTypeRepository.DeleteAsync(id);
        }

        public async Task<object> GetAllActiveUnitTypesAsync()
        {
           return await _unitTypeRepository.GetAllActiveUnitTypesAsync();
        }

        public async Task<object> GetAllAsync()
        {
           return await _unitTypeRepository.GetAllAsync();
        }

        public async Task<object> GetSingleAsync(int id)
        {
            return await _unitTypeRepository.GetSingleAsync(id);
        }

        public async Task<object> InsertUnitTypeAsync(UnitType unitType)
        {
            return await _unitTypeRepository.InsertUnitTypeAsync(unitType);
        }
          
        public async Task<object> UpdateUnitTypeAsync(UnitType unitType)
        {
            return await _unitTypeRepository.UpdateUnitTypeAsync(unitType);
        }
    } 
}
