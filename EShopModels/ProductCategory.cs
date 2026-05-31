namespace EShopModels
{
    using EShopModels.Common;
    using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    public partial class ProductCategory : BaseEntity
    { 
        public ProductCategory(string name) : base()
        {
            this.Name = name;
            this.ProductSubCategories = new List<ProductSubCategory>();
        }

        [Required] 
        [StringLength(100)] 
        public string Name { get; set; }
        [ValidateNever]
        public virtual List<Product>? Products{ get; set; }
        [ValidateNever]
        public virtual List<ProductSubCategory> ProductSubCategories { get; set; }
    }
}
