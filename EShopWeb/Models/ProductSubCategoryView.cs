namespace EShopWeb.Models
{
    public class ProductSubCategoryView
    {
        public ProductSubCategoryViewModel SubCategoryModel { get; set; }
        public int TotalRows { get; set; }
        public int PageSize {  get; set; }
        public int PageIndex { get; set; } 
        public bool HasPreviousPage => PageIndex > 0;

        public bool HasNextPage => PageIndex < ((TotalRows-1)/ PageSize);

        public decimal Pages =>  Math.Ceiling(Convert.ToDecimal((TotalRows-1)/ PageSize));
    }
}
