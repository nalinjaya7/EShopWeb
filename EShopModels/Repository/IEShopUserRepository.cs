
namespace EShopModels.Repository
{
    public interface IEShopUserRepository  
    { 
        Task<object> ValidateUserAsync(EShopModels.EShopUser EShopUser);      
        Task<object> GetUserNameByEmailAsync(string Email); 
        Task<object> GetAllUsersAsync();
        Task<object> GetSingleAsync(int id); 
        Task<object> AddUserAsync(EShopUser user);
        Task<object> DeleteAsync(int id);
        Task<object> ActivateAsync(int id);
        Task<object> IsUserNameAvailableAsync(string userName);
        Task<object> IsEmailAvailableAsync(string email);
    }
}
