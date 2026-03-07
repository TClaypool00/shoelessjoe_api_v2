using System.ComponentModel.DataAnnotations;

namespace ShoelessJoeAPI.DataAccess.DataModels
{
    /// <summary>
    /// Represents the many-to-many relationship between Users and Roles. A User can have multiple Roles, and a Role can be assigned to multiple Users.
    /// </summary>
    public class UserRole
    {
        #region Public Properties
        [Key]
        public int UserRoleId { get; set; }

        [Required]
        public int UserId { get; set; }
        public User User { get; set; }

        [Required]
        public int RoleId { get; set; }
        public Role Role { get; set; }

        [Required]
        public bool IsActive { get; set; }

        [Required]
        public DateTime DateCreated { get; set; }
        #endregion
    }
}
