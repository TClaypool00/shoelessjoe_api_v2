using System.ComponentModel.DataAnnotations;

namespace ShoelessJoeAPI.DataAccess.DataModels
{
    public class PasswordChangeRequest
    {
        [Key]
        public int PasswordChangeRequestId { get; set; }

        [Required]
        [MaxLength(255)]
        public string Token { get; set; }

        [Required]
        public DateTime DateCreated { get; set; }

        [Required]
        public int UserId { get; set; }
        public User User { get; set; }

        public DateTime? DateCompleted { get; set; }
    }
}
