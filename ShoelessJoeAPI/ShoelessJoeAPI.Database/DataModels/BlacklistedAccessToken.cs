using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShoelessJoeAPI.DataAccess.DataModels
{
    public class BlacklistedAccessToken
    {
        [Key]
        public int BlacklistedAccessTokenId { get; set; }

        [Required]
        [MaxLength(5000)]
        public string AccessToken { get; set; }

        [Required]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public DateTime DateBlacklisted { get; set; }
    }
}
