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
using static ShoelessJoeAPI.DataAccess.Extensions.IConfigurationExtension;

namespace ShoelessJoeAPI.DataAccess.Services
{
    /// <summary>
    /// The PurchaseMessageService class provides methods for managing purchase messages in the Shoeless Joe application. It implements the IPurchaseMesssageService interface and extends the ServiceHelper class to utilize common functionality and properties. This service includes methods for creating, retrieving, and updating purchase messages, as well as handling related files and ensuring proper authorization and error handling based on user roles and ownership of the purchase messages.
    /// </summary>
    public class PurchaseMessageService : ServiceHelper, IPurchaseMesssageService
    {
        #region Constructors
        public PurchaseMessageService(ShoelessJoeDbContext context, IConfiguration configuration, IHttpContextAccessor httpContextAccessor) : base(context, configuration, httpContextAccessor)
        {
            _noEntitiesFoundMessage = _configuration.GetNoPurchaseMessagesFoundMessage();
            _entityNotFoundMessage = _configuration.GetPurchaseMessageNotFoundMessage();
            _entityCreatedMessage = _configuration.GetPurchaseMessageCreatedMessage();
            _entityUpdatedMessage = _configuration.GetPurchaseMessageUpdatedMessage();
            _entityAlreadyExistsMessage = _configuration.GetPurchaseMessageAlreadyExistsMessage();
        }
        #endregion

        #region Public Methods
        public async Task<CorePurchaseMessage> CreateAsync(CorePurchaseMessage entity)
        {
            int userId = _httpContextAccessor.GetUserId();

            bool isAdmin = await _context.UserRoles.UserIsAdminAsync(userId);

            if (!await _context.Users.ExistsByIdAsync(entity.Sender.UserId))
            {
                throw new ShoelessJoeNotFound(_configuration.GetUserNotFoundMessage());
            }

            if (!_httpContextAccessor.IdMatchesUserId(entity.Sender.UserId, isAdmin))
            {
                throw new ShoelessJoeUnauthroized(_configuration.GetUnauthorizedMessage());
            }

            bool purchaseExists;

            if (isAdmin)
            {
                purchaseExists = await _context.Purchases.PurchaseExistsAsync(entity.Purchase.PurchaseId);
            }
            else
            {
                purchaseExists = await _context.Purchases.PurchaseExistsAsync(entity.Purchase.PurchaseId, entity.Sender.UserId);
            }

            if (!purchaseExists)
            {
                throw new ShoelessJoeNotFound(_configuration.GetPurchaseNotFoundMessage());
            }

            var dataPurchaseMessage = Mapper.MapPurchaseMessage(entity);

            await _context.PurchaseMessages.AddAsync(dataPurchaseMessage);
            await SaveAsync();

            entity.PurchaseMessageId = dataPurchaseMessage.PurchaseMessageId;
            entity.Message = _entityCreatedMessage;

            var dataSender = await _context.Users
                .Select(DataUserExtension.GetMultiExpression())
                .FirstOrDefaultAsync(a => a.UserId == dataPurchaseMessage.SenderId);

            entity.Sender = Mapper.MapUser(dataSender);

            if (entity.Files != null)
            {
                for (int i = 0; i < entity.Files.Count; i++)
                {
                    var coreFile = entity.Files[i];
                    var dataFile = dataPurchaseMessage.Files[i];
                    coreFile.FileId = dataFile.FileId;
                    coreFile.ImageURL = $"files/{dataFile.FileId}/image";
                    coreFile.DateCreated = dataFile.DateCreated;
                }
            }

            return entity;
        }

