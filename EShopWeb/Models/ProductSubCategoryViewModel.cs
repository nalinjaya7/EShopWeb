using EShopWeb.Common;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EShopWeb.Models
{
    public class ProductSubCategoryViewModel
    {
        private readonly CryptoParamsProtector _protector;
        public ProductSubCategoryViewModel(int iD, int productCategoryID, string name,byte[] rowVersion, CryptoParamsProtector cryptoParamsProtector)
        {
            this.ID = iD;
            this.ProductCategoryID = productCategoryID;
            this.Name = name;           
            this.RowVersion = rowVersion;
            this.CreatedDate = DateTime.Now;
            this.ModifiedDate = DateTime.Now;
            this.IsDeleted = false;
            _protector = cryptoParamsProtector;
        }

        [Required]
        private int ID { get; set; }
        [Required]
        public int ProductCategoryID { get; set; }
        [Required]
        [Display(Name = "Sub Category Name")]
        [StringLength(100)]
        public string Name { get; set; }
        [NotMapped]
        public string EnID
        {
            get
            {
                Dictionary<string, string> keyValuePairs = new()
                {
                    { "ID", ID.ToString() }
                };
                return this._protector.EncryptParamDictionary(keyValuePairs);
            }
        }
        [Required]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:d}")]
        public DateTime CreatedDate { get; set; }
        [Required]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:d}")]
        public DateTime ModifiedDate { get; set; }
        [Required]
        public bool IsDeleted { get; set; }
        [Timestamp]
        public byte[] RowVersion { get; set; }
        [ValidateNever]
        public virtual ProductCategoryViewModel? ProductCategory { get; set; }
        [ValidateNever]
        public virtual List<ProductViewModel>? Products { get; set; }
        [Display(Name = "Category Name")]
        public string ProductCategoryName
        {
            get
            {
                if(ProductCategory == null)
                {
                    return string.Empty;
                }
                else
                {
                    return ProductCategory.Name;
                }
            }
        }
    }
}
