using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MSAD_API_Prototype
{

    public enum RentalState
    {
        Requested, // renter requests item
        Approved,  // lender accepts request
        Active,    // item and deposit exchanged
        Returned,  // item returned, deposit refunded
        Completed  // both parties confirm completion
    }

    public class Rental
    {
        [Key]
        public Guid RentalId { get; set; }

        [Required]
        public Guid TransactionId { get; set; }

        [ForeignKey("TransactionId")]
        public Transaction? Transaction { get; set; }

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime DueDate { get; set; }

        [Required]
        public RentalState Status { get; set; } = RentalState.Requested; 

        [Required]
        [Column(TypeName = "decimal(10,2)")]
        public decimal DepositAmount { get; set; }



    }
}
