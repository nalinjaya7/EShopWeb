using System.ComponentModel.DataAnnotations;

namespace EShopModels.Common
{
    public class LoginView
    {
        public LoginView(string userName, string password, bool rememberme)
        {
            this.UserName = userName;
            this.Password = password;
            this.RememberMe = rememberme;
        }

        [Required]
        [Display(Name = "User Name")] 
        public string UserName { get; set; }
        [Required]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; }
        [Display(Name = "Stay Signed In")]
        public bool RememberMe { get; set; }
        public string? ReturnUrl { get; set; }
    } 
}