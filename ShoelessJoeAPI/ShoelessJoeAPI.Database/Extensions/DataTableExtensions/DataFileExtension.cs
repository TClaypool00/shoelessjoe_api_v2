using Microsoft.EntityFrameworkCore;
using ShoelessJoeAPI.DataAccess.DataModels;
using System.Linq.Expressions;

namespace ShoelessJoeAPI.DataAccess.Extensions.DataTableExtensions
{
    public static class DataFileExtension
    {
        #region Public Methods
        #region Extensions
        public static Task<bool> FileExistsAsync(this DbSet<DataModels.File> files, int fileId)
        {
            return files.AnyAsync(f => f.FileId == fileId);
        }

        public static Task<bool> FileExistsAsync(this DbSet<DataModels.File> files, int fileId, int userId)
        {
            return files.AnyAsync(f => f.FileId == fileId && (f.ShoeCollection.UserId == userId || f.PurchaseMessage.SenderId == userId || f.PurchaseMessage.Purchase.BuyerId == userId));
        }

        public static Task<bool> PrimaryPictureExists(this DbSet<DataModels.File> files, int shoeCollectionId)
        {
            return files.AnyAsync(f => f.ShoeCollectionId == shoeCollectionId && f.IsPrimaryPhoto);
        }

        public static Task<bool> PrimaryPictureExists(this DbSet<DataModels.File> files, int shoeCollectionId, int fileId)
        {
            return files.AnyAsync(f => f.ShoeCollectionId == shoeCollectionId && f.IsPrimaryPhoto && f.FileId != fileId);
        }

        public static Task<DateTime> GetDateCreatedAsync(this DbSet<DataModels.File> files, int fileId)
        {
            return files.Where(f => f.FileId == fileId).Select(f => f.DateCreated).FirstOrDefaultAsync();
        }
        #endregion

        public static string NewFileName(string fileName)
        {
            string extension = fileName[fileName.LastIndexOf('.')..];
            string baseName = fileName[..fileName.LastIndexOf('.')];

            return $"{baseName}_{Guid.NewGuid()}{extension}";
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

        public static Expression<Func<DataModels.File, DataModels.File>> GetFullFile()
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
                PurchaseMessage = f.PurchaseMessage != null ? new PurchaseMessage
                {
                    PurchaseMessageId = f.PurchaseMessage.PurchaseMessageId,
                    DateCreated = f.PurchaseMessage.DateCreated,
                    IsActive = f.PurchaseMessage.IsActive,
                    PurchaseId = f.PurchaseMessage.Purchase.PurchaseId,
                } : null,
                ShoeCollection = f.ShoeCollection != null ? new ShoeCollection
                {
                    ShoeCollectionId = f.ShoeCollection.ShoeCollectionId,
                    DateCreated = f.ShoeCollection.DateCreated,
                    IsActive = f.ShoeCollection.IsActive,
                    UserId = f.ShoeCollection.UserId,
                } : null
            };
        }
        #endregion
        #endregion
    }
}
