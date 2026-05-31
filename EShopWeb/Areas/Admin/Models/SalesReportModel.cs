using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace EShopWeb.Areas.Admin.Models
{
    public class SalesReportModel
    {
        public SalesReportModel(DateTime fromDate, DateTime toDate,int userID)
        { 
            this.FromDate = fromDate;
            this.ToDate = toDate;
            this.UserID = userID; 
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
        [DisplayName("User")]
        [Required]
        public int UserID { get; set; }
       
    }
}