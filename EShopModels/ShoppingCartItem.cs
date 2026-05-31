using EShopModels.Common;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace EShopModels
{
    public partial class ShoppingCartItem : BaseEntity
    {
        public ShoppingCartItem(int shoppingCartID, int productID,int unitTypeID, decimal unitPrice, decimal lineDiscount, decimal quantity) : base()
        { 
            ShoppingCartID = shoppingCartID;
            ProductID = productID;
            UnitTypeID = unitTypeID;
            UnitPrice = unitPrice;
            LineDiscount = lineDiscount;
            Quantity = quantity;
            ShoppingCart = new ShoppingCart(0, 0, 0, 0);
            Product = new Product(0, 0,"", 0, false, 0);
            UnitType = new UnitType("", "", false);
            Batch = new Batch();
        }

        [Required]
        public int ShoppingCartID { get; set; }
        [Required]
        public int UnitTypeID { get; set; }
        [Required]
        public int ProductID { get; set; }
        [Required]
        public int BatchID { get; set; }
        [Required]
        public decimal UnitPrice { get; set; }
        [Required]
        public decimal LineDiscount { get; set; }
        [Required]
        [Range(minimum:1,maximum:1000000,ErrorMessage="Invalid Quantity")]
        public decimal Quantity { get; set; }
        [Required]
        public ShoppingCart ShoppingCart { get; set; }
        [Required]
        public Product Product { get; set; }
        [ValidateNever]
        public UnitType UnitType { get; set; }
        [ValidateNever]
        public Batch Batch { get; set; }
    }
}
