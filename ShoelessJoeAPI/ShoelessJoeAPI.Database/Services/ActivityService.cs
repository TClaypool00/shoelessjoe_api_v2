using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using ShoelessJoeAPI.Core.CoreModels;
using ShoelessJoeAPI.Core.IServices;
using ShoelessJoeAPI.DataAccess.CustomExceptions;
using ShoelessJoeAPI.DataAccess.DataModels;
using ShoelessJoeAPI.DataAccess.Extensions;
using ShoelessJoeAPI.DataAccess.Extensions.DataTableExtensions;

namespace ShoelessJoeAPI.DataAccess.Services
{
    public class ActivityService(ShoelessJoeDbContext context, IConfiguration configuration, IHttpContextAccessor httpContextAccessor) : ServiceHelper(context, configuration, httpContextAccessor), IActivityService
    {
        #region Public Methods
        public async Task<List<CoreActivity>> GetAllActivitiesAsync(int? index = null, string search = null, int? roleId = null, int? shoeCollectionId = null, int? shoeId = null, int? footOptionId = null, int? modelId = null, int? manufacturerId = null, int? purchaseId = null, int? purchaseShoeId = null, int? purchaseMessageId = null, int? fileId = null, DateTime? createdAt = null, int? userId = null)
        {
            int currentUserId = _httpContextAccessor.GetUserId();

            bool isAdmin = await _context.UserRoles.UserIsAdminAsync(currentUserId);

            ConfigureIndex(index);

            IQueryable<Activity> query = _context.Activities;

            if (roleId.HasValue)
            {
                if (!isAdmin)
                {
                    throw new ShoelessJoeUnauthroized(_configuration.GetUnauthorizedMessage());
                }

                query = query.Where(a => a.RoleId == roleId.Value);
            }

            if (shoeCollectionId.HasValue)
            {
                if (!isAdmin && !await _context.ShoeCollections.ShoeCollectionExistsAsync(shoeCollectionId.Value, currentUserId))
                {
                    throw new ShoelessJoeUnauthroized(_configuration.GetUnauthorizedMessage());
                }

                query = query.Where(a => a.ShoeCollectionId == shoeCollectionId.Value);
            }

            if (shoeId.HasValue)
            {
                if (!isAdmin && !await _context.Shoes.ShoeExistsAsync(shoeId.Value, currentUserId))
                {
                    throw new ShoelessJoeUnauthroized(_configuration.GetUnauthorizedMessage());
                }
                query = query.Where(a => a.ShoeId == shoeId.Value);
            }

            if (footOptionId.HasValue)
            {
                if (!isAdmin)
                {
                    throw new ShoelessJoeUnauthroized(_configuration.GetUnauthorizedMessage());
                }

                query = query.Where(a => a.FootOptionId == footOptionId.Value);
            }

            if (modelId.HasValue)
            {
                if (!isAdmin)
                {
                    throw new ShoelessJoeUnauthroized(_configuration.GetUnauthorizedMessage());
                }
                query = query.Where(a => a.ModelId == modelId.Value);
            }

            if (manufacturerId.HasValue)
            {
                if (!isAdmin)
                {
                    throw new ShoelessJoeUnauthroized(_configuration.GetUnauthorizedMessage());
                }
                query = query.Where(a => a.ManufacturerId == manufacturerId.Value);
            }

            if (purchaseId.HasValue)
            {
                if (!isAdmin && !await _context.Purchases.PurchaseExistsAsync(purchaseId.Value, currentUserId))
                {
                    throw new ShoelessJoeUnauthroized(_configuration.GetUnauthorizedMessage());
                }
                query = query.Where(a => a.PurchaseId == purchaseId.Value);
            }

            if (purchaseShoeId.HasValue)
            {

                //TODO: May need to check if the purchase shoe exists for the user instead of just if it exists at all. This is because the activity log could be showing activities for a purchase shoe that belongs to a different user and we want to make sure they can't see that.
                if (!isAdmin && !await _context.PurchaseShoes.PurchaseShoeExistsAsync(purchaseShoeId.Value))
                {
                    throw new ShoelessJoeUnauthroized(_configuration.GetUnauthorizedMessage());
                }
                query = query.Where(a => a.PurchaseShoeId == purchaseShoeId.Value);
            }

            if (purchaseMessageId.HasValue)
            {
                if (!isAdmin && !await _context.PurchaseMessages.PurchaseMessageExistsAsync(purchaseMessageId.Value, currentUserId))
                {
                    throw new ShoelessJoeUnauthroized(_configuration.GetUnauthorizedMessage());
                }
                query = query.Where(a => a.PurchaseMessageId == purchaseMessageId.Value);
            }

            if (fileId.HasValue)
            {
                if (!isAdmin && !await _context.Files.FileExistsAsync(fileId.Value, currentUserId))
                {
                    throw new ShoelessJoeUnauthroized(_configuration.GetUnauthorizedMessage());
                }
                query = query.Where(a => a.FileId == fileId.Value);
            }

            if (!string.IsNullOrEmpty(search))
            {
                search = search.ToLower().Trim();

                query = query.Where(a => a.DescriptionItems.Any(d => d.Description.ToLower().Trim().Contains(search)));
            }

            if (createdAt.HasValue)
            {
                query = query.Where(a => a.CreatedAt.Date == createdAt.Value.Date);
            }

            if (userId.HasValue)
            {
                if (!_httpContextAccessor.IdMatchesUserId(userId.Value, isAdmin))
                {
                    throw new ShoelessJoeUnauthroized(_configuration.GetUnauthorizedMessage());
                }

                query = query.Where(a => a.UserId == userId.Value);
            }

            var activityies = await query
                .Take(_configuration.GetStandardTakeValue())
                .Skip(_index)
                .ToListAsync();

            if (activityies.Count == 0)
            {
                throw new ShoelessJoeNotFound(_noEntitiesFoundMessage);
            }

            var coreActivities = new List<CoreActivity>();

            for (int i = 0; i < activityies.Count; i++)
            {
                coreActivities.Add(Mapper.MapActivity(activityies[i]));
            }

            return coreActivities;
        }
        #endregion
    }
}
