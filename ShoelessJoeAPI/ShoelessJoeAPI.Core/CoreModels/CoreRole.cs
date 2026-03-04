using ShoelessJoeAPI.Core.CoreModels.Interfaces;

namespace ShoelessJoeAPI.Core.CoreModels
{
    public class CoreRole : ICoreMessage
    {
        #region Private Fields
        private string _roleName;
        #endregion

        #region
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