        public async Task<Tuple<List<CorePurchaseMessage>, List<int>>> GetAllAsync(PurchaseMessageParameters parameters)
        {
            int currentUserId = _httpContextAccessor.GetUserId();

            bool isAdmin = await _context.UserRoles.UserIsAdminAsync(currentUserId);

            if (parameters.SenderId.HasValue && !_httpContextAccessor.IdMatchesUserId(parameters.SenderId.Value, isAdmin))
            {
                throw new ShoelessJoeUnauthroized(_configuration.GetUnauthorizedMessage());
            }

            ConfigureIndex(parameters.Index);

            IQueryable<PurchaseMessage> query = _context.PurchaseMessages;

            if (!string.IsNullOrEmpty(parameters.Search))
            {
                parameters.Search = parameters.Search.ToLower().Trim();

#pragma warning disable
                query = query.Where(m => m.Message.ToLower().Trim().Contains(parameters.Search) || m.DateCreated.ToShortDateString().Contains(parameters.Search) || m.Sender.FirstName.ToLower().Contains(parameters.Search));
#pragma warning restore
            }

            if (parameters.IsActive.HasValue)
            {
                query = query.Where(m => m.IsActive == parameters.IsActive.Value);
            }

            if (parameters.PurchaseId.HasValue)
            {
                if (!isAdmin && !await _context.Purchases.PurchaseExistsAsync(parameters.PurchaseId.Value, currentUserId))
                {
                    throw new ShoelessJoeUnauthroized(_configuration.GetUnauthorizedMessage());
                }

                query = query.Where(m => m.PurchaseId == parameters.PurchaseId.Value);
            }

            if (parameters.SenderId.HasValue)
            {
                query = query.Where(m => m.SenderId == parameters.SenderId.Value);
            }

            if (parameters.DateCreated.HasValue)
            {
                query = query.Where(m => m.DateCreated.Date == parameters.DateCreated.Value.Date);
            }

            var dataPurchaseMessages = await query
                .Take(_configuration.GetStandardTakeValue())
                .Skip(_index)
                .Select(DataPurchaseMessageExtension.GetExpression())
                .ToListAsync();

            if (dataPurchaseMessages.Count == 0)
            {
                throw new ShoelessJoeNotFound(_noEntitiesFoundMessage);
            }

            var messagesIds = dataPurchaseMessages.Select(a => a.PurchaseMessageId).ToList();

            var messageFiles = await _context.Files
                .Where(a => a.PurchaseMessageId.HasValue && messagesIds.Contains(a.PurchaseMessageId.Value) && a.IsActive == true)
                .Take(_configuration.GetStandardTakeValue())
                .Skip(_index)
                .Select(DataFileExtension.GetMultiExpression())
                .ToListAsync();

            var corePurchaseMessages = new List<CorePurchaseMessage>();

            for (int i = 0; i < dataPurchaseMessages.Count; i++)
            {
                var files = messageFiles.Where(a => a.PurchaseMessageId == dataPurchaseMessages[i].PurchaseMessageId).ToList();
                dataPurchaseMessages[i].Files = files;

                corePurchaseMessages.Add(Mapper.MapPurchaseMessage(dataPurchaseMessages[i]));
            }

            List<int> pages = null;

            pages = await TablesExtension<PurchaseMessage>.GetIndexesAsync(pages, parameters, query, _configuration);

            return new Tuple<List<CorePurchaseMessage>, List<int>>(corePurchaseMessages, pages);
        }

        public Task<Tuple<List<CorePurchaseMessage>, List<int>>> GetAllAsync(BaseParameters parameters)
        {
            return GetAllAsync(parameters as PurchaseMessageParameters);
        }

        public async Task<CorePurchaseMessage> GetByIdAsync(int id)
        {
            int userId = _httpContextAccessor.GetUserId();

            bool isAdmin = await _context.UserRoles.UserIsAdminAsync(userId);

            bool purchaseMessageExists;

            if (isAdmin)
            {
                purchaseMessageExists = await _context.PurchaseMessages.PurchaseMessageExistsAsync(id);
            }
            else
            {
                purchaseMessageExists = await _context.PurchaseMessages.PurchaseMessageExistsAsync(id, userId);
            }

            if (!purchaseMessageExists)
            {
                throw new ShoelessJoeNotFound(_entityNotFoundMessage);
            }

            var dataPurchaseMessage = await _context.PurchaseMessages
                .Where(pm => pm.PurchaseMessageId == id)
                .Select(DataPurchaseMessageExtension.GetExpression())
                .FirstOrDefaultAsync();

            dataPurchaseMessage.Files = await _context.Files
                .Where(pmf => pmf.PurchaseMessageId == id)
                .Select(DataFileExtension.GetMultiExpression())
                .ToListAsync();

            return Mapper.MapPurchaseMessage(dataPurchaseMessage);
        }

