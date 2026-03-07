using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using ShoelessJoeAPI.Core.CoreModels;
using ShoelessJoeAPI.Core.IServices;
using ShoelessJoeAPI.DataAccess.CustomExceptions;
using ShoelessJoeAPI.DataAccess.DataModels;
using ShoelessJoeAPI.DataAccess.Extensions;
using ShoelessJoeAPI.DataAccess.Extensions.DataTableExtensions;
using ShoelessJoeAPI.DataAccess.Extensions.TableExtensionsMessages;

namespace ShoelessJoeAPI.DataAccess.Services
{
    public class FileService : ServiceHelper, IFileService
    {
        #region Constructors
        public FileService(ShoelessJoeDbContext context, IConfiguration configuration, IHttpContextAccessor httpContextAccessor) : base(context, configuration, httpContextAccessor)
        {
            _noEntitiesFoundMessage = _configuration.GetNoFilesFoundMessage();
            _entityNotFoundMessage = _configuration.GetFileNotFoundMessage();
            _entityCreatedMessage = _configuration.GetFileCreatedMessage();
            _entityUpdatedMessage = _configuration.GetFileUpdatedMessage();
            _entityAlreadyExistsMessage = _configuration.GetFileAlreadyExistsMessage();
        }
        #endregion

        #region Public Methods
        public async Task<CoreFile> CreateAsync(CoreFile entity)
        {
            int userId = _httpContextAccessor.GetUserId();

            bool isAdmin = await _context.UserRoles.UserIsAdminAsync(userId);

            var dataFile = Mapper.MapFile(entity);
            dataFile.FileName = DataFileExtension.NewFileName(dataFile.FileName);

            if (dataFile.ShoeCollectionId.HasValue)
            {
                bool shoeCollectionExists;

                if (isAdmin)
                {
                    shoeCollectionExists = await _context.ShoeCollections.ShoeCollectionExistsAsync(dataFile.ShoeCollectionId.Value);
                }
                else
                {
                    shoeCollectionExists = await _context.ShoeCollections.ShoeCollectionExistsAsync(dataFile.ShoeCollectionId.Value, userId);
                }

                if (!shoeCollectionExists)
                {
                    throw new ShoelessJoeNotFound(_configuration.GetShoeCollectionNotFoundMessage());
                }
            }

            if (dataFile.PurchaseMessageId.HasValue)
            {
                bool purchaseMessageExists;
                if (isAdmin)
                {
                    purchaseMessageExists = await _context.PurchaseMessages.PurchaseMessageExistsAsync(dataFile.PurchaseMessageId.Value);
                }
                else
                {
                    purchaseMessageExists = await _context.PurchaseMessages.PurchaseMessageExistsAsync(dataFile.PurchaseMessageId.Value, userId);
                }
                if (!purchaseMessageExists)
                {
                    throw new ShoelessJoeNotFound(_configuration.GetPurchaseMessageNotFoundMessage());
                }

            }

            await _context.Files.AddAsync(dataFile);
            await SaveAsync();

            entity.FileId = dataFile.FileId;
            entity.Message = _entityCreatedMessage;

            return entity;
        }

