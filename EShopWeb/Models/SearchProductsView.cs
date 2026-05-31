namespace EShopWeb.Models
{
    public class SearchProductsView
    {
        public List<ProductViewModel> Products { get; set; }
        public string SearchText {  get; set; }
        public int TotalRows { get; set; }
        public int PageSize { get; set; }
        public int PageIndex { get; set; }
        public bool HasPreviousPage => PageIndex > 0;

        public bool HasNextPage => PageIndex < ((TotalRows - 1) / PageSize);

        public decimal Pages => Math.Ceiling(Convert.ToDecimal((TotalRows - 1) / PageSize));
    }
}
