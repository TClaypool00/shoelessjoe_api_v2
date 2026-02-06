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
        #region Activities
        public static Activity MapActivity(int? userId, int? role, List<string> items)
        {
            var dataActivity = new Activity
            {
                UserId = userId,
                RoleId = role
            };

            if (items is not null)
            {
                dataActivity.DescriptionItems = [];

                for (int i = 0; i < items.Count; i++)
                {
                    dataActivity.DescriptionItems.Add(new DescriptionItem
                    {
                        Description = items[i]
                    });
                }
            }

            return dataActivity;
        }

        public static CoreActivity MapActivity(Activity activity)
        {
            if (activity is null)
            {
                return null;
            }
            return new CoreActivity
            {
                ActivityId = activity.ActivityId,
                CreatedAt = activity.CreatedAt,
                UserId = activity.UserId,
                RoleId = activity.RoleId,
                Description = activity.Description,
            };
        }
        #endregion

        #region Roles
        public static Role MapRole(CoreRole role)
        {
            if (role is null)
            {
                return null;
            }

            return new Role
            {
                RoleId = role.RoleId,
                RoleName = role.RoleName,
                Selected = role.Selected,
                IsActive = role.IsActive
            };
        }

        public static CoreRole MapRole(Role role)
        {
            if (role is null)
            {
                return null;
            }

            return new CoreRole
            {
                RoleId = role.RoleId,
                RoleName = role.RoleName,
                Selected = role.Selected,
                IsActive = role.IsActive
            };
        }
        #endregion

        #region Users
        public static User MapUser(CoreUser user)
        {
            if (user is null)
            {
                return null;
            }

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
            if (user is null)
            {
                return null;
            }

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
