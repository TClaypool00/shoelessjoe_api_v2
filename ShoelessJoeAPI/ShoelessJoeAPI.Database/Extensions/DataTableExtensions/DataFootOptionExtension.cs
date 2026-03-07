using Microsoft.EntityFrameworkCore;
using ShoelessJoeAPI.DataAccess.DataModels;

namespace ShoelessJoeAPI.DataAccess.Extensions.DataTableExtensions
{
    /// <summary>
    /// Extension methods for the FootOption data table. Includes methods for checking if a foot option exists by name or id, and for retrieving the name and date created of a foot option by id.
    /// </summary>
    public static class DataFootOptionExtension
    {
        #region Public Methods
        public static Task<bool> FootOptionExistsAsync(this DbSet<FootOption> footOptions, string name)
        {
#pragma warning disable
            return footOptions.AnyAsync(f => f.Name.ToLower().Trim() == name.ToLower());
#pragma warning enable
        }

        public static Task<bool> FootOptionExistsAsync(this DbSet<FootOption> footOptions, string name, int id)
        {
            return footOptions.AnyAsync(f => f.Name.ToLower().Trim() == name.ToLower() && f.FootOptionId != id);
        }

        public static Task<bool> FootOptionExistsAsync(this DbSet<FootOption> footOptions, int id)
        {
            return footOptions.AnyAsync(f => f.FootOptionId == id);
        }

        public static Task<string> GetNameByFootOptionId(this DbSet<FootOption> footOptions, int id)
        {
            return footOptions.Where(f => f.FootOptionId == id).Select(f => f.Name).FirstOrDefaultAsync();
        }

        public static Task<DateTime> GetDateCreatedAsync(this DbSet<FootOption> footOptions, int id)
        {
            return footOptions.Where(f => f.FootOptionId == id).Select(f => f.DateCreated).FirstOrDefaultAsync();
        }
        #endregion
    }
}
