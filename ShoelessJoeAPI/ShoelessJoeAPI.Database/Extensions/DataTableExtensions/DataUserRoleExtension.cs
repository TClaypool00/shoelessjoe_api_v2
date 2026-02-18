using Microsoft.EntityFrameworkCore;
using ShoelessJoeAPI.DataAccess.DataModels;
using System.Data;

namespace ShoelessJoeAPI.DataAccess.Extensions.DataTableExtensions
{
    public static class DataUserRoleExtension
    {
        #region Public Methods
        public static Task<bool> UserIsAdminAsync(this DbSet<UserRole> userRoles, int id)
        {
            return userRoles.AnyAsync(x => x.UserId == id && x.RoleId == 1);
        }
        #endregion
    }
}