        public async Task<CorePurchaseMessage> UpdateAsync(CorePurchaseMessage entity)
        {
            int userId = _httpContextAccessor.GetUserId();

            bool isAdmin = await _context.UserRoles.UserIsAdminAsync(userId);

            bool purchaseMessageExists;

            if (isAdmin)
            {
                purchaseMessageExists = await _context.PurchaseMessages.PurchaseMessageExistsAsync(entity.PurchaseMessageId);
            }
            else
            {
                purchaseMessageExists = await _context.PurchaseMessages.PurchaseMessageExistsAsync(entity.PurchaseMessageId, userId);
            }

            if (!purchaseMessageExists)
            {
                throw new ShoelessJoeNotFound(_entityNotFoundMessage);
            }

            var dataPurchaseMessage = await _context.PurchaseMessages.FindAsync(entity.PurchaseMessageId);
            var files = await _context.Files.Where(pmf => pmf.PurchaseMessageId == entity.PurchaseMessageId).ToListAsync();
            var dataFormFiles = new List<DataModels.File>();

            for (int i = 0; i < files.Count; i++)
            {
                dataFormFiles.Add(Mapper.MapFile(entity.Files[i]));
            }

            var changes = new List<string>();
            var totalChanges = new List<string>();

            if (dataPurchaseMessage.Message != entity.Text)
            {
                changes.Add(_configuration.CreateActvityMessage(nameof(dataPurchaseMessage.Message), dataPurchaseMessage.Message, entity.Text));
                dataPurchaseMessage.Message = entity.Text;
            }

            if (dataPurchaseMessage.IsActive != entity.IsActive)
            {
                changes.Add(_configuration.CreateActvityMessage(nameof(dataPurchaseMessage.IsActive), dataPurchaseMessage.IsActive, entity.IsActive));
                dataPurchaseMessage.IsActive = entity.IsActive;
            }

            if (dataPurchaseMessage.PurchaseId != entity.Purchase.PurchaseId)
            {
                if (!isAdmin)
                {
                    throw new ShoelessJoeUnauthroized(_configuration.GetUnauthorizedMessage());
                }

                if (!await _context.Purchases.PurchaseExistsAsync(entity.Purchase.PurchaseId))
                {
                    throw new ShoelessJoeNotFound(_configuration.GetPurchaseNotFoundMessage());
                }

                changes.Add(_configuration.CreateActvityMessage(nameof(dataPurchaseMessage.Purchase), dataPurchaseMessage.PurchaseId, entity.Purchase.PurchaseId));
                dataPurchaseMessage.PurchaseId = entity.Purchase.PurchaseId;
            }

            if (dataPurchaseMessage.SenderId != entity.Sender.UserId)
            {
                if (!isAdmin)
                {
                    throw new ShoelessJoeUnauthroized(_configuration.GetUnauthorizedMessage());
                }

                if (!await _context.Users.ExistsByIdAsync(entity.Sender.UserId))
                {
                    throw new ShoelessJoeNotFound(_configuration.GetUserNotFoundMessage());
                }

                string oldSenderName = await _context.Users.GetFullNameByUserId(dataPurchaseMessage.SenderId);
                string newSenderName = await _context.Users.GetFullNameByUserId(entity.Sender.UserId);

                changes.Add(_configuration.CreateActvityMessage(nameof(dataPurchaseMessage.Sender), oldSenderName, newSenderName));
                dataPurchaseMessage.SenderId = entity.Sender.UserId;
            }

            var filesToBeAdded = files.Except(dataFormFiles).ToList();
            var filesToBeRemoved = dataFormFiles.Except(files).ToList();
            var filesToBeUpdated = dataFormFiles.Intersect(files).ToList();

            if (filesToBeAdded.Count > 0)
            {
                await _context.Files.AddRangeAsync(filesToBeAdded);

                int maxFileCount = await _context.Files.Where(f => f.PurchaseMessageId == entity.PurchaseMessageId).CountAsync();

                for (int i = 0; i < filesToBeAdded.Count; i++)
                {
                    changes.Add($"{Tables.File} {maxFileCount + i + 1 } {_configuration["GlobalApplicationOKMessages:EntityCreatedMessage"]}");
                }
            }

            if (filesToBeRemoved.Count > 0)
            {
                for (int i = 0; i < filesToBeRemoved.Count; i++)
                {
                    var file = filesToBeRemoved[i];

                    if (!await _context.Files.FileExistsAsync(file.FileId))
                    {
                        throw new ShoelessJoeNotFound(_configuration.GetFileNotFoundMessage());
                    }

                    file.IsActive = false;

                    changes.Add($"{file.FileName} {_configuration["EntityCreatedMessage:EntityDeletedMessage"]}");
                }
            }

            totalChanges.AddRange(changes);

            if (filesToBeUpdated.Count > 0)
            {
                var formFileIds = dataFormFiles.OrderBy(a => a.FileId).Select(f => f.FileId).ToList();
                var dataFileIds = await _context.Files.OrderBy(a => a.FileId).Where(f => formFileIds.Contains(f.FileId)).Select(f => f.FileId).ToListAsync();

                if (!dataFileIds.SequenceEqual(formFileIds))
                {
                    throw new ShoelessJoeNotFound($"{Tables.File} {_configuration["Ids"]} {string.Join(',', formFileIds)} {_configuration["GlobalApplicationErrors:EntityNotFoundMessage"]}");
                }

                for (int i = 0; i < filesToBeUpdated.Count; i++)
                {
                    var file = filesToBeUpdated[i];
                    var formFile = entity.Files.FirstOrDefault(f => f.FileId == file.FileId);
                    var fileChanges = new List<string>();

                    if (file.FileName != formFile.FileName)
                    {
                        fileChanges.Add(_configuration.CreateActvityMessage(nameof(file.FileName), file.FileName, formFile.FileName));
                        file.FileName = formFile.FileName;
                    }

                    if (file.Description != formFile.Description)
                    {
                        fileChanges.Add(_configuration.CreateActvityMessage(nameof(file.Description), file.Description, formFile.Description));
                        file.Description = formFile.Description;
                    }

                    if (file.FileData != formFile.FileData)
                    {
                        //BSA Rule: Changing the file data will not be logged in the activity feed. This is because the file data can be very large and we don't want to log large amounts of data in the activity feed.
                        file.FileData = formFile.FileData;
                    }

                    if (file.IsActive != formFile.IsActive)
                    {
                        fileChanges.Add(_configuration.CreateActvityMessage(nameof(file.IsActive), file.IsActive, formFile.IsActive));
                        file.IsActive = formFile.IsActive;
                    }

                    if (file.IsPrimaryPhoto != formFile.IsPrimaryPhoto)
                    {
                        if (formFile.IsPrimaryPhoto && dataFormFiles.Any(a => a.IsPrimaryPhoto && a.FileId != formFile.FileId))
                        {
                            throw new ApplicationException(_configuration.GetOnlyOnePrimaryPictureMessage());
                        }

                        if (!formFile.IsPrimaryPhoto && !dataFormFiles.Any(a => !a.IsPrimaryPhoto && a.FileId != formFile.FileId))
                        {
                            throw new ApplicationException(_configuration.GetPrimaryPictureNeededMessage());
                        }

                        fileChanges.Add(_configuration.CreateActvityMessage(nameof(file.IsPrimaryPhoto), file.IsPrimaryPhoto, formFile.IsPrimaryPhoto));
                        file.IsPrimaryPhoto = formFile.IsPrimaryPhoto;
                    }

                    if (file.ShoeCollectionId != formFile.ShoeCollection.ShoeCollectionId)
                    {
                        if (!isAdmin)
                        {
                            //BSA Rule: Only admins can change the shoe collection a file is associated with. This is because changing the shoe collection a file is associated with can have a big impact on the user experience and we want to limit that to only admins.
                            throw new ShoelessJoeUnauthroized(_configuration.GetUnauthorizedMessage());
                        }

                        if (!await _context.ShoeCollections.ShoeCollectionExistsAsync(formFile.ShoeCollection.ShoeCollectionId))
                        {
                            throw new ShoelessJoeNotFound(_configuration.GetShoeCollectionNotFoundMessage());
                        }

                        fileChanges.Add(_configuration.CreateActvityMessage(nameof(file.ShoeCollection), file.ShoeCollectionId, formFile.ShoeCollection.ShoeCollectionId));
                        file.ShoeCollectionId = formFile.ShoeCollection.ShoeCollectionId;
                    }

                    if (file.PurchaseMessageId != formFile.PurchaseMessage.PurchaseMessageId)
                    {
                        if (!isAdmin)
                        {
                            //BSA Rule: Only admins can change the purchase message a file is associated with. This is because changing the purchase message a file is associated with can have a big impact on the user experience and we want to limit that to only admins.
                            throw new ShoelessJoeUnauthroized(_configuration.GetUnauthorizedMessage());
                        }

                        if (!await _context.PurchaseMessages.PurchaseMessageExistsAsync(formFile.PurchaseMessage.PurchaseMessageId))
                        {
                            throw new ShoelessJoeNotFound(_configuration.GetPurchaseMessageNotFoundMessage());
                        }

                        fileChanges.Add(_configuration.CreateActvityMessage(nameof(file.PurchaseMessage), file.PurchaseMessageId, formFile.PurchaseMessage.PurchaseMessageId));
                        file.PurchaseMessageId = formFile.PurchaseMessage.PurchaseMessageId;
                    }

                    totalChanges.AddRange(fileChanges);

                    if (fileChanges.Count > 0)
                    {
                        var fileActivity = Mapper.MapActivity(fileChanges, null, null, null, null, null, null, null, file.FileId);
                        await _context.Activities.AddAsync(fileActivity);
                    }
                }
            }

            if (totalChanges.Count > 0)
            {
                if (changes.Count > 0)
                {
                    var activity = Mapper.MapActivity(changes, null, null, null, null, null, null, null, null, entity.PurchaseMessageId);
                    await _context.Activities.AddAsync(activity);
                }

                await SaveAsync();
            }

            entity.Message = _entityUpdatedMessage;

            return entity;
        }

