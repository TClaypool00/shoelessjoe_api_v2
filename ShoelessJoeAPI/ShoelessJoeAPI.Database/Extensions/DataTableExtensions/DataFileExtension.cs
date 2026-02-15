using ShoelessJoeAPI.DataAccess.DataModels;
using System.Linq.Expressions;

namespace ShoelessJoeAPI.DataAccess.Extensions.DataTableExtensions
{
    public static class DataFileExtension
    {
        #region Public Methods
        #region Expressoins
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
