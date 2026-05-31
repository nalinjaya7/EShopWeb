
using EShopModels;
using EShopModels.Common;
using EShopModels.Services;
using EShopWeb.Filters;

namespace EShopWeb.Common
{
    public interface IDefaultUsers
    {
        Task InvokeAsync();
    }

    public class DefaultUsers : IDefaultUsers
    {
        private readonly IEShopUserService _EShopUserService;
        public DefaultUsers(IEShopUserService EShopUserService)
        {
            _EShopUserService = EShopUserService;
        }

        public async Task InvokeAsync()
        {
            EShopUser userObj = (EShopUser)await _EShopUserService.GetUserNameByEmailAsync("Admin@Keels.com");
            if (userObj == null)
            {
                EShopUser user = new(0, "Nalinj", "Jagath", "Jayawardana", "Colombo 10", "Admin@Keels.com", true, Guid.NewGuid(), "123Pp[]", Roles.Admin)
                {
                    RowVersion = Array.Empty<byte>()
                };

                user.IsActive = true;
                EncryptDecrypt encrypt = new();
                user.ConfirmPassword = encrypt.Encryptor(user.Password);
                user.Password = encrypt.Encryptor(user.Password);  
                await _EShopUserService.AddUserAsync(user);
            }
        }
    }
}
