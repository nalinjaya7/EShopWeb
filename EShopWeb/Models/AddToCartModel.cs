using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace EShopWeb.Models
{
    public class AddToCartModel
    {
         public AddToCartModel(int unitTypeID, decimal quantity,int inventoryID)
        {
            this.UnitTypeID = unitTypeID; 
            this.Quantity = quantity;
            this.InventoryID = inventoryID; 
        }
        public int InventoryID { get;set;}
        public int UnitTypeID { get; set; }
        public int ProductID { get; set; } 
        public decimal Quantity { get; set; }
        [ValidateNever]
        public ProductViewModel? ProductViewModel { get; set; } 
    }
}
