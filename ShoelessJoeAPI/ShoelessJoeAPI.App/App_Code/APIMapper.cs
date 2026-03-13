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

        #region Foot Options
        public static CoreFootOption MapFootOption(FootOptionViewModel model)
        {
            return new CoreFootOption
            {
                FootOptionId = model.FootOptionId,
                Name = model.Name,
                DateCreated = model.DateCreated,
                IsActive = model.IsActive,
                Message = model.Message,
            };
        }

        public static FootOptionViewModel MapFootOption(CoreFootOption model)
        {
            return new FootOptionViewModel
            {
                FootOptionId = model.FootOptionId,
                Name = model.Name,
                DateCreated = model.DateCreated,
                IsActive = model.IsActive,
                Message = model.Message,
            };
        }
        #endregion

        #region Manufacturers
        public static CoreManufacturer MapManufacturer(ManufacturerViewModel model)
        {
            return new CoreManufacturer
            {
                ManufacturerId = model.ManufacturerId,
                ManufacturerName = model.ManufacturerName,
                IsActive = model.IsActive,
                DateCreated = model.DateCreated,
                Message = model.Message,
            };
        }

        public static ManufacturerViewModel MapManufacturer(CoreManufacturer model)
        {
            return new ManufacturerViewModel
            {
                ManufacturerId = model.ManufacturerId,
                ManufacturerName = model.ManufacturerName,
                IsActive = model.IsActive,
                DateCreated = model.DateCreated,
                Message = model.Message,
            };
        }
        #endregion

        #region Models
        public static CoreModel MapModel(ModelViewModel model)
        {
            return new CoreModel
            {
                ModelId = model.ModelId,
                Name = model.Name,
                IsActive = model.IsActive,
                DateCreated = model.DateCreated,
                Message = model.Message,
                Manufacturer = new CoreManufacturer
                {
                    ManufacturerId = model.ManufacturerId,
                },
                ManufacturerDropdownItems = model.ManufacturerDropdownItems
            };
        }

        public static ModelViewModel MapModel(CoreModel model)
        {
            return new ModelViewModel
            {
                ModelId = model.ModelId,
                Name = model.Name,
                IsActive = model.IsActive,
                DateCreated = model.DateCreated,
                Message = model.Message,
                ManufacturerId = model.Manufacturer.ManufacturerId,
                ManufacturerName = model.Manufacturer.ManufacturerName,
                ManufacturerDropdownItems = model.ManufacturerDropdownItems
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
                IsActive = model.IsActive,
                DateCreated = model.DateCreated,
                Message = model.Message,
            };
        }

        public static RoleViewModel MapRole(CoreRole coreRole)
        {
            return new RoleViewModel
            {
                RoleId = coreRole.RoleId,
                RoleName = coreRole.RoleName,
                Selected = coreRole.Selected,
                IsActive = coreRole.IsActive,
                Message = coreRole.Message,
                DateCreated= coreRole.DateCreated,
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
                PhoneNumber = model.PhoneNumber,
                DateCreated = model.DateCreated,
                Message = model.Message,
                IsActive = model.IsActive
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

        public static CoreUser MapUser(UserViewModel apiUser)
        {
            var coreUser = new CoreUser
            {
                UserId = apiUser.UserId,
                Email = apiUser.Email,
                FirstName = apiUser.FirstName,
                LastName = apiUser.LastName,
                Password = apiUser.Password,
                PhoneNumber = apiUser.PhoneNumber,
                DateCreated = apiUser.DateCreated,
                IsActive = apiUser.IsActive,
                Message = apiUser.Message,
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

        public static UserViewModel MapUser(CoreUser coreUser)
        {
            return new UserViewModel
            {
                UserId = coreUser.UserId,
                Email = coreUser.Email,
                FirstName = coreUser.FirstName,
                LastName = coreUser.LastName,
                Password = coreUser.Password,
                PhoneNumber = coreUser.PhoneNumber,
                Token = coreUser.Token,
                RefreshToken = coreUser.RefreshToken,
                DateCreated = coreUser.DateCreated,
                IsActive = coreUser.IsActive,
                Message = coreUser.Message,
            };
        }
        #endregion
        #endregion
    }
}
