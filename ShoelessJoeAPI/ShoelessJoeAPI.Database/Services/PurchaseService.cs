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
    /// The PurchaseService class provides methods for managing purchases in the Shoeless Joe application. It implements the IPurchaseService interface and extends the ServiceHelper class to utilize common functionality and properties. This service includes methods for creating, retrieving, and updating purchases, as well as handling related business logic such as validating user permissions and ensuring data integrity. The service interacts with the database context to perform CRUD operations on purchase entities and their related data.
    /// </summary>
    public class PurchaseService : ServiceHelper, IPurchaseService
    {
        #region Constructors
        public PurchaseService(ShoelessJoeDbContext context, IConfiguration configuration, IHttpContextAccessor httpContextAccessor) : base(context, configuration, httpContextAccessor)
        {
            _noEntitiesFoundMessage = _configuration.GetNoPurchasesFoundMessage();
            _entityNotFoundMessage = _configuration.GetPurchaseNotFoundMessage();
            _entityCreatedMessage = _configuration.GetPurchaseCreatedMessage();
            _entityUpdatedMessage = _configuration.GetPurchaseUpdatedMessage();
            _entityAlreadyExistsMessage = _configuration.GetPurchaseAlreadyExistsMessage();
        }
        #endregion

        #region Public Methods
        public async Task<CorePurchase> CreateAsync(CorePurchase entity)
        {
            int userId = _httpContextAccessor.GetUserId();

            bool isAdmin = await _context.UserRoles.UserIsAdminAsync(userId);


            if (!string.IsNullOrEmpty(entity.NickName) && await _context.Purchases.PurchaseExistsAsync(entity.NickName, entity.Buyer.UserId))
            {
                throw new ShoelessJoeApplicationException(_configuration.GetPurchaseAlreadyExistsMessage());
            }

            var purchase = Mapper.MapPurchase(entity);

            if (!_httpContextAccessor.IdMatchesUserId(purchase.BuyerId, isAdmin))
            {
                throw new ShoelessJoeUnauthroized(_configuration.GetUnauthorizedMessage());
            }

            if (string.IsNullOrEmpty(purchase.NicName))
            {
                int purchaseCount = await _context.Purchases.CountAsync(a => a.Buyer.UserId == entity.Buyer.UserId) + 1;

                purchase.NicName = $"{Tables.Purchase} {purchaseCount}";
            }
            else if (await _context.Purchases.PurchaseExistsAsync(entity.NickName, entity.Buyer.UserId))
            {
                throw new ShoelessJoeApplicationException(_configuration.GetNickNameExistsMessage());
            }

            if (purchase.PurchaseShoes != null)
            {
                for (int i = 0; i < purchase.PurchaseShoes.Count; i++)
                {
                    var purchaseShoe = purchase.PurchaseShoes[i];

                    if (string.IsNullOrEmpty(purchaseShoe.NicName))
                    {
                        purchaseShoe.NicName = $"{Tables.PurchaseShoe} {i + 1}";
                    }

                    if (!purchaseShoe.IsActive)
                    {
                        purchaseShoe.IsActive = true;
                    }
                }
            }

            var formShoeIds = purchase.PurchaseShoes.Select(a => a.ShoeId).ToList();

            var dataShoes = await _context.Shoes
                .Where(a => a.IsActive && formShoeIds.Contains(a.ShoeId))
                .ToListAsync();

            if (dataShoes.Count == 0)
            {
                throw new ShoelessJoeApplicationException(_configuration["TableErrorMessages:Shoe:OneShoeRequiredMessage"]);
            }

            var dataShoeIds = dataShoes.Select(a => a.ShoeId).ToList();

            var idsDoNotExists = dataShoeIds.Except(formShoeIds).ToList();

            if (idsDoNotExists.Count > 0)
            {
                throw new ShoelessJoeNotFound(_configuration.GetIdsNotFoundMessage(idsDoNotExists));
            }

            int buyerId = await _context.Shoes
                .Where(a => a.ShoeId == dataShoeIds.FirstOrDefault())
                .Select(a => a.ShoeCollection.UserId)
                .FirstOrDefaultAsync();

            if (buyerId == purchase.BuyerId)
            {
                throw new ShoelessJoeApplicationException(_configuration["TableErrorMessages:Shoe:BuyOwnShoesMessage"]);
            }

            var purchaseShoeIds = await _context.PurchaseShoes
                .Where(a => a.Purchase.BuyerId == purchase.BuyerId && formShoeIds.Contains(a.ShoeId))
                .Select(a => a.ShoeId)
                .ToListAsync();

            if (purchaseShoeIds.Count > 0)
            {
                throw new ShoelessJoeNotFound($"{_configuration["TableErrorMessages:Shoe:ShoeIdsMessage"]} {string.Join(',', idsDoNotExists)} {_configuration["GlobalApplicationErrors:AlreadyInRequestMessage"]}");
            }

            var shoeCollectionIds = dataShoes.Select(a => a.ShoeCollectionId).ToList();

            if (shoeCollectionIds.Count > 1 && shoeCollectionIds.Distinct().Skip(1).Any())
            {
                throw new ShoelessJoeApplicationException(_configuration["TableErrorMessages:Shoe:SameShoeCollectionMessage"]);
            }

            if (!purchase.IsActive)
            {
                purchase.IsActive = true;
            }

            await _context.Purchases.AddAsync(purchase);
            await SaveAsync();

            entity.PurchaseId = purchase.PurchaseId;
            entity.Message = _entityCreatedMessage;
            entity.DateCreated = purchase.DateCreated;

            return entity;
        }

        public async Task<Tuple<List<CorePurchase>, List<int>>> GetAllAsync(PurchaseParameters parameters)
        {
            int userId = _httpContextAccessor.GetUserId();

            bool isAdmin = await _context.UserRoles.UserIsAdminAsync(userId);

            ConfigureIndex(parameters.Index);

            IQueryable<Purchase> query = _context.Purchases.AsNoTracking();

            if (!string.IsNullOrEmpty(parameters.Search))
            {
                parameters.Search = parameters.Search.ToLower().Trim();

#pragma warning disable
                query = query.Where(p => p.DateCreated.ToShortDateString().Contains(parameters.Search) || p.DatePurchased.Value.ToShortDateString().Contains(parameters.Search));
#pragma warning restore
            }

            if (parameters.IsActive.HasValue)
            {
                query = query.Where(p => p.IsActive == parameters.IsActive.Value);
            }

            if (parameters.DateCreated.HasValue)
            {
                query = query.Where(p => p.DateCreated.Date == parameters.DateCreated.Value.Date);
            }

            if (parameters.DatePurchased.HasValue)
            {
                query = query.Where(p => p.DatePurchased.Value.Date == parameters.DatePurchased.Value.Date);
            }

            if (parameters.Purchased.HasValue)
            {
                if (parameters.Purchased.Value)
                {
                    query = query.Where(p => p.DatePurchased.HasValue);
                }
                else
                {
                    query = query.Where(p => !p.DatePurchased.HasValue);
                }
            }

            if (parameters.BuyerId.HasValue)
            {
                if (!_httpContextAccessor.IdMatchesUserId(parameters.BuyerId.Value, isAdmin))
                {
                    throw new ShoelessJoeUnauthroized(_configuration.GetUnauthorizedMessage());
                }

                query = query.Where(p => p.BuyerId == parameters.BuyerId.Value);

                if (!string.IsNullOrEmpty(parameters.Search))
                {
#pragma warning disable
                    query = query.Where(p => (p.Buyer.FirstName.ToLower().Contains(parameters.Search) || p.Buyer.LastName.ToLower().Contains(parameters.Search)) && p.BuyerId == parameters.BuyerId.Value);
#pragma warning enable
                }
            }

            if (parameters.SellerId.HasValue)
            {
                if (!_httpContextAccessor.IdMatchesUserId(parameters.SellerId.Value, isAdmin))
                {
                    throw new ShoelessJoeUnauthroized(_configuration.GetUnauthorizedMessage());
                }

                query = query.Where(p => p.PurchaseShoes.Any(s => s.Shoe.ShoeCollection.UserId == parameters.SellerId.Value));

                if (!string.IsNullOrEmpty(parameters.Search))
                {
#pragma warning disable
                    query = query.Where(p => p.PurchaseShoes.Any(s => s.Shoe.ShoeCollection.UserId == parameters.SellerId.Value && (s.Shoe.ShoeCollection.User.FirstName.ToLower().Trim().Contains(parameters.Search) || s.Shoe.ShoeCollection.User.LastName.ToLower().Trim().Contains(parameters.Search))));
#pragma warning enable
                }
            }

            if (parameters.ShoeCollectionId.HasValue)
            {
                bool shoeCollectionExists;

                if (isAdmin)
                {
                    shoeCollectionExists = await _context.ShoeCollections.ShoeCollectionExistsAsync(parameters.ShoeCollectionId.Value);
                }
                else
                {
                    shoeCollectionExists = await _context.ShoeCollections.ShoeCollectionExistsAsync(parameters.ShoeCollectionId.Value, userId);
                }

                if (!shoeCollectionExists)
                {
                    throw new ShoelessJoeUnauthroized(_configuration.GetUnauthorizedMessage());
                }

                query = query.Where(a => a.PurchaseShoes.Any(b => b.Shoe.ShoeCollectionId == parameters.ShoeCollectionId.Value));
            }

            var purchases = await query
                .Select(DataPurchaseExtension.GetMultiExpression())
                .Take(_configuration.GetStandardTakeValue())
                .Skip(_index)
                .ToListAsync();

            if (purchases.Count == 0)
            {
                throw new ShoelessJoeNotFound(_noEntitiesFoundMessage);
            }

            var corePurchases = new List<CorePurchase>();

            for (int i = 0; i < purchases.Count; i++)
            {
                corePurchases.Add(Mapper.MapPurchase(purchases[i]));
            }

            List<int> pages = null;

            pages = await TablesExtension<Purchase>.GetIndexesAsync(pages, parameters, query, _configuration);

            return new Tuple<List<CorePurchase>, List<int>>(corePurchases, pages);
        }

        public Task<Tuple<List<CorePurchase>, List<int>>> GetAllAsync(BaseParameters parameters)
        {
            return GetAllAsync(parameters as PurchaseParameters);
        }

        public async Task<CorePurchase> GetByIdAsync(int id)
        {
            int userId = _httpContextAccessor.GetUserId();

            bool isAdmin = await _context.UserRoles.UserIsAdminAsync(userId);

            bool purchaseExists;

            if (isAdmin)
            {
                purchaseExists = await _context.Purchases.PurchaseExistsAsync(id);
            }
            else
            {
                purchaseExists = await _context.Purchases.PurchaseExistsAsync(id, userId);
            }

            if (!purchaseExists)
            {
                throw new ShoelessJoeNotFound(_entityNotFoundMessage);
            }

            var dataPurchase = await _context.Purchases
                .AsNoTracking()
                .Select(DataPurchaseExtension.GetSingleExpression())
                .FirstOrDefaultAsync(a => a.PurchaseId == id);

            dataPurchase.IsSeller = userId == dataPurchase.Seller.UserId;

            if (dataPurchase.Buyer.UserId == userId)
            {
                dataPurchase.PurchaseShoes = await _context.PurchaseShoes
                    .Where(a => a.PurchaseId == dataPurchase.PurchaseId)
                    .Select(DataPurchaseShoeExtension.GetMultiExpressions())
                    .ToListAsync();
            }
            else
            {
                dataPurchase.PurchaseShoes = await _context.PurchaseShoes
                    .Where(a => a.Shoe.ShoeCollection.User.UserId == userId)
                    .Select(DataPurchaseShoeExtension.GetSellerMultiExpressions(dataPurchase.PurchaseId))
                    .ToListAsync();
            }

            int shoeCollectionId = 0;

            if (dataPurchase.PurchaseShoes.Count > 0)
            {
                shoeCollectionId = dataPurchase.PurchaseShoes[0].Shoe.ShoeCollection.ShoeCollectionId;
            }

            dataPurchase.Files = await _context.Files
                .Where(a => a.ShoeCollectionId == shoeCollectionId)
                .Select(a => new DataModels.File
                {
                    FileId = a.FileId,
                    FileName = a.FileName,
                    ImageURL = $"files/{a.FileId}/image",
                })
                .ToListAsync();

            return Mapper.MapPurchase(dataPurchase);
        }

        public async Task<CorePurchase> UpdateAsync(CorePurchase entity)
        {
            int userId = _httpContextAccessor.GetUserId();

            bool isAdmin = await _context.UserRoles.UserIsAdminAsync(userId);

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
                throw new ShoelessJoeNotFound(_entityNotFoundMessage);
            }

            if (!string.IsNullOrEmpty(entity.NickName) && await _context.Purchases.PurchaseExistsAsync(entity.NickName, entity.Buyer.UserId, entity.PurchaseId))
            {
                throw new ShoelessJoeApplicationException(_configuration.GetPurchaseAlreadyExistsMessage());
            }

            var dataPurchase = await _context.Purchases
                .FindAsync(entity.PurchaseId);

            var changes = new List<string>();

            if (dataPurchase.IsActive != entity.IsActive)
            {
                changes.Add(_configuration.CreateActvityMessage(nameof(dataPurchase.IsActive), dataPurchase.IsActive, entity.IsActive));
                dataPurchase.IsActive = entity.IsActive;
            }

            if (!string.IsNullOrEmpty(entity.NickName) && entity.NickName != dataPurchase.NicName)
            {
                if (await _context.Purchases.PurchaseExistsAsync(entity.NickName, entity.Buyer.UserId, dataPurchase.PurchaseId))
                {
                    throw new ShoelessJoeApplicationException(_configuration.GetNickNameExistsMessage());
                }

                changes.Add(_configuration.CreateActvityMessage(nameof(dataPurchase.NicName), dataPurchase.NicName, entity.NickName));
                dataPurchase.NicName = entity.NickName;
            }

            if (dataPurchase.BuyerId != entity.Buyer.UserId)
            {
                if (!isAdmin)
                {
                    throw new ShoelessJoeUnauthroized(_configuration.GetUnauthorizedMessage());
                }

                if (!await _context.Users.ExistsByIdAsync(entity.Buyer.UserId))
                {
                    throw new ShoelessJoeNotFound(_configuration.GetUserNotFoundMessage());
                }

                string newbuyerName = await _context.Users
                    .GetFullNameByUserId(entity.Buyer.UserId);

                string oldBuyerName = await _context.Users
                    .GetFullNameByUserId(dataPurchase.BuyerId);

                changes.Add(_configuration.CreateActvityMessage(nameof(dataPurchase.Buyer), oldBuyerName, newbuyerName));
                dataPurchase.BuyerId = entity.Buyer.UserId;
            }

            //BSA Rule: Cannot change date pruchased in this method.
            //BSA Rule: Cannot change PurchaseShoes in this method.

            if (changes.Count > 0)
            {
                var activity = Mapper.MapActivity(changes, null, null, null, null, null, null, null, null, null, dataPurchase.PurchaseId);

                await _context.Activities.AddAsync(activity);

                await SaveAsync();
            }

            entity.Message = _entityUpdatedMessage;

            return entity;
        }

        public async Task<string> SoldAsync(int purchaseId)
        {
            int userId = _httpContextAccessor.GetUserId();

            bool isAdmin = await _context.UserRoles.UserIsAdminAsync(userId);

            bool purchaseExists;

            if (isAdmin)
            {
                purchaseExists = await _context.Purchases.PurchaseExistsAsync(purchaseId);
            }
            else
            {
                purchaseExists = await _context.Purchases.PurchaseExistsAsync(purchaseId, userId);
            }

            if (!purchaseExists)
            {
                throw new ShoelessJoeNotFound(_entityNotFoundMessage);
            }

            var dataPurchase = await _context.Purchases.FindAsync(purchaseId);

            dataPurchase.DatePurchased = DateTime.UtcNow;

            //TODO: Put changes in an activity

            await SaveAsync();

            return _configuration.GetSoldOKMessage();
        }

        public async Task<string> DeleteAsync(int id)
        {
            int userId = _httpContextAccessor.GetUserId();

            bool isAdmin = await _context.UserRoles.UserIsAdminAsync(userId);

            bool purchaseExists;

            if (isAdmin)
            {
                purchaseExists = await _context.Purchases.PurchaseExistsAsync(id);
            }
            else
            {
                purchaseExists = await _context.Purchases.PurchaseExistsAsync(id, userId);
            }

            if (!purchaseExists)
            {
                throw new ShoelessJoeNotFound(_entityNotFoundMessage);
            }

            var dataPurchase = await _context.Purchases.FindAsync(id);

            if (!dataPurchase.IsActive)
            {
                throw new ShoelessJoeApplicationException(_configuration.GetPurchaseAlreadyMarkedInactiveMessage());
            }

            dataPurchase.IsActive = false;

            var changes = new List<string>
            {
                _configuration.CreateActvityMessage(nameof(dataPurchase.IsActive), true, false)
            };

            var activity = Mapper.MapActivity(changes, null, null, null, null, null, null, null, null, null, id);

            await _context.Activities.AddAsync(activity);

            await SaveAsync();

            return _configuration.GetPurchaseDeleteOKMessage();
        }
        #endregion
    }
}
