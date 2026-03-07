using ShoelessJoeAPI.Core.CoreModels.Interfaces;

namespace ShoelessJoeAPI.Core.CoreModels
{
    /// <summary>
    /// CoreRole represents a role that can be assigned to users. It contains properties for the role's name, whether it is active, the date it was created, and navigation properties for the user roles and activities associated with the role.
    /// </summary>
    public class CoreRole : ICoreMessage
    {
        #region Private Fields
        private string _roleName;
        #endregion

        #region
        /// <summary>
        /// RoleId is the primary key for the CoreRole table. It is an integer that is auto-incremented by the database. It is used to uniquely identify each role in the database and to establish relationships with other tables, such as the CoreUserRole table.
        /// </summary>
        public int RoleId { get; set; }
        public string RoleName
        {
            get
            {
                if (string.IsNullOrEmpty(_roleName))
                {
                    return string.Empty;
                }

                return _roleName.Trim();
            }
            set
            {
                _roleName = value;
            }
        }

        public bool IsActive { get; set; }

        public bool Selected { get; set; }
        public string Message { get; set; }

        public DateTime DateCreated { get; set; }

        public List<CoreUserRole> UserRoles { get; set; }
        public List<CoreActivity> Activities { get; set; }
        #endregion
    }
}
