using ShoelessJoeAPI.App.APIModels;
using ShoelessJoeAPI.App.APIModels.PostModels;
using ShoelessJoeAPI.Core.CoreModels;

namespace ShoelessJoeAPI.App.App_Code
{
    public static class APIMapper
    {
        #region Public Methods
        #region Activity
        public static ActivityViewModel MapActivity(CoreActivity coreActivity)
        {
            return new ActivityViewModel
            {
                ActivityId = coreActivity.ActivityId,
                CreatedAt = coreActivity.CreatedAt,
                UserId = coreActivity.UserId,
                RoleId = coreActivity.RoleId,
                Description = coreActivity.Description
            };
        }
        #endregion

        #region Roles
        public static CoreRole MapRole(RoleViewModel model)
        {
            return new CoreRole
            {
                RoleId = model.RoleId,
                RoleName = model.RoleName,
                Selected = model.Selected,
                IsActive = model.IsActive
            };
        }

        public static RoleViewModel MapRole(CoreRole coreRole)
        {
            return new RoleViewModel
            {
                RoleId = coreRole.RoleId,
                RoleName = coreRole.RoleName,
                Selected = coreRole.Selected,
                IsActive = coreRole.IsActive
            };
        }
        #endregion

        #region Users
        public static CoreUser MapUser(RegisterViewModel model)
        {
            return new CoreUser
            {
                Email = model.Email,
                FirstName = model.FirstName,
                LastName = model.LastName,
                Password = model.Password,
                PhoneNumber = model.PhoneNumber
            };
        }

        public static CoreUser MapUser(LoginViewModel model)
        {
            return new CoreUser
            {
                Email = model.Email,
                Password = model.Password
            };
        }

        public static CoreUser MapUser(ApiUser apiUser)
        {
            var coreUser = new CoreUser
            {
                UserId = apiUser.UserId,
                Email = apiUser.Email,
                FirstName = apiUser.FirstName,
                LastName = apiUser.LastName,
                Password = apiUser.Password,
                PhoneNumber = apiUser.PhoneNumber
            };

            if (apiUser.Roles is not null)
            {
                coreUser.Roles = [];

                for (int i = 0; i < apiUser.Roles.Count; i++)
                {
                    coreUser.Roles.Add(MapRole(apiUser.Roles[i]));
                }
            }

            return coreUser;
        }

        public static ApiUser MapUser(CoreUser coreUser)
        {
            return new ApiUser
            {
                UserId = coreUser.UserId,
                Email = coreUser.Email,
                FirstName = coreUser.FirstName,
                LastName = coreUser.LastName,
                Password = coreUser.Password,
                PhoneNumber = coreUser.PhoneNumber,
                Token = coreUser.Token,
                RefreshToken = coreUser.RefreshToken
            };
        }
        #endregion
        #endregion
    }
}
