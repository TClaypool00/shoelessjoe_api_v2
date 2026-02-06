using Microsoft.EntityFrameworkCore;
using ShoelessJoeAPI.DataAccess.DataModels;

namespace ShoelessJoeAPI.DataAccess.Extensions.DataTableExtensions
{
    public static class DataRoleExtension
    {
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
    }
}
