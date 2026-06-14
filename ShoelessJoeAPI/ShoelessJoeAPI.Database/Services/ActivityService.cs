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
        public async Task<List<CoreActivity>> GetAllActivitiesAsync(ActivityPameters parameters)
        {

            var parametersList = new List<int?>
            {
                parameters.RoleId,
                parameters.ShoeCollectionId,
                parameters.ShoeId,
                parameters.FootOptionId,
                parameters.ModelId,
                parameters.ManufacturerId,
                parameters.PurchaseId,
                parameters.PurchaseShoeId,
                parameters.PurchaseMessageId,
                parameters.FileId,
                parameters.UserId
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

            ConfigureIndex(parameters.Index);

            IQueryable<Activity> query = _context.Activities;

            if (parameters.RoleId.HasValue)
            {
                if (!isAdmin)
                {
                    throw new ShoelessJoeUnauthroized(_configuration.GetUnauthorizedMessage());
                }

                if (onlyOneParameter)
                {
                    createdDate = await _context.Roles.GetDateCreatedAsync(parameters.RoleId.Value);
                    
                    if (createdDate.HasValue)
                    {
                        createdDateDescription = _configuration.GetCreatedAtDescription(IConfigurationExtension.Tables.Role, createdDate.Value);
                    }
                }

                query = query.Where(a => a.RoleId == parameters.RoleId.Value);
            }

            if (parameters.ShoeCollectionId.HasValue)
            {
                if (!isAdmin && !await _context.ShoeCollections.ShoeCollectionExistsAsync(parameters.ShoeCollectionId.Value, currentUserId))
                {
                    throw new ShoelessJoeUnauthroized(_configuration.GetUnauthorizedMessage());
                }

                if (onlyOneParameter)
                {
                    createdDate = await _context.ShoeCollections.GetDateCreatedAsync(parameters.ShoeCollectionId.Value);
                    
                    if (createdDate.HasValue)
                    {
                        createdDateDescription = _configuration.GetCreatedAtDescription(IConfigurationExtension.Tables.ShoeCollection, createdDate.Value);
                    }
                }

                query = query.Where(a => a.ShoeCollectionId == parameters.ShoeCollectionId.Value);
            }

            if (parameters.ShoeId.HasValue)
            {
                if (!isAdmin && !await _context.Shoes.ShoeExistsAsync(parameters.ShoeId.Value, currentUserId))
                {
                    throw new ShoelessJoeUnauthroized(_configuration.GetUnauthorizedMessage());
                }

                if (onlyOneParameter)
                {
                    createdDate = await _context.Shoes.GetDateCreatedAsync(parameters.ShoeId.Value);

                    if (createdDate.HasValue)
                    {
                        createdDateDescription = _configuration.GetCreatedAtDescription(IConfigurationExtension.Tables.Shoe, createdDate.Value);
                    }
                }

                query = query.Where(a => a.ShoeId == parameters.ShoeId.Value);
            }

            if (parameters.FootOptionId.HasValue)
            {
                if (!isAdmin)
                {
                    throw new ShoelessJoeUnauthroized(_configuration.GetUnauthorizedMessage());
                }

                if (onlyOneParameter)
                {
                    createdDate = await _context.FootOptions.GetDateCreatedAsync(parameters.FootOptionId.Value);
                    if (createdDate.HasValue)
                    {
                        createdDateDescription = _configuration.GetCreatedAtDescription(IConfigurationExtension.Tables.FootOption, createdDate.Value);
                    }
                }

                query = query.Where(a => a.FootOptionId == parameters.FootOptionId.Value);
            }

            if (parameters.ModelId.HasValue)
            {
                if (!isAdmin)
                {
                    throw new ShoelessJoeUnauthroized(_configuration.GetUnauthorizedMessage());
                }

                if (onlyOneParameter)
                {
                    createdDate = await _context.Models.GetDateCreatedAsync(parameters.ModelId.Value);
                    if (createdDate.HasValue)
                    {
                        createdDateDescription = _configuration.GetCreatedAtDescription(IConfigurationExtension.Tables.Model, createdDate.Value);
                    }
                }

                query = query.Where(a => a.ModelId == parameters.ModelId.Value);
            }

            if (parameters.ManufacturerId.HasValue)
            {
                if (!isAdmin)
                {
                    throw new ShoelessJoeUnauthroized(_configuration.GetUnauthorizedMessage());
                }

                if (onlyOneParameter)
                {
                    createdDate = await _context.Manufacturers.GetDateCreatedAsync(parameters.ManufacturerId.Value);
                    if (createdDate.HasValue)
                    {
                        createdDateDescription = _configuration.GetCreatedAtDescription(IConfigurationExtension.Tables.Manufacturer, createdDate.Value);
                    }
                }

                query = query.Where(a => a.ManufacturerId == parameters.ManufacturerId.Value);
            }

            if (parameters.PurchaseId.HasValue)
            {
                if (!isAdmin && !await _context.Purchases.PurchaseExistsAsync(parameters.PurchaseId.Value, currentUserId))
                {
                    throw new ShoelessJoeUnauthroized(_configuration.GetUnauthorizedMessage());
                }

                if (onlyOneParameter)
                {
                    createdDate = await _context.Purchases.GetDateCreatedAsync(parameters.PurchaseId.Value);
                    if (createdDate.HasValue)
                    {
                        createdDateDescription = _configuration.GetCreatedAtDescription(IConfigurationExtension.Tables.Purchase, createdDate.Value);
                    }
                }
                query = query.Where(a => a.PurchaseId == parameters.PurchaseId.Value);
            }

            if (parameters.PurchaseShoeId.HasValue)
            {
                if (!isAdmin && !await _context.PurchaseShoes.PurchaseShoeExistsByUserIdAsync(parameters.PurchaseShoeId.Value, currentUserId))
                {
                    throw new ShoelessJoeUnauthroized(_configuration.GetUnauthorizedMessage());
                }

                if (onlyOneParameter)
                {
                    createdDate = await _context.PurchaseShoes.GetDateCreatedAsync(parameters.PurchaseShoeId.Value);
                    if (createdDate.HasValue)
                    {
                        createdDateDescription = _configuration.GetCreatedAtDescription(IConfigurationExtension.Tables.PurchaseShoe, createdDate.Value);
                    }
                }

                query = query.Where(a => a.PurchaseShoeId == parameters.PurchaseShoeId.Value);
            }

            if (parameters.PurchaseMessageId.HasValue)
            {
                if (!isAdmin && !await _context.PurchaseMessages.PurchaseMessageExistsAsync(parameters.PurchaseMessageId.Value, currentUserId))
                {
                    throw new ShoelessJoeUnauthroized(_configuration.GetUnauthorizedMessage());
                }

                if (onlyOneParameter)
                {
                    createdDate = await _context.PurchaseMessages.GetDateCreatedAsync(parameters.PurchaseMessageId.Value);
                    if (createdDate.HasValue)
                    {
                        createdDateDescription = _configuration.GetCreatedAtDescription(IConfigurationExtension.Tables.PurchaseMessage, createdDate.Value);
                    }
                }

                query = query.Where(a => a.PurchaseMessageId == parameters.PurchaseMessageId.Value);
            }

            if (parameters.FileId.HasValue)
            {
                if (!isAdmin && !await _context.Files.FileExistsAsync(parameters.FileId.Value, currentUserId))
                {
                    throw new ShoelessJoeUnauthroized(_configuration.GetUnauthorizedMessage());
                }

                if (onlyOneParameter)
                {
                    createdDate = await _context.Files.GetDateCreatedAsync(parameters.FileId.Value);
                    if (createdDate.HasValue)
                    {
                        createdDateDescription = _configuration.GetCreatedAtDescription(IConfigurationExtension.Tables.File, createdDate.Value);
                    }
                }

                query = query.Where(a => a.FileId == parameters.FileId.Value);
            }

            if (!string.IsNullOrEmpty(parameters.Search))
            {
                parameters.Search = parameters.Search.ToLower().Trim();

                query = query.Where(a => a.DescriptionItems.Any(d => d.Description.ToLower().Trim().Contains(parameters.Search)));
            }

            if (parameters.DateCreated.HasValue)
            {
                query = query.Where(a => a.CreatedAt.Date == parameters.DateCreated.Value.Date);
            }

            if (parameters.UserId.HasValue)
            {
                if (!_httpContextAccessor.IdMatchesUserId(parameters.UserId.Value, isAdmin))
                {
                    throw new ShoelessJoeUnauthroized(_configuration.GetUnauthorizedMessage());
                }

                if (onlyOneParameter)
                {
                    createdDate = await _context.Users.GetDateCreatedAsync(parameters.UserId.Value);
                    if (createdDate.HasValue)
                    {
                        createdDateDescription = _configuration.GetCreatedAtDescription(IConfigurationExtension.Tables.User, createdDate.Value);
                    }
                }

                query = query.Where(a => a.UserId == parameters.UserId.Value);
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
