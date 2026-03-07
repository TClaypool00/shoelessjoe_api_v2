using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShoelessJoeAPI.DataAccess.DataModels
{
    /// <summary>
    /// Represents a password change request made by a user, containing a unique token for verification, the date of the request, and the associated user information. This entity is used to manage and track password reset processes within the system.
    /// </summary>
    public class PasswordChangeRequest
    {
        #region Public Properties
        [Key]
        public int PasswordChangeRequestId { get; set; }

        [Required]
        [MaxLength(255)]
        public string Token { get; set; }

        [Required]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public DateTime DateCreated { get; set; }

        [Required]
        public int UserId { get; set; }
        public User User { get; set; }

        public DateTime? DateCompleted { get; set; }
        #endregion
    }
}
