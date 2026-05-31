namespace EShopModels
{
    using EShopModels.Common;
    using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations; 

    public partial class Product : BaseEntity
    { 
        public Product(int productSubCategoryID, int productCategoryID,string name,int reOrderLevel,bool taxInclude,decimal taxRate) : base()
        {
            this.ProductSubCategoryID = productSubCategoryID;
            this.ProductCategoryID = productCategoryID;
            this.Name = name; 
            this.ReOrderLevel = reOrderLevel; 
            this.TaxInclude = taxInclude;
            this.TaxRate = taxRate;  
            this.Inventories = new List<Inventory>();
        }
        

        [Required]
        public int ProductSubCategoryID { get; set; }
        [Required] 
        public int ProductCategoryID { get; set; }
        [Required] 
        [StringLength(200)] 
        public string Name { get; set; }          
        [StringLength(20)] 
        public string? BarCode { get; set; }        
        [StringLength(20)] 
        public string? ItemCode { get; set; }
        [Required]
        public int ReOrderLevel { get; set; } 
        [Required]
        public bool TaxInclude { get; set; }
        [Required]
        public decimal TaxRate { get; set; }
        [MaxLength(4000)] 
        public byte[]? ProductImage { get; set; }
        [ValidateNever]
        public virtual ProductSubCategory? ProductSubCategory { get; set; }
        [ValidateNever]         
        public virtual ProductCategory? ProductCategory { get; set; }
        [ValidateNever]
        public virtual List<Inventory> Inventories { get; set; } 
    }
}
