using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShoelessJoeAPI.DataAccess.DataModels
{
    public class Role
    {
        [Key]
        public int RoleId { get; set; }

        [Required]
        [MaxLength(255)]
        public string RoleName { get; set; }

        [NotMapped]
        public bool Selected { get; set; }

        public List<UserRole> UserRoles { get; set; }
    }
}
