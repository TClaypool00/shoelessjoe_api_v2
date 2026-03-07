using ShoelessJoeAPI.Core.CoreModels.Interfaces;

namespace ShoelessJoeAPI.Core.CoreModels
{
    /// <summary>
    /// CoreUserRole is the junction table between CoreUser and CoreRole. It is used to assign roles to users and to determine which users have which roles.
    /// </summary>
    public class CoreUserRole : ICoreMessage
    {
        #region Public Properties
        public int UserRoleId { get; set; }
        public int UserId { get; set; }
        public CoreUser User { get; set; }

        public int RoleId { get; set; }
        public CoreRole Role { get; set; }
        public string Message { get; set; }

        public bool IsActive { get; set; }
        public DateTime DateCreated { get; set; }
        #endregion
    }
}
