using ShoelessJoeAPI.Core.CoreModels;
using ShoelessJoeAPI.DataAccess.DataModels;

namespace ShoelessJoeAPI.DataAccess
{
    /// <summary>
    /// Maps database entities to core models and vice versa.
    /// Database mapping first -> core mapping second.
    /// </summary>
    public static class Mapper
    {
        #region Roles
        public static Role MapRole(CoreRole role)
        {
            return new Role
            {
                RoleId = role.RoleId,
                RoleName = role.RoleName,
                Selected = role.Selected
            };
        }

        public static CoreRole MapRole(Role role)
        {
            return new CoreRole
            {
                RoleId = role.RoleId,
                RoleName = role.RoleName,
                Selected = role.Selected
            };
        }
        #endregion

        #region Users
        public static User MapUser(CoreUser user)
        {
            var dataUser = new User
            {
                UserId = user.UserId,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                Password = user.Password,
                PhoneNumber = user.PhoneNumber,
            };

            if (user.Roles is not null)
            {
                dataUser.Roles = [];

                for (int i = 0; i < user.Roles.Count; i++)
                {
                    dataUser.Roles.Add(MapRole(user.Roles[i]));
                }
            }

            return dataUser;
        }

        public static CoreUser MapUser(User user)
        {
            var coreUser = new CoreUser
            {
                UserId = user.UserId,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                Password = user.Password,
                PhoneNumber = user.PhoneNumber
            };

            if (user.Roles is not null)
            {
                coreUser.Roles = [];
                for (int i = 0; i < user.Roles.Count; i++)
                {
                    coreUser.Roles.Add(MapRole(user.Roles[i]));
                }
            }

            return coreUser;
        }
        #endregion
    }
}
