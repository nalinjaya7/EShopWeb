using EShopModels.Common;

namespace EShopModels
{
    public partial class ShoppingCart : BaseEntity
    { 
        public ShoppingCart(int userID, decimal grossAmount, decimal discountAmount, decimal taxAmount) : base()
        { 
            UserID = userID;
            GrossAmount = grossAmount;
            DiscountAmount = discountAmount;
            TaxAmount = taxAmount;
            ShoppingCartItems = new List<ShoppingCartItem>();
        } 

        public int UserID { get; set; }
        public decimal GrossAmount { get;set; }
        public decimal DiscountAmount { get; set; }
        public decimal TaxAmount { get; set; }
        public ShoppingCartStatus ShoppingCartStatus { get; set; }
        public EShopUser? User { get; set; }
        public List<ShoppingCartItem> ShoppingCartItems { get; set; }
 
    }     
}
