using Microsoft.EntityFrameworkCore;
using ShoelessJoeAPI.DataAccess.DataModels;
using System.Linq.Expressions;

namespace ShoelessJoeAPI.DataAccess.Extensions.DataTableExtensions
{
    public static class DataFileExtension
    {
        #region Public Methods
        public static Task<bool> FileExistsAsync(this DbSet<DataModels.File> files, int fileId)
        {
            return files.AnyAsync(f => f.FileId == fileId);
        }

        #region Expressions
        public static Expression<Func<DataModels.File, DataModels.File>> GetMultiExpression()
        {
            return f => new DataModels.File
            {
                FileId = f.FileId,
                FileData = f.FileData,
                FileName = f.FileName,
                DateCreated = f.DateCreated,
                Description = f.Description,
                IsActive = f.IsActive,
                IsPrimaryPhoto = f.IsPrimaryPhoto,
            };
        }
        #endregion
        #endregion
    }
}
