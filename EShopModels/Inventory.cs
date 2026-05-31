namespace EShopModels
{
    using EShopModels.Common;
    using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
    using System;
    using System.ComponentModel.DataAnnotations;

    public partial class Inventory : BaseEntity
    { 
        public Inventory(string code, int productID, int unitTypeID, decimal quantity, int batchID, decimal sellingPrice, decimal purchasePrice, decimal reservedQuantity) : base()
        {
            this.Code = code;
            this.ProductID = productID;
            this.UnitTypeID = unitTypeID;
            this.Quantity = quantity;
            this.BatchID = batchID;
            this.SellingPrice = sellingPrice;
            this.PurchasePrice = purchasePrice;
            this.ReservedQuantity = reservedQuantity;
        }

        [Required]
        [StringLength(15)]
        public string Code { get; set; }
        [Required(ErrorMessage = "{0} is required")]
        public int ProductID { get; set; }
        [Required(ErrorMessage = "{0} is required")]
        [Range(1, int.MaxValue, ErrorMessage = "UnitType Not Selected")]
        public int UnitTypeID { get; set; }
        [Required]
        public decimal Quantity { get; set; }
        [Required]
        public int BatchID { get; set; }
        [Required]
        public decimal SellingPrice { get; set; }
        [Required]
        public decimal PurchasePrice { get; set; }
        [Required]
        public decimal ReservedQuantity { get; set; }
        [ValidateNever]
        public virtual Product? Product { get; set; }
        [ValidateNever]
        public virtual UnitType? UnitType { get; set; }
        [ValidateNever]
        public virtual Batch? Batch { get; set; }
      
    }
}
