using Microsoft.EntityFrameworkCore;
using ShoelessJoeAPI.DataAccess.DataModels;
using System.Linq.Expressions;

namespace ShoelessJoeAPI.DataAccess.Extensions.DataTableExtensions
{
    /// <summary>
    /// Extension methods for the UserRole table including expressions and any commonly used queries.
    /// </summary>
    public static class DataUserRoleExtension
    {
        #region Public Methods
        public static Task<bool> UserIsAdminAsync(this DbSet<UserRole> userRoles, int id)
        {
            return userRoles.AnyAsync(x => x.UserId == id && x.RoleId == 1);
        }

        public static Task<bool> UserRoleExistsAsync(this DbSet<UserRole> userRoles, int userId, int roleId)
        {
            return userRoles.AnyAsync(x => x.UserId == userId && x.RoleId == roleId);
        }

        public static Task<bool> UserRoleExistsAsync(this DbSet<UserRole> userRoles, int userId, int roleId, int userRoleId)
        {
            return userRoles.AnyAsync(x => x.UserId == userId && x.RoleId == roleId && x.UserRoleId != userRoleId);
        }

        public static Task<bool> UserRoleExistsAsync(this DbSet<UserRole> userRoles, int id)
        {
            return userRoles.AnyAsync(x => x.UserRoleId == id);
        }

        #region Expressions
        public static Expression<Func<UserRole, UserRole>> GetFullExpression()
        {
            return x => new UserRole
            {
                UserRoleId = x.UserRoleId,
                DateCreated = x.DateCreated,
                IsActive = x.IsActive,
                User = new User
                {
                    UserId = x.User.UserId,
                    FirstName = x.User.FirstName,
                    LastName = x.User.LastName
                },
                Role = new Role
                {
                    RoleId = x.Role.RoleId,
                    RoleName = x.Role.RoleName
                },
            };
        }
        #endregion
        #endregion
    }
}
