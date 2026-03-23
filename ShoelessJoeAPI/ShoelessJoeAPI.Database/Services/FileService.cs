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
    /// <summary>
    /// The FileService class provides methods for managing file entities in the Shoeless Joe application. It implements the IFileService interface and extends the ServiceHelper class to utilize common functionality and properties. This service includes methods for creating, retrieving, and updating file records, with appropriate checks for user permissions and related entities such as shoe collections and purchase messages.
    /// </summary>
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

            var dataFile = await _context.Files.FirstOrDefaultAsync(f => f.FileId == entity.FileId);

            var changes = await DataFileExtension.UpdateFileAsync(isAdmin, userId, _context, entity, dataFile, _noEntitiesFoundMessage, _configuration);

            if (changes.Count > 0)
            {
                var activity = Mapper.MapActivity(changes, null, null, null, null, null, null, null, dataFile.FileId);

                await _context.Activities.AddAsync(activity);

                await SaveAsync();
            }

            entity.Message = _entityUpdatedMessage;

            return entity;
        }

        public async Task<string> DeleteAsync(int id)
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

            var dataFile = await _context.Files.FindAsync(id);

            if (!dataFile.IsActive)
            {
                throw new ApplicationException(_configuration.GetFileAlreadyInactiveMessage());
            }

            dataFile.IsActive = false;

            var changes = new List<string>
            {
                _configuration.CreateActvityMessage(nameof(dataFile.IsActive), true, false)
            };

            var activity = Mapper.MapActivity(changes, null, null, null, null, null, null, null, id);

            await _context.Activities.AddAsync(activity);

            await SaveAsync();

            return _configuration.GetFileDeletedOKMessage();
        }
        #endregion
    }
}
