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
        public async Task<List<CoreActivity>> GetAllActivitiesAsync(ActivityPameters pameters)
        {

            var parametersList = new List<int?>
            {
                pameters.RoleId,
                pameters.ShoeCollectionId,
                pameters.ShoeId,
                pameters.FootOptionId,
                pameters.ModelId,
                pameters.ManufacturerId,
                pameters.PurchaseId,
                pameters.PurchaseShoeId,
                pameters.PurchaseMessageId,
                pameters.FileId,
                pameters.UserId
            };

            bool allParametersAreNull = parametersList.All(p => !p.HasValue);
            bool onlyOneParameter;

            if (!allParametersAreNull)
            {
                onlyOneParameter = parametersList.Count(p => p.HasValue) == 1;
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

            ConfigureIndex(pameters.Index);

            IQueryable<Activity> query = _context.Activities;

            if (pameters.RoleId.HasValue)
            {
                if (!isAdmin)
                {
                    throw new ShoelessJoeUnauthroized(_configuration.GetUnauthorizedMessage());
                }

                if (onlyOneParameter)
                {
                    createdDate = await _context.Roles.GetDateCreatedAsync(pameters.RoleId.Value);
                    
                    if (createdDate.HasValue)
                    {
                        createdDateDescription = _configuration.GetCreatedAtDescription(IConfigurationExtension.Tables.Role, createdDate.Value);
                    }
                }

                query = query.Where(a => a.RoleId == pameters.RoleId.Value);
            }

            if (pameters.ShoeCollectionId.HasValue)
            {
                if (!isAdmin && !await _context.ShoeCollections.ShoeCollectionExistsAsync(pameters.ShoeCollectionId.Value, currentUserId))
                {
                    throw new ShoelessJoeUnauthroized(_configuration.GetUnauthorizedMessage());
                }

                if (onlyOneParameter)
                {
                    createdDate = await _context.ShoeCollections.GetDateCreatedAsync(pameters.ShoeCollectionId.Value);
                    
                    if (createdDate.HasValue)
                    {
                        createdDateDescription = _configuration.GetCreatedAtDescription(IConfigurationExtension.Tables.ShoeCollection, createdDate.Value);
                    }
                }

                query = query.Where(a => a.ShoeCollectionId == pameters.ShoeCollectionId.Value);
            }

            if (pameters.ShoeId.HasValue)
            {
                if (!isAdmin && !await _context.Shoes.ShoeExistsAsync(pameters.ShoeId.Value, currentUserId))
                {
                    throw new ShoelessJoeUnauthroized(_configuration.GetUnauthorizedMessage());
                }

                if (onlyOneParameter)
                {
                    createdDate = await _context.Shoes.GetDateCreatedAsync(pameters.ShoeId.Value);

                    if (createdDate.HasValue)
                    {
                        createdDateDescription = _configuration.GetCreatedAtDescription(IConfigurationExtension.Tables.Shoe, createdDate.Value);
                    }
                }

                query = query.Where(a => a.ShoeId == pameters.ShoeId.Value);
            }

            if (pameters.FootOptionId.HasValue)
            {
                if (!isAdmin)
                {
                    throw new ShoelessJoeUnauthroized(_configuration.GetUnauthorizedMessage());
                }

                if (onlyOneParameter)
                {
                    createdDate = await _context.FootOptions.GetDateCreatedAsync(pameters.FootOptionId.Value);
                    if (createdDate.HasValue)
                    {
                        createdDateDescription = _configuration.GetCreatedAtDescription(IConfigurationExtension.Tables.FootOption, createdDate.Value);
                    }
                }

                query = query.Where(a => a.FootOptionId == pameters.FootOptionId.Value);
            }

            if (pameters.ModelId.HasValue)
            {
                if (!isAdmin)
                {
                    throw new ShoelessJoeUnauthroized(_configuration.GetUnauthorizedMessage());
                }

                if (onlyOneParameter)
                {
                    createdDate = await _context.Models.GetDateCreatedAsync(pameters.ModelId.Value);
                    if (createdDate.HasValue)
                    {
                        createdDateDescription = _configuration.GetCreatedAtDescription(IConfigurationExtension.Tables.Model, createdDate.Value);
                    }
                }

                query = query.Where(a => a.ModelId == pameters.ModelId.Value);
            }

            if (pameters.ManufacturerId.HasValue)
            {
                if (!isAdmin)
                {
                    throw new ShoelessJoeUnauthroized(_configuration.GetUnauthorizedMessage());
                }

                if (onlyOneParameter)
                {
                    createdDate = await _context.Manufacturers.GetDateCreatedAsync(pameters.ManufacturerId.Value);
                    if (createdDate.HasValue)
                    {
                        createdDateDescription = _configuration.GetCreatedAtDescription(IConfigurationExtension.Tables.Manufacturer, createdDate.Value);
                    }
                }

                query = query.Where(a => a.ManufacturerId == pameters.ManufacturerId.Value);
            }

            if (pameters.PurchaseId.HasValue)
            {
                if (!isAdmin && !await _context.Purchases.PurchaseExistsAsync(pameters.PurchaseId.Value, currentUserId))
                {
                    throw new ShoelessJoeUnauthroized(_configuration.GetUnauthorizedMessage());
                }

                if (onlyOneParameter)
                {
                    createdDate = await _context.Purchases.GetDateCreatedAsync(pameters.PurchaseId.Value);
                    if (createdDate.HasValue)
                    {
                        createdDateDescription = _configuration.GetCreatedAtDescription(IConfigurationExtension.Tables.Purchase, createdDate.Value);
                    }
                }
                query = query.Where(a => a.PurchaseId == pameters.PurchaseId.Value);
            }

            if (pameters.PurchaseShoeId.HasValue)
            {
                if (!isAdmin && !await _context.PurchaseShoes.PurchaseShoeExistsByUserIdAsync(pameters.PurchaseShoeId.Value, currentUserId))
                {
                    throw new ShoelessJoeUnauthroized(_configuration.GetUnauthorizedMessage());
                }

                if (onlyOneParameter)
                {
                    createdDate = await _context.PurchaseShoes.GetDateCreatedAsync(pameters.PurchaseShoeId.Value);
                    if (createdDate.HasValue)
                    {
                        createdDateDescription = _configuration.GetCreatedAtDescription(IConfigurationExtension.Tables.PurchaseShoe, createdDate.Value);
                    }
                }

                query = query.Where(a => a.PurchaseShoeId == pameters.PurchaseShoeId.Value);
            }

            if (pameters.PurchaseMessageId.HasValue)
            {
                if (!isAdmin && !await _context.PurchaseMessages.PurchaseMessageExistsAsync(pameters.PurchaseMessageId.Value, currentUserId))
                {
                    throw new ShoelessJoeUnauthroized(_configuration.GetUnauthorizedMessage());
                }

                if (onlyOneParameter)
                {
                    createdDate = await _context.PurchaseMessages.GetDateCreatedAsync(pameters.PurchaseMessageId.Value);
                    if (createdDate.HasValue)
                    {
                        createdDateDescription = _configuration.GetCreatedAtDescription(IConfigurationExtension.Tables.PurchaseMessage, createdDate.Value);
                    }
                }

                query = query.Where(a => a.PurchaseMessageId == pameters.PurchaseMessageId.Value);
            }

            if (pameters.FileId.HasValue)
            {
                if (!isAdmin && !await _context.Files.FileExistsAsync(pameters.FileId.Value, currentUserId))
                {
                    throw new ShoelessJoeUnauthroized(_configuration.GetUnauthorizedMessage());
                }

                if (onlyOneParameter)
                {
                    createdDate = await _context.Files.GetDateCreatedAsync(pameters.FileId.Value);
                    if (createdDate.HasValue)
                    {
                        createdDateDescription = _configuration.GetCreatedAtDescription(IConfigurationExtension.Tables.File, createdDate.Value);
                    }
                }

                query = query.Where(a => a.FileId == pameters.FileId.Value);
            }

            if (!string.IsNullOrEmpty(pameters.Search))
            {
                pameters.Search = pameters.Search.ToLower().Trim();

                query = query.Where(a => a.DescriptionItems.Any(d => d.Description.ToLower().Trim().Contains(pameters.Search)));
            }

            if (pameters.DateCreated.HasValue)
            {
                query = query.Where(a => a.CreatedAt.Date == pameters.DateCreated.Value.Date);
            }

            if (pameters.UserId.HasValue)
            {
                if (!_httpContextAccessor.IdMatchesUserId(pameters.UserId.Value, isAdmin))
                {
                    throw new ShoelessJoeUnauthroized(_configuration.GetUnauthorizedMessage());
                }

                if (onlyOneParameter)
                {
                    createdDate = await _context.Users.GetDateCreatedAsync(pameters.UserId.Value);
                    if (createdDate.HasValue)
                    {
                        createdDateDescription = _configuration.GetCreatedAtDescription(IConfigurationExtension.Tables.User, createdDate.Value);
                    }
                }

                query = query.Where(a => a.UserId == pameters.UserId.Value);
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
