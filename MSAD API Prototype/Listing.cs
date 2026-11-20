


using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MSAD_API_Prototype
{

   
   


    public class Listing
    {
        [Key]
        public Guid ListingId { get; set; }

        [Required]
        public Guid SellerId { get; set; }

        [ForeignKey("SellerId")]
        public User? Seller { get; set; }

        [Required]
        [MaxLength(100)]
        public string Title { get; set; } = string.Empty;  

        [Required] 
        [MaxLength(50)]
        public string Category { get; set; } = string.Empty;

        [Required]
        [Column(TypeName = "decimal(10,2)")]
        public decimal Price { get; set; }

        
        [Required]
        public bool IsRentable { get; set; }


        [Required]
        public int StockQuantity { get; set; } = 1;


        public Guid? ShopId { get; set; }

        [ForeignKey("ShopId")]
        public Shop? Shop { get; set; }





    }
}
