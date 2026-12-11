 
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace EShopWeb.Common
{
    public class ForgotPassword
    { 
        public ForgotPassword(string email)
        { 
            this.Email = email; 
            this.IsEmailValidated = false; 
        }
        [Required]
        private int ID { get; set; }
        [Required]
        [Display(Name = "Email")]
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; }
        public Boolean IsEmailValidated { get; set; } 
    } 
}