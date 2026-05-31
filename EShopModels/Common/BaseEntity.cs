using System.ComponentModel.DataAnnotations;

namespace EShopModels.Common
{
    public abstract class BaseEntity
    {
        public BaseEntity()
        {
            this.RowVersion = new byte[0];
            this.CreatedDate = DateTime.Now;
            this.ModifiedDate = DateTime.Now;
            this.IsDeleted = false;
        }

        [Required]
        public int ID { get; set; }
 
        [Required]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:d}")]
        public DateTime CreatedDate { get; set; }
        [Required]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:d}")]
        public DateTime ModifiedDate { get; set; }
        [Required]
        public bool IsDeleted { get; set; } 
        [Timestamp]
        public byte[] RowVersion { get; set; } 
    }
}
