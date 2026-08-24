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
    /// Service for handling shoe related database operations. This service will handle all shoe related database operations and will be used by the ShoeController. It will also handle all shoe related business logic and will be used by the ShoeController to return appropriate responses to the client.
    /// </summary>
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
            bool isAdmin = await _context.UserRoles.UserIsAdminAsync(_httpContextAccessor.GetUserId());

            int userId = entity.ShoeCollection.User.UserId;

            if (!_httpContextAccessor.IdMatchesUserId(userId, isAdmin))
            {
                throw new UnauthorizedAccessException(_configuration.GetUnauthorizedMessage());
            }

            int? shoeCollectionId = await _context.ShoeCollections.GetShoeCollectionIdAsync(entity.ShoeCollection.Model.ModelId, userId);

            bool exists;

            if (shoeCollectionId.HasValue)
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

            var shoe = Mapper.MapShoe(entity);

            if (!shoe.IsActive)
            {
                shoe.IsActive = true;
            }

            if (string.IsNullOrEmpty(shoe.NickName))
            {
                shoe.NickName = await _context.Shoes.GetNewNickNameAsync(entity.ShoeCollection.User.UserId);
            }
            else if (await _context.Shoes.ShoeExistsAsync(shoe.NickName, shoe.ShoeCollection.UserId))
            {
                throw new ApplicationException(_configuration.GetNickNameExistsMessage());
            }

            await _context.Shoes.AddAsync(shoe);
            await SaveAsync();

            entity.ShoeId = shoe.ShoeId;
            entity.Message = _entityCreatedMessage;

            return entity;
        }

        public Task<Tuple<List<CoreShoe>, List<int>>> GetAllAsync(BaseParameters parameters)
        {
            return GetAllAsync(parameters as ShoeParameters);
        }

        public async Task<Tuple<List<CoreShoe>, List<int>>> GetAllAsync(ShoeParameters shoeParameters)
        {
            int currentUserId = _httpContextAccessor.GetUserId();

            bool isAdmin = await _context.UserRoles.UserIsAdminAsync(currentUserId);

            ConfigureIndex(shoeParameters.Index);

            IQueryable<Shoe> query = _context.Shoes.AsNoTracking();

            if (!string.IsNullOrEmpty(shoeParameters.Search))
            {
                shoeParameters.Search = shoeParameters.Search.ToLower().Trim();

#pragma warning disable
                query = query.Where(a => a.FootOption.Name.ToLower().Contains(shoeParameters.Search) || a.Size.ToString().Contains(shoeParameters.Search)
                || a.ShoeCollection.Model.Name.ToLower().Contains(shoeParameters.Search) || a.ShoeCollection.Model.Manufacturer.ManufacturerName.ToLower().Contains(shoeParameters.Search));
#pragma warning restore
            }

            if (shoeParameters.ShoeCollectionId.HasValue)
            {
                if (!isAdmin && !await _context.ShoeCollections.ShoeCollectionExistsAsync(shoeParameters.ShoeCollectionId.Value, currentUserId))
                {
                    throw new UnauthorizedAccessException(_configuration.GetUnauthorizedMessage());
                }

                query = query.Where(a => a.ShoeCollectionId == shoeParameters.ShoeCollectionId.Value);
            }

            if (shoeParameters.IsActive.HasValue)
            {
                query = query.Where(a => a.IsActive == shoeParameters.IsActive.Value);
            }

            if (shoeParameters.FootOptionId.HasValue)
            {
                query = query.Where(a => a.FootOptionId == shoeParameters.FootOptionId.Value);
            }

            if (shoeParameters.UserId.HasValue)
            {
                if (!_httpContextAccessor.IdMatchesUserId(shoeParameters.UserId.Value, isAdmin))
                {
                    throw new UnauthorizedAccessException(_configuration.GetUnauthorizedMessage());
                }

                query = query.Where(a => a.ShoeCollection.UserId == shoeParameters.UserId.Value);
            }


            if (shoeParameters.DateCreated.HasValue)
            {
                query = query.Where(a => a.DateCreated.Date == shoeParameters.DateCreated.Value.Date);
            }

            var shoes = await query
                .Select(DataShoeExtension.GetMultiExpression())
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

            List<int> pages = null;

            pages = await TablesExtension<Shoe>.GetIndexesAsync(pages, shoeParameters, query, _configuration);

            return new Tuple<List<CoreShoe>, List<int>>(coreShoes, pages);
        }

        public Task<CoreShoe> GetByIdAsync(int id)
        {
            return GetByIdAsync(id, null);
        }

        public async Task<CoreShoe> GetByIdAsync(int id, bool? includeDropDowns = null)
        {
            if (!includeDropDowns.HasValue)
            {
                includeDropDowns = false;
            }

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
                .AsNoTracking()
                .Where(s => s.ShoeId == id)
                .Select(DataShoeExtension.GetFullShoe())
                .FirstOrDefaultAsync();

            if (includeDropDowns.Value)
            {
                shoe.FootOptionDropDown = await _context.FootOptions.GetFootOptionDropDown(_configuration.GetStandardTakeValue());
                shoe.ShoeCollectionDropDown = await _context.ShoeCollections.GetShoeCollectionDropDown(_configuration.GetStandardTakeValue(), shoe.ShoeCollection.User.UserId);
            }

            return Mapper.MapShoe(shoe);
        }

        public async Task<CoreShoe> UpdateAsync(CoreShoe entity)
        {
            int userId = _httpContextAccessor.GetUserId();

            bool isAdmin = await _context.UserRoles.UserIsAdminAsync(userId);

            bool shoeExists;

            if (!_httpContextAccessor.IdMatchesUserId(entity.ShoeCollection.User.UserId, isAdmin))
            {
                throw new ShoelessJoeUnauthroized(_configuration.GetUnauthorizedMessage());
            }

            if (!isAdmin)
            {
                shoeExists = await _context.Shoes.ShoeExistsAsync(entity.ShoeId, entity.ShoeCollection.User.UserId);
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

            var ShoeUpdaes = await DataShoeExtension.UpdateShoe(shoe, entity, _configuration, _context, changes);

            changes.AddRange(ShoeUpdaes);

            if (shoe.ShoeCollectionId != entity.ShoeCollection.ShoeCollectionId)
            {
                bool shoeCollectionExists;


                if (isAdmin)
                {
                    shoeCollectionExists = await _context.ShoeCollections.ShoeCollectionExistsAsync(entity.ShoeCollection.ShoeCollectionId);
                }
                else
                {
                    shoeCollectionExists = await _context.ShoeCollections.ShoeCollectionExistsAsync(entity.ShoeCollection.ShoeCollectionId, entity.ShoeCollection.User.UserId);
                }

                if (!shoeCollectionExists)
                {
                    throw new ShoelessJoeNotFound(_configuration.GetShoeCollectionNotFoundMessage());
                }

                shoe.ShoeCollectionId = entity.ShoeCollection.ShoeCollectionId;
                changes.Add(_configuration.CreateActvityMessage(nameof(entity.ShoeCollection), shoe.ShoeCollection.NickName, entity.ShoeCollection.NickName));
            }

            if (changes.Count > 0)
            {
                var activity = Mapper.MapActivity(changes, null, null, null, null, null, shoe.ShoeId);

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

            var dataShoe = await _context.Shoes.FindAsync(id);

            if (!dataShoe.IsActive)
            {
                throw new ApplicationException(_configuration.GetShoeMarkedInactiveMessage());
            }

            dataShoe.IsActive = false;

            var changes = new List<string>
            {
                _configuration.CreateActvityMessage(nameof(dataShoe.IsActive), true, false)
            };

            var activity = Mapper.MapActivity(changes, null, null, null, null, null, id);

            await _context.Activities.AddAsync(activity);

            await SaveAsync();

            return _configuration.GetShoeDeletedOKMessage();
        }
        #endregion
    }
}
