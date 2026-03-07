using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using ShoelessJoeAPI.Core.CoreModels;
using ShoelessJoeAPI.DataAccess.CustomExceptions;
using ShoelessJoeAPI.DataAccess.DataModels;
using ShoelessJoeAPI.DataAccess.Extensions.TableExtensionsMessages;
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

        public static async Task<List<string>> UpdateFileAsync(bool isAdmin, int userId, ShoelessJoeDbContext context, CoreFile entity, DataModels.File dataFile, string notFoundMessage, IConfiguration configuration)
        {
            bool fileExists;

            if (isAdmin)
            {
                fileExists = await context.Files.FileExistsAsync(entity.FileId);
            }
            else
            {
                fileExists = await context.Files.FileExistsAsync(entity.FileId, userId);
            }

            if (!fileExists)
            {
                throw new ShoelessJoeNotFound(notFoundMessage);
            }

            var changes = new List<string>();

            if (dataFile.FileName != entity.FileName)
            {
                string oldFileName = dataFile.FileName;
                dataFile.FileName = DataFileExtension.NewFileName(entity.FileName);
                changes.Add(configuration.CreateActvityMessage(nameof(dataFile.FileName), oldFileName, entity.FileName));
            }

            if (dataFile.Description != entity.Description)
            {
                changes.Add(configuration.CreateActvityMessage(nameof(dataFile.Description), dataFile.Description, entity.Description));
                dataFile.Description = entity.Description;
            }

            if (dataFile.FileData != entity.FileData)
            {
                //BSA Rule: Don't log file data changes because the data is too large and not human readable
                dataFile.FileData = entity.FileData;
            }

            if (dataFile.IsActive != entity.IsActive)
            {
                changes.Add(configuration.CreateActvityMessage(nameof(dataFile.IsActive), dataFile.IsActive, entity.IsActive));
                dataFile.IsActive = entity.IsActive;
            }

            bool shoeCollectionChanged = dataFile.ShoeCollectionId != entity.ShoeCollection.ShoeCollectionId;

            if (shoeCollectionChanged)
            {
                bool shoeCollectionExists;

                if (isAdmin)
                {
                    shoeCollectionExists = await context.ShoeCollections.ShoeCollectionExistsAsync(entity.ShoeCollection.ShoeCollectionId);
                }
                else
                {
                    shoeCollectionExists = await context.ShoeCollections.ShoeCollectionExistsAsync(entity.ShoeCollection.ShoeCollectionId, userId);
                }

                if (!shoeCollectionExists)
                {
                    throw new ShoelessJoeNotFound(configuration.GetShoeCollectionNotFoundMessage());
                }
            }

            if (dataFile.IsPrimaryPhoto != entity.IsPrimaryPhoto)
            {
                if (entity.IsPrimaryPhoto)
                {
                    if (entity.ShoeCollection is null)
                    {
                        //TODO: Put hard coded string in configuration
                        throw new ApplicationException("A file cannot be set as the primary photo if it is not associated with a shoe collection.");
                    }

                    if (await context.Files.PrimaryPictureExists(entity.ShoeCollection.ShoeCollectionId))
                    {
                        //TODO: Put hard coded string in configuration
                        throw new ApplicationException("A shoe collection cannot have more than one primary photo.");
                    }

                    if (shoeCollectionChanged && dataFile.ShoeCollectionId.HasValue && !await context.Files.PrimaryPictureExists(dataFile.ShoeCollectionId.Value, entity.FileId))
                    {
                        //TODO: Put hard coded string in configuration
                        throw new ApplicationException("A shoe collection cannot have more than one primary photo.");
                    }
                }

                if (!entity.IsPrimaryPhoto)
                {
                    if (!await context.Files.PrimaryPictureExists(entity.ShoeCollection.ShoeCollectionId, entity.FileId))
                    {
                        throw new ApplicationException("A shoe collection must have at least one primary photo.");
                    }

                    if (shoeCollectionChanged && dataFile.ShoeCollectionId.HasValue && !await context.Files.PrimaryPictureExists(dataFile.ShoeCollectionId.Value, entity.FileId))
                    {
                        throw new ApplicationException("A shoe collection cannot have more than one primary photo.");
                    }
                }

                changes.Add(configuration.CreateActvityMessage(nameof(dataFile.IsPrimaryPhoto), dataFile.IsPrimaryPhoto, entity.IsPrimaryPhoto));
                dataFile.IsPrimaryPhoto = entity.IsPrimaryPhoto;
            }

            if (shoeCollectionChanged)
            {
                changes.Add(configuration.CreateActvityMessage(nameof(dataFile.ShoeCollection), dataFile.ShoeCollectionId, entity.ShoeCollection.ShoeCollectionId));
                dataFile.ShoeCollectionId = entity.ShoeCollection.ShoeCollectionId;
            }

            if (dataFile.PurchaseMessageId != entity.PurchaseMessage.PurchaseMessageId)
            {
                bool purchaseMessageExists;
                if (isAdmin)
                {
                    purchaseMessageExists = await context.PurchaseMessages.PurchaseMessageExistsAsync(entity.PurchaseMessage.PurchaseMessageId);
                }
                else
                {
                    purchaseMessageExists = await context.PurchaseMessages.PurchaseMessageExistsAsync(entity.PurchaseMessage.PurchaseMessageId, userId);
                }
                if (!purchaseMessageExists)
                {
                    throw new ShoelessJoeNotFound(configuration.GetPurchaseMessageNotFoundMessage());
                }

                changes.Add(configuration.CreateActvityMessage(nameof(dataFile.PurchaseMessage), dataFile.PurchaseMessageId, entity.PurchaseMessage.PurchaseMessageId));
                dataFile.PurchaseMessageId = entity.PurchaseMessage.PurchaseMessageId;
            }

            return changes;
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
