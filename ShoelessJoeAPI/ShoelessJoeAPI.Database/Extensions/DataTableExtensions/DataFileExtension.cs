using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using ShoelessJoeAPI.Core.CoreModels;
using ShoelessJoeAPI.DataAccess.CustomExceptions;
using ShoelessJoeAPI.DataAccess.DataModels;
using ShoelessJoeAPI.DataAccess.Extensions.TableExtensionsMessages;
using System.Linq.Expressions;

namespace ShoelessJoeAPI.DataAccess.Extensions.DataTableExtensions
{
    /// <summary>
    /// Extension methods for the File data table. Includes methods for checking if a file exists by id, and for retrieving the date created of a file by id.
    /// </summary>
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

        public static async Task<List<string>> UpdateFileAsync(bool isAdmin, int userId, ShoelessJoeDbContext context, CoreFile entity, DataModels.File dataFile, string notFoundMessage, IConfiguration configuration)
        {
            await EnsureFileExistsAsync(isAdmin, userId, context, entity.FileId, notFoundMessage);

            var changes = new List<string>();

            UpdateUploadedFile(dataFile, entity, configuration, changes);
            UpdateDescription(dataFile, entity, configuration, changes);
            UpdateActiveState(dataFile, entity, configuration, changes);

            bool shoeCollectionChanged = dataFile.ShoeCollectionId != entity.ShoeCollection?.ShoeCollectionId;

            if (shoeCollectionChanged)
            {
                await EnsureShoeCollectionExistsAsync(isAdmin, userId, context, entity.ShoeCollection.ShoeCollectionId, configuration);
            }

            if (dataFile.IsPrimaryPhoto != entity.IsPrimaryPhoto)
            {
                await ValidatePrimaryPhotoChangeAsync(context, entity, dataFile, shoeCollectionChanged, configuration);

                changes.Add(configuration.CreateActvityMessage(nameof(dataFile.IsPrimaryPhoto), dataFile.IsPrimaryPhoto, entity.IsPrimaryPhoto));
                dataFile.IsPrimaryPhoto = entity.IsPrimaryPhoto;
            }

            if (shoeCollectionChanged)
            {
                changes.Add(configuration.CreateActvityMessage(nameof(dataFile.ShoeCollection), dataFile.ShoeCollectionId, entity.ShoeCollection.ShoeCollectionId));
                dataFile.ShoeCollectionId = entity.ShoeCollection.ShoeCollectionId;
            }

            if (dataFile.PurchaseMessageId != entity.PurchaseMessage?.PurchaseMessageId)
            {
                await UpdatePurchaseMessageAsync(isAdmin, userId, context, entity, dataFile, configuration, changes);
            }

            return changes;
        }

        private static async Task EnsureFileExistsAsync(bool isAdmin, int userId, ShoelessJoeDbContext context, int fileId, string notFoundMessage)
        {
            bool fileExists = isAdmin
                ? await context.Files.FileExistsAsync(fileId)
                : await context.Files.FileExistsAsync(fileId, userId);

            if (!fileExists)
            {
                throw new ShoelessJoeNotFound(notFoundMessage);
            }
        }

        private static async Task EnsureShoeCollectionExistsAsync(bool isAdmin, int userId, ShoelessJoeDbContext context, int shoeCollectionId, IConfiguration configuration)
        {
            bool shoeCollectionExists = isAdmin
                ? await context.ShoeCollections.ShoeCollectionExistsAsync(shoeCollectionId)
                : await context.ShoeCollections.ShoeCollectionExistsAsync(shoeCollectionId, userId);

            if (!shoeCollectionExists)
            {
                throw new ShoelessJoeNotFound(configuration.GetShoeCollectionNotFoundMessage());
            }
        }

        private static void UpdateUploadedFile(DataModels.File dataFile, CoreFile entity, IConfiguration configuration, List<string> changes)
        {
            if (entity.FileData is null)
            {
                return;
            }

            if (dataFile.FileName != entity.FileName)
            {
                string oldFileName = dataFile.FileName;
                dataFile.FileName = NewFileName(entity.FileName);
                changes.Add(configuration.CreateActvityMessage(nameof(dataFile.FileName), oldFileName, entity.FileName));
            }

            dataFile.FileData = entity.FileData;

            dataFile.FileSize = UpdateFloatValue(dataFile.FileSize, entity.FileSize, nameof(dataFile.FileSize), configuration, changes);
            dataFile.ContentType = UpdateTextValue(dataFile.ContentType, entity.ContentType, nameof(dataFile.ContentType), configuration, changes);
            dataFile.Width = UpdateFloatValue(dataFile.Width, entity.Width, nameof(dataFile.Width), configuration, changes);
            dataFile.Height = UpdateFloatValue(dataFile.Height, entity.Height, nameof(dataFile.Height), configuration, changes);
        }

        private static void UpdateDescription(DataModels.File dataFile, CoreFile entity, IConfiguration configuration, List<string> changes)
        {
            dataFile.Description = UpdateTextValue(dataFile.Description, entity.Description, nameof(dataFile.Description), configuration, changes);
        }

