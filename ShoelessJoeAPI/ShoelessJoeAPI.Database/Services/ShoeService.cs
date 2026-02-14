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
    public class ShoeService : ServiceHelper, IShoeService
    {
        #region Constructors
        public ShoeService(ShoelessJoeDbContext context, IConfiguration configuration, IHttpContextAccessor httpContextAccessor) : base(context, configuration, httpContextAccessor)
        {
            _noEntitiesFoundMessage = _configuration.GetNoShoesFoundMessage();
            _entityNotFoundMessage = _configuration.GetShoeNotFoundMessage();
            _entityCreatedMessage = _configuration.GetShoeCreatedMessage();
            _entityUpdatedMessage = _configuration.GetShoeUpdatedMessage();
            _entityAlreadyExistsMessage = _configuration.GetShoeAlreadyExistsMessage();
        }
        #endregion

        #region Public Methods
        public async Task<CoreShoe> CreateAsync(CoreShoe entity)
        {
            int userId = entity.ShoeCollection.User.UserId;

            if (!_httpContextAccessor.IdMatchesUserId(userId))
            {
                throw new UnauthorizedAccessException(_configuration.GetUnauthorizedMessage());
            }

            int shoeCollectionId = await _context.ShoeCollections.GetShoeCollectionIdAsync(entity.ShoeCollection.Model.ModelId, userId);

            bool exists;

            if (shoeCollectionId != 0)
            {
                exists = await _context.Shoes.ShoeExistsAsync(entity.Size, entity.FootOption.FootOptionId, shoeCollectionId);
            }
            else
            {
                exists = await _context.Shoes.ShoeExistsAsync(entity.Size, entity.FootOption.FootOptionId);
            }

            if (exists)
            {
                throw new ApplicationException(_entityAlreadyExistsMessage);
            }

            var dataShoe = Mapper.MapShoe(entity);
            
            await _context.Shoes.AddAsync(dataShoe);
            await SaveAsync();

            entity.ShoeId = dataShoe.ShoeId;

            return entity;
        }

        public Task<List<CoreShoe>> GetAllAsync(int? index = null)
        {
            return GetAllAsync(index, null);
        }

        public Task<List<CoreShoe>> GetAllAsync(int? index = null, string search = null)
        {
            return GetAllAsync(index, search, null);
        }

        public Task<List<CoreShoe>> GetAllAsync(int? index = null, string search = null, bool? isActive = null)
        {
            return GetAllAsync(index, search, isActive, null);
        }

        public async Task<List<CoreShoe>> GetAllAsync(int? index = null, string search = null, bool? isActive = null, int? shoeCollectionId = null, int? footOptionId = null, int? userId = null, DateTime? dateCreated = null)
        {
            int currentUserId = _httpContextAccessor.GetUserId();

            bool isAdmin = await _context.UserRoles.UserIsAdminAsync(currentUserId);

            ConfigureIndex(index);

            IQueryable<Shoe> query = _context.Shoes;

            if (!string.IsNullOrEmpty(search))
            {
                search = search.ToLower().Trim();

#pragma warning disable
                query = query.Where(a => a.FootOption.Name.ToLower().Contains(search) || a.Size.ToString().Contains(search)
                || a.ShoeCollection.Model.Name.ToLower().Contains(search) || a.ShoeCollection.Model.Manufacturer.ManufacturerName.ToLower().Contains(search));
#pragma warning restore
            }

            if (shoeCollectionId.HasValue)
            {
                if (!isAdmin && !await _context.ShoeCollections.ShoeCollectionExistsAsync(shoeCollectionId.Value, currentUserId))
                {
                    throw new UnauthorizedAccessException(_configuration.GetUnauthorizedMessage());
                }

                query = query.Where(a => a.ShoeCollectionId == shoeCollectionId.Value);
            }

            if (isActive.HasValue)
            {
                query = query.Where(a => a.IsActive == isActive.Value);
            }

            if (footOptionId.HasValue)
            {
                query = query.Where(a => a.FootOptionId == footOptionId.Value);
            }

            if (userId.HasValue)
            {
                if (!_httpContextAccessor.IdMatchesUserId(userId.Value, isAdmin))
                {
                    throw new UnauthorizedAccessException(_configuration.GetUnauthorizedMessage());
                }

                query = query.Where(a => a.ShoeCollection.UserId == userId.Value);
            }

            //TODO: Find a way to only pull the date part of the DateCreated column in the query instead of pulling the entire column and comparing the date parts in memory. Put this in a extension method for DateTime
            if (dateCreated.HasValue)
            {
                query = query.Where(a => a.DateCreated.Date == dateCreated.Value.Date);
            }

            var shoes = await query
                .Take(_configuration.GetStandardTakeValue())
                .Skip(_index)
                .ToListAsync();

            if (shoes.Count == 0)
            {
                throw new ShoelessJoeNotFound(_noEntitiesFoundMessage);
            }

            var coreShoes = new List<CoreShoe>();

            for (int i = 0; i < shoes.Count; i++)
            {
                coreShoes.Add(Mapper.MapShoe(shoes[i]));
            }

            return coreShoes;
        }

        public async Task<CoreShoe> GetByIdAsync(int id)
        {
            int userId = _httpContextAccessor.GetUserId();

            bool isAdmin = await _context.UserRoles.UserIsAdminAsync(userId);

            bool shoeExists;

            if (!isAdmin)
            {
                shoeExists = await _context.Shoes.ShoeExistsAsync(id, userId);
            }
            else
            {
                shoeExists = await _context.Shoes.ShoeExistsAsync(id);
            }

            if (!shoeExists)
            {
                throw new ShoelessJoeNotFound(_entityNotFoundMessage);
            }

            var shoe = await _context.Shoes
                .Where(s => s.ShoeId == id)
                .Select(DataShoeExtension.GetFullShoe())
                .FirstOrDefaultAsync();

            return Mapper.MapShoe(shoe);
        }

        public async Task<CoreShoe> UpdateAsync(CoreShoe entity)
        {
            int userId = _httpContextAccessor.GetUserId();

            bool isAdmin = await _context.UserRoles.UserIsAdminAsync(userId);

            bool shoeExists;

            if (!isAdmin)
            {
                shoeExists = await _context.Shoes.ShoeExistsAsync(entity.ShoeId, userId);
            }
            else
            {
                shoeExists = await _context.Shoes.ShoeExistsAsync(entity.ShoeId);
            }

            if (!shoeExists)
            {
                throw new ShoelessJoeNotFound(_entityNotFoundMessage);
            }
            if (await _context.Shoes.ShoeExistsAsync(entity.Size, entity.FootOption.FootOptionId, entity.ShoeCollection.ShoeCollectionId, entity.ShoeId))
            {
                throw new ApplicationException(_entityAlreadyExistsMessage);
            }

            var shoe = await _context.Shoes.FindAsync(entity.ShoeId);

            var changes = new List<string>();

            if (shoe.Size != entity.Size)
            {
                shoe.Size = entity.Size;
                changes.Add(_configuration.CreateActvityMessage(nameof(entity.Size), shoe.Size, entity.Size));
            }

            if (shoe.IsActive != entity.IsActive)
            {
                shoe.IsActive = entity.IsActive;
                changes.Add(_configuration.CreateActvityMessage(nameof(entity.IsActive), shoe.IsActive, entity.IsActive));
            }

            if (shoe.FootOptionId != entity.FootOption.FootOptionId)
            {
                if (!await _context.FootOptions.FootOptionExistsAsync(entity.FootOption.FootOptionId))
                {
                    throw new ShoelessJoeNotFound(_configuration.GetFootOptionNotFoundMessage());
                }

                string oldFootOptionName = await _context.FootOptions.GetNameByFootOptionId(shoe.FootOptionId);
                string newFootOptionName = await _context.FootOptions.GetNameByFootOptionId(entity.FootOption.FootOptionId);

                shoe.FootOptionId = entity.FootOption.FootOptionId;
                changes.Add(_configuration.CreateActvityMessage(nameof(entity.FootOption), oldFootOptionName, newFootOptionName));
            }

            if (shoe.ShoeCollectionId != entity.ShoeCollection.ShoeCollectionId)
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

                shoe.ShoeCollectionId = entity.ShoeCollection.ShoeCollectionId;
                changes.Add(_configuration.CreateActvityMessage(nameof(entity.ShoeCollection), shoe.ShoeCollection.GetShoeCollectionToString(), entity.ShoeCollection.GetShoeCollectionToString()));
            }

            if (changes.Count > 0)
            {
                var activity = Mapper.MapActivity(null, null, changes, null, null, null, shoe.ShoeId);

                await _context.Activities.AddAsync(activity);

                await SaveAsync();
            }

            return entity;
        }
        #endregion
    }
}
