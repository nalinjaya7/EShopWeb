using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace EShopWeb.Areas.Admin.Models
{
    public class ProductsReportModel
    {
        public ProductsReportModel(int productSubCategoryID,int productID,DateTime fromDate, DateTime toDate)
        {
            this.FromDate = fromDate;
            this.ToDate = toDate;
            this.ProductID = productID;
            this.ProductSubCategoryID = productSubCategoryID;
        }

        [DisplayName("From Date")]
        [Required]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:d}")]
        public DateTime FromDate { get; set; }
        [DisplayName("To Date")]
        [Required]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:d}")]
        public DateTime ToDate { get; set; }
        [DisplayName("Product")]
        [Required]
        public int ProductID { get; set; }
        [DisplayName("Category")]
        [Required]
        public int ProductSubCategoryID { get; set; }
    }
}