        private static void UpdateActiveState(DataModels.File dataFile, CoreFile entity, IConfiguration configuration, List<string> changes)
        {
            if (dataFile.IsActive != entity.IsActive)
            {
                changes.Add(configuration.CreateActvityMessage(nameof(dataFile.IsActive), dataFile.IsActive, entity.IsActive));
                dataFile.IsActive = entity.IsActive;
            }
        }

        private static string UpdateTextValue(string currentValue, string newValue, string propertyName, IConfiguration configuration, List<string> changes)
        {
            if (currentValue != newValue)
            {
                changes.Add(configuration.CreateActvityMessage(propertyName, currentValue, newValue));
                return newValue;
            }

            return currentValue;
        }

        private static double UpdateFloatValue(double currentValue, double newValue, string propertyName, IConfiguration configuration, List<string> changes)
        {
            if (Math.Abs(currentValue - newValue) > double.Epsilon)
            {
                changes.Add(configuration.CreateActvityMessage(propertyName, currentValue, newValue));
                return newValue;
            }

            return currentValue;
        }

        private static async Task ValidatePrimaryPhotoChangeAsync(ShoelessJoeDbContext context, CoreFile entity, DataModels.File dataFile, bool shoeCollectionChanged, IConfiguration configuration)
        {
            if (entity.IsPrimaryPhoto)
            {
                await ValidatePrimaryPhotoSetAsync(context, entity, dataFile, shoeCollectionChanged, configuration);
                return;
            }

            if (!await context.Files.PrimaryPictureExists(entity.ShoeCollection.ShoeCollectionId, entity.FileId))
            {
                throw new ApplicationException(configuration.GetPrimaryPictureNeededMessage());
            }

            await ValidatePreviousCollectionPrimaryPhotoAsync(context, dataFile, entity.FileId, shoeCollectionChanged, configuration);
        }

        private static async Task ValidatePrimaryPhotoSetAsync(ShoelessJoeDbContext context, CoreFile entity, DataModels.File dataFile, bool shoeCollectionChanged, IConfiguration configuration)
        {
            if (entity.ShoeCollection is null)
            {
                throw new ApplicationException(configuration.GetPrimaryPictureNeededMessage());
            }

            if (await context.Files.PrimaryPictureExists(entity.ShoeCollection.ShoeCollectionId) || await HasPreviousCollectionPrimaryPhotoAsync(context, dataFile, entity.FileId, shoeCollectionChanged))
            {
                throw new ApplicationException(configuration.GetOnlyOnePrimaryPictureMessage());
            }
        }

        private static async Task ValidatePreviousCollectionPrimaryPhotoAsync(ShoelessJoeDbContext context, DataModels.File dataFile, int fileId, bool shoeCollectionChanged, IConfiguration configuration)
        {
            if (await HasPreviousCollectionPrimaryPhotoAsync(context, dataFile, fileId, shoeCollectionChanged))
            {
                throw new ApplicationException(configuration.GetOnlyOnePrimaryPictureMessage());
            }
        }

        private static async Task<bool> HasPreviousCollectionPrimaryPhotoAsync(ShoelessJoeDbContext context, DataModels.File dataFile, int fileId, bool shoeCollectionChanged)
        {
            return shoeCollectionChanged && dataFile.ShoeCollectionId.HasValue && !await context.Files.PrimaryPictureExists(dataFile.ShoeCollectionId.Value, fileId);
        }

        private static async Task UpdatePurchaseMessageAsync(bool isAdmin, int userId, ShoelessJoeDbContext context, CoreFile entity, DataModels.File dataFile, IConfiguration configuration, List<string> changes)
        {
            int purchaseMessageId = entity.PurchaseMessage.PurchaseMessageId;
            bool purchaseMessageExists = isAdmin
                ? await context.PurchaseMessages.PurchaseMessageExistsAsync(purchaseMessageId)
                : await context.PurchaseMessages.PurchaseMessageExistsAsync(purchaseMessageId, userId);

            if (!purchaseMessageExists)
            {
                throw new ShoelessJoeNotFound(configuration.GetPurchaseMessageNotFoundMessage());
            }

            changes.Add(configuration.CreateActvityMessage(nameof(dataFile.PurchaseMessage), dataFile.PurchaseMessageId, purchaseMessageId));
            dataFile.PurchaseMessageId = purchaseMessageId;
        }

        #region Expressions
        public static Expression<Func<DataModels.File, DataModels.File>> GetMultiExpression()
        {
            return f => new DataModels.File
            {
                FileId = f.FileId,
                FileName = f.FileName,
                DateCreated = f.DateCreated,
                ShoeCollectionId = f.ShoeCollectionId,
                PurchaseMessageId = f.PurchaseMessageId,
                IsActive = f.IsActive,
                IsPrimaryPhoto = f.IsPrimaryPhoto,
                ImageURL = $"files/{f.FileId}/image"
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
                ContentType = f.ContentType,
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
