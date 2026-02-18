using System.ComponentModel.DataAnnotations;

namespace ShoelessJoeAPI.DataAccess.DataModels
{
    public class RefreshToken
    {
        #region Public Properties
        [Key]
        public int RefreshTokenId { get; set; }

        [Required]
        [MaxLength(255)]
        public string Token { get; set; }

        [Required]
        public DateTime DateCreated { get; set; }

        [Required]
        public int UserId { get; set; }
        public User User { get; set; }
        #endregion
    }
}
