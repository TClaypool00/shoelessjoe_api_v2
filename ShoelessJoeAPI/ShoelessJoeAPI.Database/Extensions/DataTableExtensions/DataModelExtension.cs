using Microsoft.EntityFrameworkCore;
using ShoelessJoeAPI.DataAccess.DataModels;
using System.Linq.Expressions;

namespace ShoelessJoeAPI.DataAccess.Extensions.DataTableExtensions
{
    public static class DataModelExtension
    {
        #region Public Methods
        public static Task<bool> ModelExistsAsync(this DbSet<Model> models, string modelName, int manufacturerId)
        {
#pragma warning disable
            return models.AnyAsync(m => m.Name.ToLower().Trim() == modelName.ToLower() && m.ManufacturerId == manufacturerId);
#pragma warning enable
        }

        public static Task<bool> ModelExistsAsync(this DbSet<Model> models, string modelName, int manufacturerId, int id)
        {
            return models.AnyAsync(m => m.Name.ToLower().Trim() == modelName.ToLower() && m.ManufacturerId == manufacturerId && m.ModelId == id);
        }

        public static Task<bool> ModelExistsAsync(this DbSet<Model> models, int id)
        {
            return models.AnyAsync(m => m.ModelId == id);
        }

        public static Task<string> GetModelNameById(this DbSet<Model> models, int id)
        {
            return models.Where(m => m.ModelId == id).Select(m => m.Name).FirstOrDefaultAsync();
        }

        public static Task<DateTime> GetDateCreatedAsync(this DbSet<Model> models, int id)
        {
            return models.Where(m => m.ModelId == id).Select(m => m.DateCreated).FirstOrDefaultAsync();
        }
        #region Expressions
        public static Expression<Func<Model, Model>> GetExpression()
        {
            return m => new Model
            {
                ModelId = m.ModelId,
                Name = m.Name,
                IsActive = m.IsActive,
                DateCreated = m.DateCreated,
                Manufacturer = new Manufacturer
                {
                    ManufacturerId = m.Manufacturer.ManufacturerId,
                    ManufacturerName = m.Manufacturer.ManufacturerName,
                }
            };
        }
        #endregion
        #endregion
    }
}
