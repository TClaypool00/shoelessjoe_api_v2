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
    /// The PurchaseShoeService class provides methods for managing the relationship between purchases and shoes in the Shoeless Joe application. It allows for creating, retrieving, and updating purchase-shoe associations while ensuring that appropriate permissions and validations are in place. This service interacts with the database context to perform CRUD operations and uses configuration settings for standardized messages and behavior.
    /// </summary>
    public class PurchaseShoeService : ServiceHelper, IPurchaseShoeService
    {
        #region Constructors
        public PurchaseShoeService(ShoelessJoeDbContext context, IConfiguration configuration, IHttpContextAccessor httpContextAccessor) : base(context, configuration, httpContextAccessor)
        {
            _noEntitiesFoundMessage = _configuration.GetNoPurchaseShoesFoundMessage();
            _entityNotFoundMessage = _configuration.GetPurchaseShoeNotFoundMessage();
            _entityCreatedMessage = _configuration.GetPurchaseShoeCreatedMessage();
            _entityUpdatedMessage = _configuration.GetPurchaseShoeUpdatedMessage();
            _entityAlreadyExistsMessage = _configuration.GetPurchaseShoeAlreadyExistsMessage();
        }
        #endregion

        #region Public Methods
        public async Task<CorePurchaseShoe> CreateAsync(CorePurchaseShoe entity)
        {
            int userId = _httpContextAccessor.GetUserId();

            bool isAdmin = await _context.UserRoles.UserIsAdminAsync(userId);

            if (!_httpContextAccessor.IdMatchesUserId(entity.Purchase.Buyer.UserId, isAdmin))
            {
                throw new ShoelessJoeUnauthroized(_configuration.GetUnauthorizedMessage());
            }

            if (await _context.PurchaseShoes.PurchaseShoeExistsAsync(entity.Purchase.PurchaseId, entity.Shoe.ShoeId))
            {
                throw new ApplicationException(_entityAlreadyExistsMessage);
            }

            bool purchaseExists;

            if (isAdmin)
            {
                purchaseExists = await _context.Purchases.PurchaseExistsAsync(entity.PurchaseId);
            }
            else
            {
                purchaseExists = await _context.Purchases.PurchaseExistsAsync(entity.PurchaseId, userId);
            }

            if (!purchaseExists)
            {
                throw new ShoelessJoeNotFound(_configuration.GetPurchaseNotFoundMessage());
            }

            bool shoeExists;

            if (isAdmin)
            {
                shoeExists = await _context.Shoes.ShoeExistsAsync(entity.ShoeId);
            }
            else
            {
                shoeExists = await _context.Shoes.ShoeExistsAsync(entity.ShoeId, userId);
            }

            if (!shoeExists)
            {
                throw new ShoelessJoeNotFound(_configuration.GetShoeNotFoundMessage());
            }

            var purchaseShoe = Mapper.MapPurchaseShoe(entity);

            if (!purchaseShoe.IsActive)
            {
                purchaseShoe.IsActive = true;
            }

            if (string.IsNullOrEmpty(purchaseShoe.NicName))
            {
                int purchaseShoeCount = await _context.PurchaseShoes.CountAsync(a => a.Purchase.BuyerId == a.Purchase.BuyerId);
                purchaseShoe.NicName = $"{Tables.PurchaseShoe} {purchaseShoeCount}";
            }
            else if (await _context.PurchaseShoes.PurchaseShoeExistsAsync(purchaseShoe.NicName, purchaseShoe.Purchase.BuyerId))
            {
                throw new ApplicationException("Nickname already exists");
            }

            await _context.PurchaseShoes.AddAsync(purchaseShoe);

            await SaveAsync();

            entity.PurchaseShoeId = purchaseShoe.PurchaseShoeId;
            entity.DateCreated = purchaseShoe.DateCreated;
            entity.Message = _entityCreatedMessage;

            return entity;
        }

        public async Task<Tuple<List<CorePurchaseShoe>, List<int>>> GetAllAsync(PurchaseShoeParameters parameters)
        {
            int currentUserId = _httpContextAccessor.GetUserId();
            bool isAdmin = await _context.UserRoles.UserIsAdminAsync(currentUserId);

            ConfigureIndex(parameters.Index);

            IQueryable<PurchaseShoe> query = _context.PurchaseShoes;

            if (!string.IsNullOrEmpty(parameters.Search))
            {
                parameters.Search = parameters.Search.ToLower().Trim();

                query = query.Where(a => a.DateCreated.ToShortDateString().Contains(parameters.Search) || a.Purchase.Buyer.FirstName.ToLower().Trim().Contains(parameters.Search) || a.Purchase.Buyer.LastName.ToLower().Trim().Contains(parameters.Search) || a.Shoe.Size.ToString().Contains(parameters.Search) || a.Shoe.FootOption.Name.ToLower().Trim().Contains(parameters.Search));
            }

            if (parameters.IsActive.HasValue)
            {
                if (!isAdmin && !parameters.PurchaseId.HasValue && !parameters.ShoeId.HasValue && !parameters.UserId.HasValue)
                {
                    throw new ShoelessJoeUnauthroized(_configuration.GetUnauthorizedMessage());
                }

                query = query.Where(a => a.IsActive == parameters.IsActive.Value);
            }

            if (parameters.DateCreated.HasValue)
            {
                query = query.Where(a => a.DateCreated.Date == parameters.DateCreated.Value.Date);
            }

            if (parameters.PurchaseId.HasValue)
            {
                if (!isAdmin && !await _context.Purchases.PurchaseExistsAsync(parameters.PurchaseId.Value, currentUserId))
                {
                    throw new ShoelessJoeUnauthroized(_configuration.GetUnauthorizedMessage());
                }

                query = query.Where(a => a.PurchaseId == parameters.PurchaseId.Value);
            }

            if (parameters.ShoeId.HasValue)
            {
                if (!isAdmin && !await _context.Shoes.ShoeExistsAsync(parameters.ShoeId.Value, currentUserId))
                {
                    throw new ShoelessJoeUnauthroized(_configuration.GetUnauthorizedMessage());
                }

                query = query.Where(a => a.ShoeId == parameters.ShoeId.Value);
            }

            if (parameters.UserId.HasValue)
            {
                if (!_httpContextAccessor.IdMatchesUserId(parameters.UserId.Value, isAdmin))
                {
                    throw new ShoelessJoeUnauthroized(_configuration.GetUnauthorizedMessage());
                }

                query = query.Where(a => a.Purchase.BuyerId == parameters.UserId.Value || a.Shoe.ShoeCollection.UserId == parameters.UserId.Value);
            }

            var purchaseShoes = await query
                .Select(DataPurchaseShoeExtension.GetMultiExpressions())
                .Take(_configuration.GetStandardTakeValue())
                .Skip(_index)
                .ToListAsync();

            if (purchaseShoes.Count == 0)
            {
                throw new ShoelessJoeNotFound(_noEntitiesFoundMessage);
            }

            var corePurchaseShoes = new List<CorePurchaseShoe>();

            for (int i = 0; i < purchaseShoes.Count; i++)
            {
                corePurchaseShoes.Add(Mapper.MapPurchaseShoe(purchaseShoes[i]));
            }

            List<int> pages = null;

            pages = await TablesExtension<PurchaseShoe>.GetIndexesAsync(pages, parameters, query, _configuration);

            return new Tuple<List<CorePurchaseShoe>, List<int>>(corePurchaseShoes, pages);
        }

        public Task<Tuple<List<CorePurchaseShoe>, List<int>>> GetAllAsync(BaseParameters parameters)
        {
            return GetAllAsync(parameters as PurchaseShoeParameters);
        }

        public async Task<CorePurchaseShoe> GetByIdAsync(int id)
        {
            int userId = _httpContextAccessor.GetUserId();

            bool isAdmin = await _context.UserRoles.UserIsAdminAsync(userId);

            bool purchaseShoeExists;

            if (isAdmin)
            {
                purchaseShoeExists = await _context.PurchaseShoes.PurchaseShoeExistsAsync(id);
            }
            else
            {
                purchaseShoeExists = await _context.PurchaseShoes.PurchaseShoeExistsAsync(id, userId);
            }

            if (!purchaseShoeExists)
            {
                throw new ShoelessJoeNotFound(_configuration.GetPurchaseShoeNotFoundMessage());
            }

            var purchaseShoe = await _context.PurchaseShoes
                .Select(DataPurchaseShoeExtension.GetSingleExpressions())
                .Where(a => a.PurchaseShoeId == id)
                .FirstOrDefaultAsync();

            return Mapper.MapPurchaseShoe(purchaseShoe);
        }

        public async Task<CorePurchaseShoe> UpdateAsync(CorePurchaseShoe entity)
        {
            int userId = _httpContextAccessor.GetUserId();

            bool isAdmin = await _context.UserRoles.UserIsAdminAsync(userId);

            bool purchaseShoeExists;

            if (isAdmin)
            {
                purchaseShoeExists = await _context.PurchaseShoes.PurchaseShoeExistsAsync(entity.PurchaseShoeId);
            }
            else
            {
                purchaseShoeExists = await _context.PurchaseShoes.PurchaseShoeExistsAsync(entity.PurchaseShoeId, userId);
            }

            if (!purchaseShoeExists)
            {
                throw new ShoelessJoeNotFound(_configuration.GetPurchaseShoeNotFoundMessage());
            }

            if (await _context.PurchaseShoes.PurchaseShoeExistsAsync(entity.PurchaseId, entity.ShoeId, entity.PurchaseShoeId))
            {
                throw new ApplicationException(_entityAlreadyExistsMessage);
            }

            var dataPurchaseShoe = await _context.PurchaseShoes.FindAsync(entity.PurchaseShoeId);
            var changes = new List<string>();

            if (dataPurchaseShoe.IsActive != entity.IsActive)
            {
                changes.Add(_configuration.CreateActvityMessage(nameof(dataPurchaseShoe.IsActive), dataPurchaseShoe.IsActive, entity.IsActive));

                dataPurchaseShoe.IsActive = entity.IsActive;
            }

            if (!string.IsNullOrEmpty(entity.NickName) && entity.NickName != dataPurchaseShoe.NicName)
            {
                if (await _context.PurchaseShoes.PurchaseShoeExistsAsync(entity.NickName, dataPurchaseShoe.Purchase.BuyerId, entity.PurchaseShoeId))
                {
                    throw new ApplicationException(_configuration.GetNickNameExistsMessage());
                }

                changes.Add(_configuration.CreateActvityMessage(nameof(dataPurchaseShoe.NicName), dataPurchaseShoe.NicName, entity.NickName));
                dataPurchaseShoe.NicName = entity.NickName;
            }

            if (dataPurchaseShoe.PurchaseId != entity.Purchase.PurchaseId)
            {
                bool purchaseExists;

                if (isAdmin)
                {
                    purchaseExists = await _context.Purchases.PurchaseExistsAsync(entity.Purchase.PurchaseId);
                }
                else
                {
                    purchaseExists = await _context.Purchases.PurchaseExistsAsync(entity.Purchase.PurchaseId, userId);
                }

                if (!purchaseExists)
                {
                    throw new ShoelessJoeNotFound(_configuration.GetPurchaseNotFoundMessage());
                }

                changes.Add(_configuration.CreateActvityMessage(nameof(dataPurchaseShoe.Purchase), dataPurchaseShoe.PurchaseId, entity.Purchase.PurchaseId));
                dataPurchaseShoe.PurchaseId = entity.Purchase.PurchaseId;
            }

            if (dataPurchaseShoe.ShoeId != entity.Shoe.ShoeId)
            {
                bool shoeExists;
                if (isAdmin)
                {
                    shoeExists = await _context.Shoes.ShoeExistsAsync(entity.Shoe.ShoeId);
                }
                else
                {
                    shoeExists = await _context.Shoes.ShoeExistsAsync(entity.Shoe.ShoeId, userId);
                }
                if (!shoeExists)
                {
                    throw new ShoelessJoeNotFound(_configuration.GetShoeNotFoundMessage());
                }
                changes.Add(_configuration.CreateActvityMessage(nameof(dataPurchaseShoe.Shoe), dataPurchaseShoe.ShoeId, entity.Shoe.ShoeId));
                dataPurchaseShoe.ShoeId = entity.Shoe.ShoeId;
            }

            if (changes.Count > 0)
            {
                var activity = Mapper.MapActivity(changes, null, null, null, null, null, null, null, null, null, null, null, dataPurchaseShoe.PurchaseShoeId);

                await _context.Activities.AddAsync(activity);

                await SaveAsync();
            }

            entity.Message = _entityUpdatedMessage;

            return entity;
        }

        public async Task<string> UpdateInPurchaseAsync(int id, bool inPurchase)
        {
            int userId = _httpContextAccessor.GetUserId();

            bool isAdmin = await _context.UserRoles.UserIsAdminAsync(userId);

            bool purchaseShoeExists;

            if (isAdmin)
            {
                purchaseShoeExists = await _context.PurchaseShoes.PurchaseShoeExistsAsync(id);
            }
            else
            {
                purchaseShoeExists = await _context.PurchaseShoes.PurchaseShoeExistsAsync(id, userId);
            }

            if (!purchaseShoeExists)
            {
                throw new ShoelessJoeNotFound(_configuration.GetPurchaseShoeNotFoundMessage());
            }

            var purchaseShoe = await _context.PurchaseShoes.FirstOrDefaultAsync(a => a.PurchaseShoeId == id);

            purchaseShoe.InPurchase = inPurchase;

            await SaveAsync();

            //TODO: Remove hard-coded value
            return "Shoe has been updated!";
        }

        public async Task<string> DeleteAsync(int id)
        {
            int userId = _httpContextAccessor.GetUserId();

            bool isAdmin = await _context.UserRoles.UserIsAdminAsync(userId);

            bool purchaseShoeExists;

            if (isAdmin)
            {
                purchaseShoeExists = await _context.PurchaseShoes.PurchaseShoeExistsAsync(id);
            }
            else
            {
                purchaseShoeExists = await _context.PurchaseShoes.PurchaseShoeExistsAsync(id, userId);
            }

            if (!purchaseShoeExists)
            {
                throw new ShoelessJoeNotFound(_configuration.GetPurchaseShoeNotFoundMessage());
            }

            var dataPurchaseShoe = await _context.PurchaseShoes.FindAsync(id);

            if (!dataPurchaseShoe.IsActive)
            {
                throw new ApplicationException(_configuration.GetPurchaseShoeMakredInActiveMessage());
            }

            var changes = new List<string>
            {
                _configuration.CreateActvityMessage(nameof(dataPurchaseShoe.IsActive), true, false)
            };

            var activity = Mapper.MapActivity(changes, null, null, null, null, null, null, null, null, null, null, null, id);

            await _context.Activities.AddAsync(activity);

            await SaveAsync();

            return _configuration.GetPurchaseShoeDeletedOKMessage();
        }
        #endregion
    }
}
