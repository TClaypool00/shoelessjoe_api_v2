using System.ComponentModel.DataAnnotations;

namespace ShoelessJoeAPI.DataAccess.DataModels
{
    /// <summary>
    /// Represents a refresh token used for authentication, containing details such as the token string, creation date, and relationship to the associated user.
    /// </summary>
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
