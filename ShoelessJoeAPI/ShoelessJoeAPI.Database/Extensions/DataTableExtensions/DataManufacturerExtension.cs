using Microsoft.EntityFrameworkCore;
using ShoelessJoeAPI.DataAccess.DataModels;

namespace ShoelessJoeAPI.DataAccess.Extensions.DataTableExtensions
{
    public static class DataManufacturerExtension
    {
        #region Public Methods
        public static Task<bool> ManufacturerExistsAsync(this DbSet<Manufacturer> manufacturers, string name)
        {
#pragma warning disable
            return manufacturers.AnyAsync(m => m.ManufacturerName.ToLower().Trim() == name.ToLower());
#pragma warning enable
        }

        public static Task<bool> ManufacturerExistsAsync(this DbSet<Manufacturer> manufacturers, string name, int id)
        {
            return manufacturers.AnyAsync(m => m.ManufacturerName.ToLower().Trim() == name.ToLower() && m.ManufacturerId != id);
        }

        public static Task<bool> ManufacturerExistsAsync(this DbSet<Manufacturer> manufacturers, int id)
        {
            return manufacturers.AnyAsync(m => m.ManufacturerId == id);
        }

        public static Task<string> GetManufacturerNameById(this DbSet<Manufacturer> manufacturers, int id)
        {
            return manufacturers
                .Where(m => m.ManufacturerId == id)
                .Select(m => m.ManufacturerName)
                .FirstOrDefaultAsync();
        }

        public static Task<DateTime> GetDateCreatedAsync(this DbSet<Manufacturer> manufacturers, int id)
        {
            return manufacturers
                .Where(m => m.ManufacturerId == id)
                .Select(m => m.DateCreated)
                .FirstOrDefaultAsync();
        }
        #endregion
    }
}