using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using ShoelessJoeAPI.Core.CoreModels;
using ShoelessJoeAPI.Core.IServices;
using ShoelessJoeAPI.Core.Parameters;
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

        public async Task<Tuple<List<CoreFile>, List<int>>> GetAllAsync(FileParameters parameters)
        {
            int userId = _httpContextAccessor.GetUserId();

            bool isAdmin = await _context.UserRoles.UserIsAdminAsync(userId);

            ConfigureIndex(parameters.Index);

            IQueryable<DataModels.File> query = _context.Files;

            if (!string.IsNullOrEmpty(parameters.Search))
            {
                parameters.Search = parameters.Search.ToLower().Trim();

                query = query.Where(f => f.FileName.ToLower().Trim().Contains(parameters.Search) || f.Description.ToLower().Trim().Contains(parameters.Search) || f.DateCreated.ToShortDateString().Contains(parameters.Search));
            }

            if (parameters.IsActive.HasValue)
            {
                if ((parameters.IsActive.Value == false && !isAdmin && (!parameters.ShoeCollectionId.HasValue || !parameters.PurchaseMessageId.HasValue)))
                {
                    throw new UnauthorizedAccessException(_configuration.GetUnauthorizedMessage());
                }

                query = query.Where(f => f.IsActive == parameters.IsActive.Value);
            }

            if (parameters.DateCreated.HasValue)
            {
                query = query.Where(f => f.DateCreated.Date == parameters.DateCreated.Value.Date);
            }

            if (parameters.IsPrimaryPhoto.HasValue)
            {
                query = query.Where(f => f.IsPrimaryPhoto == parameters.IsPrimaryPhoto.Value);
            }

            if (parameters.ShoeCollectionId.HasValue)
            {
                if (!isAdmin && !await _context.ShoeCollections.ShoeCollectionExistsAsync(parameters.ShoeCollectionId.Value, userId))
                {
                    throw new UnauthorizedAccessException(_configuration.GetUnauthorizedMessage());
                }

                query = query.Where(f => f.ShoeCollectionId == parameters.ShoeCollectionId.Value);

                if (!string.IsNullOrEmpty(parameters.Search))
                {
                    query = query.Where(f => f.ShoeCollection.NickName.ToLower().Trim().Contains(parameters.Search) && f.ShoeCollectionId == parameters.ShoeCollectionId.Value);
                }
            }

            if (parameters.PurchaseMessageId.HasValue)
            {
                if (!isAdmin && !await _context.PurchaseMessages.PurchaseMessageExistsAsync(parameters.PurchaseMessageId.Value, userId))
                {
                    throw new UnauthorizedAccessException(_configuration.GetUnauthorizedMessage());
                }

                query = query.Where(f => f.PurchaseMessageId == parameters.PurchaseMessageId.Value);

                if (!string.IsNullOrEmpty(parameters.Search))
                {
                    query = query.Where(f => f.PurchaseMessage.Message.ToLower().Trim().Contains(parameters.Search) && f.PurchaseMessageId == parameters.PurchaseMessageId.Value);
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

            List<int> pages = null;

            pages = await TablesExtension<DataModels.File>.GetIndexesAsync(pages, parameters, query, _configuration);

            return new Tuple<List<CoreFile>, List<int>>(coreFiles, pages);
        }

        public Task<Tuple<List<CoreFile>, List<int>>> GetAllAsync(BaseParameters parameters)
        {
            return GetAllAsync(parameters as FileParameters);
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

        public async Task<CoreFile> GetImageAsync(int id)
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

            var dataFile = await _context.Files.Select(a => new DataModels.File
            {
                FileId = a.FileId,
                FileData = a.FileData,
                ContentType = a.ContentType,
            }).FirstOrDefaultAsync(f => f.FileId == id);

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
