
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EShopWeb.Common
{
    public class ChangePassword
    {
        private readonly CryptoParamsProtector _protector; 
        public ChangePassword(int iD,string password, string confirmPassword, CryptoParamsProtector cryptoParamsProtector)
        { 
            this.Password = password;
            this.ConfirmPassword = confirmPassword;
            this.ID = iD;
            this._protector = cryptoParamsProtector;
        }
        [Required]
        private int ID { get; set; }         
        [Required]
        [Display(Name = "New Password")]
        [DataType(DataType.Password)]
        [Remote("ChangeToStrongPassword", "EShopUsers")]
        public string Password { get; set; }
        [Required]
        [Display(Name = "Confirm New Password")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
        public string ConfirmPassword { get; set; }
        [NotMapped]
        public string EnID
        {
            get
            {
                Dictionary<string, string> ParaDictionary = new();
                ParaDictionary.Add("ID", this.ID.ToString());
                return _protector.EncryptParamDictionary(ParaDictionary);
            }
        }
    } 
}