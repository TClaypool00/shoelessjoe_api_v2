using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShoelessJoeAPI.DataAccess.DataModels
{
    /// <summary>
    /// Represents a role that can be assigned to users in the system, containing details such as role name, active status, and relationships to user roles and activities.
    /// </summary>
    public class Role
    {
        #region Public Properties
        [Key]
        public int RoleId { get; set; }

        [Required]
        [MaxLength(255)]
        public string RoleName { get; set; }

        [Required]
        public bool IsActive { get; set; }

        [Required]
        public DateTime DateCreated { get; set; }

        #region Not Mapped
        [NotMapped]
        public bool Selected { get; set; }
        #endregion

        #region Lists
        public List<UserRole> UserRoles { get; set; }
        public List<Activity> Activities { get; set; }
        #endregion
        #endregion
    }
}
