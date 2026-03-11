using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShoelessJoeAPI.DataAccess.DataModels
{
    /// <summary>
    /// Represents a user in the system, containing personal information, authentication details, and relationships to other entities such as activities, purchases, and roles.
    /// </summary>
    public class User
    {
        #region Public Properties
        [Key]
        public int UserId { get; set; }

        [Required]
        [MaxLength(255)]
        public string FirstName { get; set; }

        [Required]
        [MaxLength(255)]
        public string LastName { get; set; }


        [Required]
        [MaxLength(255)]
        public string Email { get; set; }

        [Required]
        [MaxLength(255)]
        public string Password { get; set; }

        [Required]
        [MaxLength(10)]
        public string PhoneNumber { get; set; }

        [Required]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public DateTime DateCreated { get; set; }

        [Required]
        public bool IsActive { get; set; }

        #region Lists
        public List<Activity> Activities { get; set; }
        public List<PasswordChangeRequest> PasswordChangeRequests { get; set; }
        public List<Purchase> Purchases { get; set; }
        public List<RefreshToken> RefreshTokens { get; set; }
        public List<ShoeCollection> ShoeCollections { get; set; }
        public List<UserRole> UserRoles { get; set; }
        public List<PurchaseMessage> PurchaseMessages { get; set; }
        #endregion

        #region Not Mapped
        [NotMapped]
        public List<Role> Roles { get; set; }

        [NotMapped]
        public List<string> RoleNames { get; set; }

        [NotMapped]
        public DateTime? LastUpdated { get; set; }
        #endregion
        #endregion
    }
}
