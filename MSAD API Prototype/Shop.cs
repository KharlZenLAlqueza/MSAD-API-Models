using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MSAD_API_Prototype
{
    public enum ShopState { 
    
        Pending,    //required admin approval
        Approved,   //admin approved
    
    }


    public class Shop
    {
        [Key]
        public Guid ShopId { get; set; }

        [Required]
        public Guid OwnerId { get; set; }

        [ForeignKey("OwnerId")]
        public User? Owner { get; set; }

        [Required]
        [MaxLength(100)]
        public string ShopName { get; set; } = string.Empty;

        [Required]
        public ShopState Status { get; set; } = ShopState.Pending;

        public ICollection<Listing> Inventory { get; set; } =new List<Listing>();

    }
}
