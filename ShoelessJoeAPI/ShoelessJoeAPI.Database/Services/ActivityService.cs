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
    /// <summary>
    /// The ActivityService class is responsible for handling all operations related to activities in the Shoeless Joe application. It provides methods to retrieve activity data based on various filters and parameters. The service ensures that only authorized users can access activity data and that the appropriate messages are returned when no data is found or when unauthorized access is attempted.
    /// </summary>
    /// <param name="context"></param>
    /// <param name="configuration"></param>
    /// <param name="httpContextAccessor"></param>
    public class ActivityService(ShoelessJoeDbContext context, IConfiguration configuration, IHttpContextAccessor httpContextAccessor) : ServiceHelper(context, configuration, httpContextAccessor), IActivityService
    {
        #region Public Methods
        public async Task<List<CoreActivity>> GetAllActivitiesAsync(int? index = null, string search = null, int? roleId = null, int? shoeCollectionId = null, int? shoeId = null, int? footOptionId = null, int? modelId = null, int? manufacturerId = null, int? purchaseId = null, int? purchaseShoeId = null, int? purchaseMessageId = null, int? fileId = null, DateTime? createdAt = null, int? userId = null)
        {

            var parameters = new List<int?>
            {
                roleId,
                shoeCollectionId,
                shoeId,
                footOptionId,
                modelId,
                manufacturerId,
                purchaseId,
                purchaseShoeId,
                purchaseMessageId,
                fileId,
                userId
            };

            bool allParametersAreNull = parameters.All(p => !p.HasValue);
            bool onlyOneParameter;

            if (!allParametersAreNull)
            {
                onlyOneParameter = parameters.Count(p => p.HasValue) == 1;
            }
            else
            {
                onlyOneParameter = false;
            }

            int currentUserId = _httpContextAccessor.GetUserId();

            bool isAdmin = await _context.UserRoles.UserIsAdminAsync(currentUserId);

            if (allParametersAreNull && !isAdmin)
            {
                throw new ShoelessJoeUnauthroized(_configuration.GetUnauthorizedMessage());
            }

            string createdDateDescription = null;
            DateTime? createdDate = null;

            ConfigureIndex(index);

            IQueryable<Activity> query = _context.Activities;

            if (roleId.HasValue)
            {
                if (!isAdmin)
                {
                    throw new ShoelessJoeUnauthroized(_configuration.GetUnauthorizedMessage());
                }

                if (onlyOneParameter)
                {
                    createdDate = await _context.Roles.GetDateCreatedAsync(roleId.Value);
                    
                    if (createdDate.HasValue)
                    {
                        createdDateDescription = _configuration.GetCreatedAtDescription(IConfigurationExtension.Tables.Role, createdDate.Value);
                    }
                }

                query = query.Where(a => a.RoleId == roleId.Value);
            }

            if (shoeCollectionId.HasValue)
            {
                if (!isAdmin && !await _context.ShoeCollections.ShoeCollectionExistsAsync(shoeCollectionId.Value, currentUserId))
                {
                    throw new ShoelessJoeUnauthroized(_configuration.GetUnauthorizedMessage());
                }

                if (onlyOneParameter)
                {
                    createdDate = await _context.ShoeCollections.GetDateCreatedAsync(shoeCollectionId.Value);
                    
                    if (createdDate.HasValue)
                    {
                        createdDateDescription = _configuration.GetCreatedAtDescription(IConfigurationExtension.Tables.ShoeCollection, createdDate.Value);
                    }
                }

                query = query.Where(a => a.ShoeCollectionId == shoeCollectionId.Value);
            }

            if (shoeId.HasValue)
            {
                if (!isAdmin && !await _context.Shoes.ShoeExistsAsync(shoeId.Value, currentUserId))
                {
                    throw new ShoelessJoeUnauthroized(_configuration.GetUnauthorizedMessage());
                }

                if (onlyOneParameter)
                {
                    createdDate = await _context.Shoes.GetDateCreatedAsync(shoeId.Value);

                    if (createdDate.HasValue)
                    {
                        createdDateDescription = _configuration.GetCreatedAtDescription(IConfigurationExtension.Tables.Shoe, createdDate.Value);
                    }
                }

                query = query.Where(a => a.ShoeId == shoeId.Value);
            }

            if (footOptionId.HasValue)
            {
                if (!isAdmin)
                {
                    throw new ShoelessJoeUnauthroized(_configuration.GetUnauthorizedMessage());
                }

                if (onlyOneParameter)
                {
                    createdDate = await _context.FootOptions.GetDateCreatedAsync(footOptionId.Value);
                    if (createdDate.HasValue)
                    {
                        createdDateDescription = _configuration.GetCreatedAtDescription(IConfigurationExtension.Tables.FootOption, createdDate.Value);
                    }
                }

                query = query.Where(a => a.FootOptionId == footOptionId.Value);
            }

            if (modelId.HasValue)
            {
                if (!isAdmin)
                {
                    throw new ShoelessJoeUnauthroized(_configuration.GetUnauthorizedMessage());
                }

                if (onlyOneParameter)
                {
                    createdDate = await _context.Models.GetDateCreatedAsync(modelId.Value);
                    if (createdDate.HasValue)
                    {
                        createdDateDescription = _configuration.GetCreatedAtDescription(IConfigurationExtension.Tables.Model, createdDate.Value);
                    }
                }

                query = query.Where(a => a.ModelId == modelId.Value);
            }

            if (manufacturerId.HasValue)
            {
                if (!isAdmin)
                {
                    throw new ShoelessJoeUnauthroized(_configuration.GetUnauthorizedMessage());
                }

                if (onlyOneParameter)
                {
                    createdDate = await _context.Manufacturers.GetDateCreatedAsync(manufacturerId.Value);
                    if (createdDate.HasValue)
                    {
                        createdDateDescription = _configuration.GetCreatedAtDescription(IConfigurationExtension.Tables.Manufacturer, createdDate.Value);
                    }
                }

                query = query.Where(a => a.ManufacturerId == manufacturerId.Value);
            }

            if (purchaseId.HasValue)
            {
                if (!isAdmin && !await _context.Purchases.PurchaseExistsAsync(purchaseId.Value, currentUserId))
                {
                    throw new ShoelessJoeUnauthroized(_configuration.GetUnauthorizedMessage());
                }

                if (onlyOneParameter)
                {
                    createdDate = await _context.Purchases.GetDateCreatedAsync(purchaseId.Value);
                    if (createdDate.HasValue)
                    {
                        createdDateDescription = _configuration.GetCreatedAtDescription(IConfigurationExtension.Tables.Purchase, createdDate.Value);
                    }
                }
                query = query.Where(a => a.PurchaseId == purchaseId.Value);
            }

            if (purchaseShoeId.HasValue)
            {
                if (!isAdmin && !await _context.PurchaseShoes.PurchaseShoeExistsByUserIdAsync(purchaseShoeId.Value, currentUserId))
                {
                    throw new ShoelessJoeUnauthroized(_configuration.GetUnauthorizedMessage());
                }

                if (onlyOneParameter)
                {
                    createdDate = await _context.PurchaseShoes.GetDateCreatedAsync(purchaseShoeId.Value);
                    if (createdDate.HasValue)
                    {
                        createdDateDescription = _configuration.GetCreatedAtDescription(IConfigurationExtension.Tables.PurchaseShoe, createdDate.Value);
                    }
                }

                query = query.Where(a => a.PurchaseShoeId == purchaseShoeId.Value);
            }

            if (purchaseMessageId.HasValue)
            {
                if (!isAdmin && !await _context.PurchaseMessages.PurchaseMessageExistsAsync(purchaseMessageId.Value, currentUserId))
                {
                    throw new ShoelessJoeUnauthroized(_configuration.GetUnauthorizedMessage());
                }

                if (onlyOneParameter)
                {
                    createdDate = await _context.PurchaseMessages.GetDateCreatedAsync(purchaseMessageId.Value);
                    if (createdDate.HasValue)
                    {
                        createdDateDescription = _configuration.GetCreatedAtDescription(IConfigurationExtension.Tables.PurchaseMessage, createdDate.Value);
                    }
                }

                query = query.Where(a => a.PurchaseMessageId == purchaseMessageId.Value);
            }

            if (fileId.HasValue)
            {
                if (!isAdmin && !await _context.Files.FileExistsAsync(fileId.Value, currentUserId))
                {
                    throw new ShoelessJoeUnauthroized(_configuration.GetUnauthorizedMessage());
                }

                if (onlyOneParameter)
                {
                    createdDate = await _context.Files.GetDateCreatedAsync(fileId.Value);
                    if (createdDate.HasValue)
                    {
                        createdDateDescription = _configuration.GetCreatedAtDescription(IConfigurationExtension.Tables.File, createdDate.Value);
                    }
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

                if (onlyOneParameter)
                {
                    createdDate = await _context.Users.GetDateCreatedAsync(userId.Value);
                    if (createdDate.HasValue)
                    {
                        createdDateDescription = _configuration.GetCreatedAtDescription(IConfigurationExtension.Tables.User, createdDate.Value);
                    }
                }

                query = query.Where(a => a.UserId == userId.Value);
            }

            var activities = await query
                .Select(DataActivityExtension.GetMultiExpression())
                .Take(_configuration.GetStandardTakeValue())
                .Skip(_index)
                .ToListAsync();

            if (activities.Count == 0)
            {
                throw new ShoelessJoeNotFound(_noEntitiesFoundMessage);
            }

            var coreActivities = new List<CoreActivity>();

            if (createdDateDescription != null && createdDate.HasValue)
            {
                coreActivities.Add(Mapper.MapActivity(createdDateDescription, createdDate.Value));
            }

            for (int i = 0; i < activities.Count; i++)
            {
                coreActivities.Add(Mapper.MapActivity(activities[i]));
            }

            return coreActivities;
        }
        #endregion
    }
}