        public async Task<List<CoreFile>> GetAllAsync(int? index = null, string search = null, bool? isActive = null, DateTime? dateCreated = null, bool? isPrimaryPicture = null, int? shoeCollectionId = null, int? purchaseMessageId = null)
        {
            int userId = _httpContextAccessor.GetUserId();

            bool isAdmin = await _context.UserRoles.UserIsAdminAsync(userId);

            ConfigureIndex(index);

            IQueryable<DataModels.File> query = _context.Files;

            if (!string.IsNullOrEmpty(search))
            {
                search = search.ToLower().Trim();

                query = query.Where(f => f.FileName.ToLower().Trim().Contains(search) || f.Description.ToLower().Trim().Contains(search) || f.DateCreated.ToShortDateString().Contains(search));
            }

            if (isActive.HasValue)
            {
                if (isActive.Value == false && !isAdmin && (!shoeCollectionId.HasValue || !purchaseMessageId.HasValue))
                {
                    throw new UnauthorizedAccessException(_configuration.GetUnauthorizedMessage());
                }

                query = query.Where(f => f.IsActive == isActive.Value);
            }

            if (dateCreated.HasValue)
            {
                query = query.Where(f => f.DateCreated.Date == dateCreated.Value.Date);
            }

            if (isPrimaryPicture.HasValue)
            {
                query = query.Where(f => f.IsPrimaryPhoto == isPrimaryPicture.Value);
            }

            if (shoeCollectionId.HasValue)
            {
                if (!isAdmin && !await _context.ShoeCollections.ShoeCollectionExistsAsync(shoeCollectionId.Value, userId))
                {
                    throw new UnauthorizedAccessException(_configuration.GetUnauthorizedMessage());
                }

                query = query.Where(f => f.ShoeCollectionId == shoeCollectionId.Value);

                if (!string.IsNullOrEmpty(search))
                {
                    query = query.Where(f => f.ShoeCollection.NickName.ToLower().Trim().Contains(search) && f.ShoeCollectionId == shoeCollectionId.Value);
                }
            }

            if (purchaseMessageId.HasValue)
            {
                if (!isAdmin && !await _context.PurchaseMessages.PurchaseMessageExistsAsync(purchaseMessageId.Value, userId))
                {
                    throw new UnauthorizedAccessException(_configuration.GetUnauthorizedMessage());
                }

                query = query.Where(f => f.PurchaseMessageId == purchaseMessageId.Value);

                if (!string.IsNullOrEmpty(search))
                {
                    query = query.Where(f => f.PurchaseMessage.Message.ToLower().Trim().Contains(search) && f.PurchaseMessageId == purchaseMessageId.Value);
                }
            }

            var dataFiles = await query
                .Select(DataFileExtension.GetMultiExpression())
                .Take(_configuration.GetStandardTakeValue())
                .Skip(_index)
                .ToListAsync();

            if (dataFiles.Count == 0)
            {
                throw new ShoelessJoeNotFound(_noEntitiesFoundMessage);
            }

            var coreFiles = new List<CoreFile>();

            for (int i = 0; i < dataFiles.Count; i++)
            {
                coreFiles.Add(Mapper.MapFile(dataFiles[i]));
            }

            return coreFiles;
        }

        public Task<List<CoreFile>> GetAllAsync(int? index = null)
        {
            return GetAllAsync(index, null);
        }

        public Task<List<CoreFile>> GetAllAsync(int? index = null, string search = null)
        {
            return GetAllAsync(index, search, null, null);
        }

        public Task<List<CoreFile>> GetAllAsync(int? index = null, string search = null, bool? isActive = null, DateTime? dateCreated = null)
        {
            return GetAllAsync(index, search, isActive, dateCreated, null);
        }

        public async Task<CoreFile> GetByIdAsync(int id)
        {
            int userId = _httpContextAccessor.GetUserId();

            bool isAdmin = await _context.UserRoles.UserIsAdminAsync(userId);

            bool fileExists;

            if (isAdmin)
            {
                fileExists = await _context.Files.FileExistsAsync(id);
            }
            else
            {
                fileExists = await _context.Files.FileExistsAsync(id, userId);
            }

            if (!fileExists)
            {
                throw new ShoelessJoeNotFound(_entityNotFoundMessage);
            }

            var dataFile = await _context.Files.Select(DataFileExtension.GetFullFile()).FirstOrDefaultAsync(f => f.FileId == id);

            return Mapper.MapFile(dataFile);
        }

