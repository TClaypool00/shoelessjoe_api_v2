using Microsoft.EntityFrameworkCore;
using ShoelessJoeAPI.DataAccess.DataModels;

namespace ShoelessJoeAPI.DataAccess.Extensions.DataTableExtensions
{
    /// <summary>
    /// Extension methods for the Role table including expressions and any commonly used queries.
    /// </summary>
    public static class DataRoleExtension
    {
        #region Public Methods
        public static Task<bool> RoleExistsAsync(this DbSet<Role> roles, int id)
        {
            return roles.AnyAsync(r => r.RoleId == id);
        }

        public static Task<bool> RoleExistsAsync(this DbSet<Role> roles, string name)
        {
            return RoleExistsAsync(roles, name, null);
        }

        public static Task<bool> RoleExistsAsync(this DbSet<Role> roles, string name, int? id)
        {
            if (id.HasValue)
            {
                return roles.AnyAsync(r => r.RoleName.ToLower().Trim() == name && r.RoleId != id.Value);
            }
            else
            {
                return roles.AnyAsync(r => r.RoleName.ToLower().Trim() == name);
            }
        }

        public static Task<string> GetRoleNameByIdAsync(this DbSet<Role> roles, int id)
        {
            return roles.Where(r => r.RoleId == id).Select(r => r.RoleName).FirstOrDefaultAsync();
        }

        public static Task<DateTime> GetDateCreatedAsync(this DbSet<Role> roles, int id)
        {
            return roles.Where(r => r.RoleId == id).Select(r => r.DateCreated).FirstOrDefaultAsync();
        }

        #region Expressions
        public static Task<List<Role>> GetRolesByUserId(this DbSet<Role> roles, int userId)
        {
            return roles
                .Select(r => new Role
                {
                    RoleId = r.RoleId,
                    RoleName = r.RoleName,
                    Selected = r.UserRoles.Any(ur => ur.UserId == userId)
                })
                .ToListAsync();
        }
        #endregion
        #endregion
    }
}
