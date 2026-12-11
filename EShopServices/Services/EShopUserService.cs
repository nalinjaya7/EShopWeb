using EShopModels;
using EShopModels.Repository;
using EShopModels.Services;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace EShopServices.Services
{
    public class EShopUserService : IEShopUserService
    {
        private readonly IEShopUserRepository _EShopUserRepository;
        public EShopUserService(IEShopUserRepository eShopUserRepository)
        {
            _EShopUserRepository = eShopUserRepository;
        }

        public async Task<object?> ValidateUserAsync(EShopUser EShopUser)
        {
            return await _EShopUserRepository.ValidateUserAsync(EShopUser);
        }

        public async Task<object> GetUserNameByEmailAsync(string Email)
        {
            return await _EShopUserRepository.GetUserNameByEmailAsync(Email);
        }

        public async Task<object> GetAllUsersAsync()
        {
            return await _EShopUserRepository.GetAllUsersAsync();
        }

        public virtual async Task<object> GetSingleAsync(int id)
        {
            return await _EShopUserRepository.GetSingleAsync(id);
        }

        public async Task<object> AddUserAsync(EShopUser user)
        {
            return await _EShopUserRepository.AddUserAsync(user);
        }

        public async Task<object> DeleteAsync(int id)
        {
            return await _EShopUserRepository.DeleteAsync(id);
        }

        public async Task<object> ActivateAsync(int id)
        {
            return await _EShopUserRepository.ActivateAsync(id);
        }

        public async Task<object> IsUserNameAvailableAsync(string userName)
        {
            return await _EShopUserRepository.IsUserNameAvailableAsync(userName);
        }

        public async Task<object> IsEmailAvailableAsync(string email)
        {
            return await _EShopUserRepository.IsEmailAvailableAsync(email);
        }

        public async Task<object> ChangeAdminUserAsync(EShopUser userObj)
        {
            return await _EShopUserRepository.ChangeAdminUserAsync(userObj);
        }

        public async Task<object> UpdatePasswordResetCodeAsync(string email, int number)
        {
            return await _EShopUserRepository.UpdatePasswordResetCodeAsync(email, number);
        }

        public async Task<object> ValidatePasswordResetAsync(string code, string email)
        {
            return await _EShopUserRepository.ValidatePasswordResetAsync(code, email);
        }

        public async Task<object> ChangePasswordAsync(int id, string oldPassword, string password, string confirmPassword)
        {
            return await _EShopUserRepository.ChangePasswordAsync(id, oldPassword, password, confirmPassword);
        }

        public EShopUser GetUser(int id)
        {
            return _EShopUserRepository.GetUser(id);
        }
    }
}