        public async Task<string> DeleteAsync(int id)
        {
            int userId = _httpContextAccessor.GetUserId();

            bool isAdmin = await _context.UserRoles.UserIsAdminAsync(userId);

            bool purchaseMessageExists;

            if (isAdmin)
            {
                purchaseMessageExists = await _context.PurchaseMessages.PurchaseMessageExistsAsync(id);
            }
            else
            {
                purchaseMessageExists = await _context.PurchaseMessages.PurchaseMessageExistsAsync(id, userId);
            }

            if (!purchaseMessageExists)
            {
                throw new ShoelessJoeNotFound(_entityNotFoundMessage);
            }

            var purchaseMessage = await _context.PurchaseMessages.FindAsync(id);

            if (!purchaseMessage.IsActive)
            {
                throw new ApplicationException(_configuration.GetPurchaseMessageMarkedInActiveMessage());
            }

            purchaseMessage.IsActive = false;

            var changes = new List<string>
            {
                _configuration.CreateActvityMessage(nameof(purchaseMessage.IsActive), true, false)
            };

            var activity = Mapper.MapActivity(changes, null, null, null, null, null, null, null, null, id);

            await _context.Activities.AddAsync(activity);

            await SaveAsync();

            return _configuration.GetPurchaseMessageDeletedOKMessage();
        }
        #endregion
    }
}