        public async Task<CoreFile> UpdateAsync(CoreFile entity)
        {
            int userId = _httpContextAccessor.GetUserId();

            bool isAdmin = await _context.UserRoles.UserIsAdminAsync(userId);

            bool fileExists;

            if (isAdmin)
            {
                fileExists = await _context.Files.FileExistsAsync(entity.FileId);
            }
            else
            {
                fileExists = await _context.Files.FileExistsAsync(entity.FileId, userId);
            }

            if (!fileExists)
            {
                throw new ShoelessJoeNotFound(_entityNotFoundMessage);
            }

            var dataFile = await _context.Files.FindAsync(entity.FileId);
            var changes = new List<string>();

            if (dataFile.FileName != entity.FileName)
            {
                string oldFileName = dataFile.FileName;
                dataFile.FileName = DataFileExtension.NewFileName(entity.FileName);
                changes.Add(_configuration.CreateActvityMessage(nameof(dataFile.FileName), oldFileName, entity.FileName));
            }

            if (dataFile.Description != entity.Description)
            {
                changes.Add(_configuration.CreateActvityMessage(nameof(dataFile.Description), dataFile.Description, entity.Description));
                dataFile.Description = entity.Description;
            }

            if (dataFile.FileData != entity.FileData)
            {
                //BSA Rule: Don't log file data changes because the data is too large and not human readable
                dataFile.FileData = entity.FileData;
            }

            if (dataFile.IsActive != entity.IsActive)
            {
                changes.Add(_configuration.CreateActvityMessage(nameof(dataFile.IsActive), dataFile.IsActive, entity.IsActive));
                dataFile.IsActive = entity.IsActive;
            }

            bool shoeCollectionChanged = dataFile.ShoeCollectionId != entity.ShoeCollection.ShoeCollectionId;

            if (shoeCollectionChanged)
            {
                bool shoeCollectionExists;

                if (isAdmin)
                {
                    shoeCollectionExists = await _context.ShoeCollections.ShoeCollectionExistsAsync(entity.ShoeCollection.ShoeCollectionId);
                }
                else
                {
                    shoeCollectionExists = await _context.ShoeCollections.ShoeCollectionExistsAsync(entity.ShoeCollection.ShoeCollectionId, userId);
                }

                if (!shoeCollectionExists)
                {
                    throw new ShoelessJoeNotFound(_configuration.GetShoeCollectionNotFoundMessage());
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

                    if (await _context.Files.PrimaryPictureExists(entity.ShoeCollection.ShoeCollectionId))
                    {
                        //TODO: Put hard coded string in configuration
                        throw new ApplicationException("A shoe collection cannot have more than one primary photo.");
                    }

                    if (shoeCollectionChanged && dataFile.ShoeCollectionId.HasValue && !await _context.Files.PrimaryPictureExists(dataFile.ShoeCollectionId.Value, entity.FileId))
                    {
                        //TODO: Put hard coded string in configuration
                        throw new ApplicationException("A shoe collection cannot have more than one primary photo.");
                    }
                }

                if (!entity.IsPrimaryPhoto)
                {
                    if (!await _context.Files.PrimaryPictureExists(entity.ShoeCollection.ShoeCollectionId, entity.FileId))
                    {
                        throw new ApplicationException("A shoe collection must have at least one primary photo.");
                    }

                    if (shoeCollectionChanged && dataFile.ShoeCollectionId.HasValue && !await _context.Files.PrimaryPictureExists(dataFile.ShoeCollectionId.Value, entity.FileId))
                    {
                        throw new ApplicationException("A shoe collection cannot have more than one primary photo.");
                    }
                }

                changes.Add(_configuration.CreateActvityMessage(nameof(dataFile.IsPrimaryPhoto), dataFile.IsPrimaryPhoto, entity.IsPrimaryPhoto));
                dataFile.IsPrimaryPhoto = entity.IsPrimaryPhoto;
            }

            if (shoeCollectionChanged)
            {
                changes.Add(_configuration.CreateActvityMessage(nameof(dataFile.ShoeCollection), dataFile.ShoeCollectionId, entity.ShoeCollection.ShoeCollectionId));
                dataFile.ShoeCollectionId = entity.ShoeCollection.ShoeCollectionId;
            }

            if (dataFile.PurchaseMessageId != entity.PurchaseMessage.PurchaseMessageId)
            {
                bool purchaseMessageExists;
                if (isAdmin)
                {
                    purchaseMessageExists = await _context.PurchaseMessages.PurchaseMessageExistsAsync(entity.PurchaseMessage.PurchaseMessageId);
                }
                else
                {
                    purchaseMessageExists = await _context.PurchaseMessages.PurchaseMessageExistsAsync(entity.PurchaseMessage.PurchaseMessageId, userId);
                }
                if (!purchaseMessageExists)
                {
                    throw new ShoelessJoeNotFound(_configuration.GetPurchaseMessageNotFoundMessage());
                }

                changes.Add(_configuration.CreateActvityMessage(nameof(dataFile.PurchaseMessage), dataFile.PurchaseMessageId, entity.PurchaseMessage.PurchaseMessageId));
                dataFile.PurchaseMessageId = entity.PurchaseMessage.PurchaseMessageId;
            }

            if (changes.Count > 0)
            {
                var activity = Mapper.MapActivity(changes, null, null, null, null, null, null, null, dataFile.FileId);

                await _context.Activities.AddAsync(activity);

                await SaveAsync();
            }

            entity.Message = _entityUpdatedMessage;

            return entity;
        }
        #endregion
    }
}
