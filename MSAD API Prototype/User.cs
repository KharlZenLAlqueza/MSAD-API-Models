using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;



namespace MSAD_API_Prototype
{


    public enum UserRole
    {
        Student,       // default role for regular users
        StoreOwner,   // can manage listings and rentals
        Admin         // has full access to the system
    }


    public class User
    {
        [Key]

        public Guid UserId { get; set; }

        [Required]
        [MaxLength(255)]
        public string Email { get; set; } = string.Empty;

        [Required]
        public UserRole Role { get; set; } = UserRole.Student;

        public string? GcashQrURL;

        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        public bool IsEmailVerified { get; set; } = false;

        [MaxLength(128)]
        public string? VerificationToken { get; set; }

        public DateTime? VerificationTokenExpiresAt { get; set; }

        public Shop? Shop { get; set; }


    }
}
