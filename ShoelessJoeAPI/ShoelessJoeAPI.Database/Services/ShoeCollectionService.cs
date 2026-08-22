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
    /// Service for handling ShoeCollection related database operations. Admin users can perform these operations for any shoe collection, while regular users can only perform these operations for their own shoe collections.
    /// </summary>
    public class ShoeCollectionService : ServiceHelper, IShoeCollectionService
    {
        #region Constructors
        public ShoeCollectionService(ShoelessJoeDbContext context, IConfiguration configuration, IHttpContextAccessor httpContextAccessor) : base(context, configuration, httpContextAccessor)
        {
            _noEntitiesFoundMessage = _configuration.GetNoShoeCollectionsFoundMessage();
            _entityNotFoundMessage = _configuration.GetShoeCollectionNotFoundMessage();
            _entityCreatedMessage = _configuration.GetShoeCollectionCreatedMessage();
            _entityUpdatedMessage = _configuration.GetShoeCollectionUpdatedMessage();
            _entityAlreadyExistsMessage = _configuration.GetShoeCollectionAlreadyExistsMessage();
        }
        #endregion

        #region Public Methods
        public async Task<CoreShoeCollection> CreateAsync(CoreShoeCollection entity)
        {
            bool isAdmin = await _context.UserRoles.UserIsAdminAsync(_httpContextAccessor.GetUserId());

            if (!_httpContextAccessor.IdMatchesUserId(entity.User.UserId, isAdmin))
            {
                throw new ApplicationException(_configuration.GetUnauthorizedMessage());
            }

            var dataShoeCollection = Mapper.MapShoeCollection(entity);

            if (!dataShoeCollection.IsActive)
            {
                dataShoeCollection.IsActive = true;
            }

            if (string.IsNullOrEmpty(entity.NickName))
            {
                int shoeCollectionCount = await _context.ShoeCollections.CountAsync(a => a.UserId == dataShoeCollection.UserId) + 1;
                dataShoeCollection.NickName = $"{Tables.ShoeCollection} {shoeCollectionCount}";
            }
            else if (await _context.ShoeCollections.ShoeCollectionExistsAsync(entity.NickName, entity.User.UserId))
            {
                throw new ApplicationException(_configuration.GetNickNameExistsMessage());
            }

            await _context.ShoeCollections.AddAsync(dataShoeCollection);
            await SaveAsync();

            entity.ShoeCollectionId = dataShoeCollection.ShoeCollectionId;
            entity.Message = _entityCreatedMessage;
            entity.DateCreated = dataShoeCollection.DateCreated;

            return entity;
        }

        public Task<Tuple<List<CoreShoeCollection>, List<int>>> GetForSaleShoeCollectionsAsync(ForSellShoeParameters parameters)
        {
            if (!parameters.UserId.HasValue)
            {
                throw new ShoelessJoeUnauthroized(_configuration.GetUnauthorizedMessage());
            }

            var shoeCollectionParameters = new ShoeCollectionParameters
            {
                Index = parameters.Index,
                Search = parameters.Search,
                IsActive = true,
                IncludeIndexes = parameters.IncludeIndexes,
                MatchOrNotMatchUserId = false,
                UserId = parameters.UserId
            };

            return GetAllAsync(shoeCollectionParameters);
        }

        public async Task<Tuple<List<CoreShoeCollection>, List<int>>> GetAllAsync(ShoeCollectionParameters parameters)
        {
            bool isAdmin = await _context.UserRoles.UserIsAdminAsync(_httpContextAccessor.GetUserId());

            int userId = _httpContextAccessor.GetUserId();

            if (!isAdmin && (!parameters.UserId.HasValue || !parameters.MatchOrNotMatchUserId.HasValue))
            {
                throw new ShoelessJoeUnauthroized(_configuration.GetUnauthorizedMessage());
            }

            ConfigureIndex(parameters.Index);

            IQueryable<ShoeCollection> query = _context.ShoeCollections;

            if (!string.IsNullOrEmpty(parameters.Search))
            {
                parameters.Search = parameters.Search.ToLower().Trim();

#pragma warning disable
                query = query.Where(a => a.User.FirstName.ToLower().Contains(parameters.Search) || a.User.LastName.ToLower().Contains(parameters.Search) || a.Model.Name.ToLower().Contains(parameters.Search) || a.Model.Manufacturer.ManufacturerName.ToLower().Contains(parameters.Search));
#pragma warning enable
            }

            if (parameters.IsActive.HasValue)
            {
                query = query.Where(a => a.IsActive == parameters.IsActive);
            }

            if (parameters.DateCreated.HasValue)
            {
                query = query.Where(a => a.DateCreated.Date == parameters.DateCreated.Value.Date);
            }

            if (parameters.ModelId.HasValue)
            {
                query = query.Where(a => a.ModelId == parameters.ModelId);
            }

            if (parameters.MatchOrNotMatchUserId.HasValue && parameters.UserId.HasValue)
            {
                if (parameters.MatchOrNotMatchUserId.Value)
                {
                    if (!_httpContextAccessor.IdMatchesUserId(parameters.UserId.Value, isAdmin))
                    {
                        throw new ShoelessJoeUnauthroized(_configuration.GetUnauthorizedMessage());
                    }

                    query = query.Where(a => a.UserId == parameters.UserId.Value);
                }
                else
                {
                    query = query.Where(a => a.UserId != parameters.UserId.Value);
                }
            }

            if (parameters.IsActive.HasValue && parameters.MatchOrNotMatchUserId.HasValue && parameters.UserId.HasValue && parameters.IsActive.Value && !parameters.MatchOrNotMatchUserId.HasValue && parameters.UserId.Value == _httpContextAccessor.GetUserId())
            {
                query = query.Where(a => a.Shoes.Any(b => b.PurchaseShoes.Any(c => !c.Purchase.DatePurchased.HasValue)));
            }

            var shoeCollections = await query
                .Select(DataShoeCollectionExtension.GetMultiExpression(userId))
                .Take(_configuration.GetStandardTakeValue())
                .Skip(_index)
                .ToListAsync();

            if (shoeCollections.Count == 0)
            {
                throw new ShoelessJoeNotFound(_noEntitiesFoundMessage);
            }

            var coreShoeCollections = new List<CoreShoeCollection>();

            for (int i = 0; i < shoeCollections.Count; i++)
            {
                coreShoeCollections.Add(Mapper.MapShoeCollection(shoeCollections[i]));
            }

            List<int> pages = null;

            pages = await TablesExtension<ShoeCollection>.GetIndexesAsync(pages, parameters, query, _configuration);

            return new Tuple<List<CoreShoeCollection>, List<int>>(coreShoeCollections, pages);
        }

        public Task<Tuple<List<CoreShoeCollection>, List<int>>> GetAllAsync(BaseParameters parameters)
        {
            return GetAllAsync(parameters as ShoeCollectionParameters);
        }

        public Task<CoreShoeCollection> GetByIdAsync(int id)
        {
            return GetByIdAsync(id, null);
        }

        public async Task<CoreShoeCollection> GetByIdAsync(int id, bool? includeDropDowns = null)
        {
            if (!includeDropDowns.HasValue)
            {
                includeDropDowns = false;
            }

            int userId = _httpContextAccessor.GetUserId();

            bool shoeCollectionExists = await _context.ShoeCollections.ShoeCollectionExistsAsync(id);

            if (!shoeCollectionExists)
            {
                throw new ShoelessJoeNotFound(_entityNotFoundMessage);
            }

            var shoeCollection = await _context.ShoeCollections
                .Where(a => a.ShoeCollectionId == id)
                .Select(DataShoeCollectionExtension.GetFullShoeCollectionExpression(userId))
                .FirstOrDefaultAsync();

            shoeCollection.Shoes = await _context.Shoes
                .Select(DataShoeExtension.GetMultiExpression())
                .Where(s => s.ShoeCollection.ShoeCollectionId == shoeCollection.ShoeCollectionId).ToListAsync();

            shoeCollection.Files = await _context.Files
                .Select(DataFileExtension.GetMultiExpression())
                .Where(f => f.ShoeCollectionId == shoeCollection.ShoeCollectionId).ToListAsync();

            if (userId != shoeCollection.User.UserId)
            {
                shoeCollection.PurchaseId = await _context.Purchases.Where(a => a.PurchaseShoes.Any(b => b.Shoe.ShoeCollectionId == id) && a.BuyerId == userId).Select(a => a.PurchaseId).FirstAsync();
            }

            if (includeDropDowns.Value)
            {
                int manufacturerId = await _context.ShoeCollections
                    .Where(a => a.ShoeCollectionId == shoeCollection.ShoeCollectionId)
                    .Select(a => a.Model.ManufacturerId)
                    .FirstOrDefaultAsync();

                shoeCollection.ManufacturerDropDownList = await _context.Manufacturers.GetManufacturerDropDown(_configuration.GetStandardTakeValue());
                shoeCollection.ModelDropDownList = await _context.Models.GetModelDropDown(_configuration.GetStandardTakeValue(), manufacturerId);
            }

            return Mapper.MapShoeCollection(shoeCollection);
        }

        public async Task<CoreShoeCollection> UpdateAsync(CoreShoeCollection entity)
        {
            int userId = _httpContextAccessor.GetUserId();

            bool isAdmin = await _context.UserRoles.UserIsAdminAsync(userId);

            bool shoeCollectionExists;

            if (isAdmin)
            {
                shoeCollectionExists = await _context.ShoeCollections.ShoeCollectionExistsAsync(entity.ShoeCollectionId);
            }
            else
            {
                shoeCollectionExists = await _context.ShoeCollections.ShoeCollectionExistsAsync(entity.ShoeCollectionId, userId);
            }

            if (!shoeCollectionExists)
            {
                throw new ShoelessJoeNotFound(_entityNotFoundMessage);
            }

            var shoeCollection = await _context.ShoeCollections.FindAsync(entity.ShoeCollectionId);

            var changes = new List<string>();
            var totalChanges = new List<string>();

            if (shoeCollection.IsActive != entity.IsActive)
            {
                changes.Add(_configuration.CreateActvityMessage(nameof(entity.IsActive), shoeCollection.IsActive, entity.IsActive));
                shoeCollection.IsActive = entity.IsActive;
            }

            if (shoeCollection.ModelId != entity.Model.ModelId)
            {
                if (!await _context.Models.ModelExistsAsync(entity.Model.ModelId))
                {
                    throw new ShoelessJoeNotFound(_configuration.GetModelNotFoundMessage());
                }

                string oldModelName = await _context.Models.GetModelNameById(shoeCollection.ModelId);
                string newModelName = await _context.Models.GetModelNameById(entity.Model.ModelId);

                shoeCollection.ModelId = entity.Model.ModelId;
                changes.Add(_configuration.CreateActvityMessage(nameof(entity.Model), oldModelName, newModelName));
            }

            if (shoeCollection.UserId != entity.User.UserId)
            {
                bool userExists;

                if (!_httpContextAccessor.IdMatchesUserId(entity.User.UserId, isAdmin))
                {
                    throw new ShoelessJoeUnauthroized(_configuration.GetUnauthorizedMessage());
                }

                if (!await _context.Users.ExistsByIdAsync(entity.User.UserId))
                {
                    throw new ShoelessJoeNotFound(_configuration.GetUserNotFoundMessage());
                }
                string oldUserName = await _context.Users.GetFullNameByUserId(shoeCollection.UserId);
                string newUserName = await _context.Users.GetFullNameByUserId(entity.User.UserId);
                shoeCollection.UserId = entity.User.UserId;
                changes.Add(_configuration.CreateActvityMessage(nameof(entity.User), oldUserName, newUserName));
            }

            if (shoeCollection.NickName != entity.NickName)
            {
                if (await _context.ShoeCollections.ShoeCollectionExistsAsync(entity.NickName, entity.User.UserId, shoeCollection.ShoeCollectionId))
                {
                    throw new ApplicationException(_configuration.GetNickNameExistsMessage());
                }

                changes.Add(_configuration.CreateActvityMessage(nameof(entity.NickName), shoeCollection.NickName, entity.NickName));
                shoeCollection.NickName = entity.NickName;
            }


            //Shoe updates
            var dataShoes = await _context.Shoes.Where(s => s.ShoeCollectionId == shoeCollection.ShoeCollectionId).ToListAsync();
            var formDataShoes = new List<Shoe>();

            if (entity.Shoes != null)
            {
                for (int i = 0; i < entity.Shoes.Count; i++)
                {
                    formDataShoes.Add(Mapper.MapShoe(entity.Shoes[i]));
                }
            }

            var shoesToAdded = dataShoes.ExceptBy(formDataShoes.Select(a => a.ShoeId), shoe => shoe.ShoeId).ToList();
            var shoesToRemoved = formDataShoes.ExceptBy(dataShoes.Select(a => a.ShoeId), shoe => shoe.ShoeId).ToList();

            if (shoesToAdded.Count > 0)
            {
                await _context.Shoes.AddRangeAsync(shoesToAdded);

                int maxCountShoes = await _context.Shoes.Where(s => s.ShoeCollectionId == shoeCollection.ShoeCollectionId).CountAsync();

                for (int i = 0; i < shoesToAdded.Count; i++)
                {
                    var shoe = shoesToAdded[i];
                    int shoeCount = await _context.Shoes.GetShoeCountByUserAsync(shoeCollection.UserId);

                    if (string.IsNullOrEmpty(shoe.NickName))
                    {
                        shoeCount += 1;
                        shoe.NickName = $"{Tables.Shoe} {shoeCount}";
                    }
                    else if (await _context.Shoes.ShoeExistsAsync(shoe.NickName, shoeCollection.User.UserId))
                    {
                        throw new ApplicationException(_configuration.GetNickNameExistsMessage());
                    }

                    changes.Add($"{Tables.Shoe} {shoe.NickName} {_configuration["GlobalApplicationOKMessages:EntityCreatedMessage"]}");
                }

            }

            if (shoesToRemoved.Count > 0)
            {
                var shoeIds = shoesToRemoved.OrderBy(b => b.ShoeId).Select(s => s.ShoeId).ToList();

                if (shoeIds.Count > 0)
                {
                    var dataShoeIds = await _context.Shoes.OrderBy(b => b.ShoeId).Where(s => shoeIds.Contains(s.ShoeId)).Select(s => s.ShoeId).ToListAsync();

                    if (!dataShoeIds.SequenceEqual(shoeIds))
                    {
                        throw new ShoelessJoeNotFound(_configuration.GetIdsNotFoundMessage(shoeIds));
                    }
                }

                for (int i = 0; i < shoesToRemoved.Count; i++)
                {
                    var shoe = shoesToRemoved[i];

                    shoe.IsActive = false;

                    changes.Add($"{Tables.Shoe} {_configuration["GlobalApplicationOKMessages:EntityDeletedMessage"]}");
                }
            }

            var shoesToUpdated = dataShoes.IntersectBy(formDataShoes.Select(a => a.ShoeId), shoe => shoe.ShoeId).ToList();

            if (shoesToUpdated.Count > 0)
            {
                for (int i = 0; i < shoesToUpdated.Count; i++)
                {
                    var shoe = shoesToUpdated[i];
                    var formShoe = formDataShoes.FirstOrDefault(s => s.ShoeId == shoe.ShoeId);

                    var shoeUpdates = await DataShoeExtension.UpdateShoe(shoe, Mapper.MapShoe(formShoe), _configuration, _context, changes);
                    totalChanges.AddRange(shoeUpdates);

                    if (shoeUpdates.Count > 0)
                    {
                        var shoeActivity = Mapper.MapActivity(shoeUpdates, null, null, null, null, null, shoe.ShoeId);

                        await _context.Activities.AddAsync(shoeActivity);
                    }
                }
            }


            //File updates
            var dataFiles = await _context.Files.Where(f => f.ShoeCollectionId == shoeCollection.ShoeCollectionId).ToListAsync();
            var formDataFiles = new List<DataModels.File>();

            if (entity.Files != null)
            {
                for (int i = 0; i < entity.Files.Count; i++)
                {
                    formDataFiles.Add(Mapper.MapFile(entity.Files[i]));
                }
            }

            var filesToAdded = dataFiles.ExceptBy(formDataFiles.Select(a => a.FileId), file => file.FileId).ToList();
            var filesToRemoved = formDataFiles.ExceptBy(dataFiles.Select(a => a.FileId), file => file.FileId).ToList();

            if (filesToAdded.Count > 0)
            {
                await _context.Files.AddRangeAsync(filesToAdded);

                for (int i = 0; i < filesToAdded.Count; i++)
                {
                    var file = filesToAdded[i];

                    changes.Add($"{Tables.File} {file.FileName} {_configuration["GlobalApplicationOKMessages:EntityCreatedMessage"]}");
                }

            }

            if (filesToRemoved.Count > 0)
            {
                var fileIds = filesToRemoved.OrderBy(b => b.FileId).Select(s => s.FileId).ToList();

                if (fileIds.Count > 0)
                {
                    var dataFileIds = await _context.Files.OrderBy(b => b.FileId).Where(s => fileIds.Contains(s.FileId)).Select(s => s.FileId).ToListAsync();

                    if (!dataFileIds.SequenceEqual(fileIds))
                    {
                        throw new ShoelessJoeNotFound(_configuration.GetIdsNotFoundMessage(fileIds));
                    }
                }

                for (int i = 0; i < filesToRemoved.Count; i++)
                {
                    var file = filesToRemoved[i];

                    file.IsActive = false;

                    changes.Add($"{Tables.File} {_configuration["GlobalApplicationOKMessages:EntityDeletedMessage"]}");
                }
            }

            var filesToUpdated = dataFiles.IntersectBy(formDataFiles.Select(a => a.FileId), file => file.FileId).ToList();

            for (int i = 0; i < filesToUpdated.Count; i++)
            {
                var entityFile = entity.Files.FirstOrDefault(f => f.FileId == filesToUpdated[i].FileId);
                var dataFile = dataFiles.FirstOrDefault(f => f.FileId == filesToUpdated[i].FileId);
                var fileUpdates = await DataFileExtension.UpdateFileAsync(isAdmin, userId, _context, entityFile, dataFile, _entityNotFoundMessage, _configuration);
                totalChanges.AddRange(fileUpdates);

                if (fileUpdates.Count > 0)
                {
                    var fileActivity = Mapper.MapActivity(fileUpdates, null, null, null, null, null, null, null, dataFile.FileId);
                    await _context.Activities.AddAsync(fileActivity);
                }
            }

            if (totalChanges.Count > 0)
            {
                if (changes.Count > 0)
                {
                    var activity = Mapper.MapActivity(changes, null, null, null, null, null, null, shoeCollection.ShoeCollectionId);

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

            bool shoeCollectionExists;

            if (isAdmin)
            {
                shoeCollectionExists = await _context.ShoeCollections.ShoeCollectionExistsAsync(id);
            }
            else
            {
                shoeCollectionExists = await _context.ShoeCollections.ShoeCollectionExistsAsync(id, userId);
            }

            if (!shoeCollectionExists)
            {
                throw new ShoelessJoeNotFound(_entityNotFoundMessage);
            }

            var shoeCollection = await _context.ShoeCollections.FindAsync(id);

            if (!shoeCollection.IsActive)
            {
                throw new ApplicationException(_configuration.GetShoeCollectionMarkedInactiveMessage());
            }

            shoeCollection.IsActive = false;

            var changes = new List<string>
            {
                _configuration.CreateActvityMessage(nameof(shoeCollection.IsActive), true, false)
            };

            var activity = Mapper.MapActivity(changes, null, null, null, null, null, null, id);

            await _context.Activities.AddAsync(activity);

            await SaveAsync();

            return _configuration.GetShoeCollectionDeletedOKMessage();
        }
        #endregion
    }
}
