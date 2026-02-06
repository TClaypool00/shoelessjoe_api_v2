using Microsoft.EntityFrameworkCore;
using ShoelessJoeAPI.DataAccess.DataModels;

namespace ShoelessJoeAPI.DataAccess.Extensions.DataTableExtensions
{
    public static class DataRoleExtension
    {
        #region Public Methods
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
        #endregion
    }
}
