using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ShoelessJoeAPI.DataAccess.DataModels;
using System.Linq.Expressions;

namespace ShoelessJoeAPI.DataAccess.Extensions.DataTableExtensions
{
    /// <summary>
    /// Extension methods for the Manufacturer data table. Includes methods for checking if a manufacturer exists by name or id, and for retrieving the name and date created of a manufacturer by id.
    /// </summary>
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

        public static Task<List<SelectListItem>> GetManufacturerDropDown(this DbSet<Manufacturer> manufacturers)
        {
            return manufacturers
                .Where(a => a.IsActive == true)
                .Select(GetMultiExpression())
                .ToListAsync();
        }

        #region Expressions
        public static Expression<Func<Manufacturer, SelectListItem>> GetMultiExpression()
        {
            return m => new SelectListItem
            {
                Value = m.ManufacturerId.ToString(),
                Text = m.ManufacturerName,
            };
        }
        #endregion
        #endregion
    }
}