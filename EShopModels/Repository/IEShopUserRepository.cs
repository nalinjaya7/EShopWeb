
namespace EShopModels.Repository
{
    public interface IEShopUserRepository
    {
        Task<object?> ValidateUserAsync(EShopModels.EShopUser EShopUser);
        Task<object> GetUserNameByEmailAsync(string Email);
        Task<object> GetAllUsersAsync();
        Task<object> GetSingleAsync(int id);
        Task<object> AddUserAsync(EShopUser user);
        Task<object> DeleteAsync(int id);
        Task<object> ActivateAsync(int id);
        Task<object> IsUserNameAvailableAsync(string userName);
        Task<object> IsEmailAvailableAsync(string email);
        Task<object> ChangeAdminUserAsync(EShopUser userObj);
        Task<object> UpdatePasswordResetCodeAsync(string email, int number);
        Task<object> ValidatePasswordResetAsync(string code, string email);
        Task<object> ChangePasswordAsync(int id, string oldPassword, string password, string confirmPassword);
        EShopUser GetUser(int id);
    }
}
