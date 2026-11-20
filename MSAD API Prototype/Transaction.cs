using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MSAD_API_Prototype
{

    public enum TransactionState
    {
        Pending,    //payment in profress
        Paid,       //paid
        Completed,  //deal finished
        Cancelled,  //deal wala napadayon
    }


    public class Transaction
    {
        [Key]
        public Guid TransactionId { get; set; }

        [Required]
        public Guid ListingId { get; set; }

        [Required]
        public Guid BuyerId { get; set; }

        [Required]
        public Guid SellerId { get; set; }

        public string? PaymentMethod { get; set; }

        [Required]
        public TransactionState Status { get; set; } = TransactionState.Pending;


    }
}
