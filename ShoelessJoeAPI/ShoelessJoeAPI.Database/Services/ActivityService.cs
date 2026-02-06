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
        public async Task<List<CoreActivity>> GetAllActivitiesAsync(int? index = null, string search = null, int? userId = null, int? roleId = null)
        {
            bool isAdmin = await _context.UserRoles.UserIsAdminAsync(_httpContextAccessor.GetUserId());

            if ((roleId.HasValue || (userId.HasValue && !_httpContextAccessor.IdMatchesUserId(userId.Value))) && !isAdmin)
            {
                throw new UnauthorizedAccessException(_configuration.GetUnauthorizedMessage());
            }

            ConfigureIndex(index);

            List<Activity> activities = null;

            if (string.IsNullOrEmpty(search))
            {
                if (userId.HasValue && roleId.HasValue)
                {
                    activities = await _context.Activities
                        .Select(DataActivityExtension.GetMultiExpression())
                        .Where(a => a.UserId == userId.Value && a.RoleId == roleId.Value)
                        .Take(_configuration.GetStandardTakeValue())
                        .Skip(_index)

                        .ToListAsync();
                }
                else if (!userId.HasValue)
                {
                    activities = await _context.Activities
                        .Select(DataActivityExtension.GetMultiExpression())
                        .Where(a => a.RoleId == roleId.Value)
                        .Take(_configuration.GetStandardTakeValue())
                        .Skip(_index)
                        .ToListAsync();
                }
                else if (!roleId.HasValue)
                {
                    activities = await _context.Activities
                        .Select(DataActivityExtension.GetMultiExpression())
                        .Where(a => a.UserId == userId.Value)
                        .Take(_configuration.GetStandardTakeValue())
                        .Skip(_index)
                        .ToListAsync();
                }
            }
            else
            {
                search = search.Trim().ToLower();

                if (userId.HasValue && roleId.HasValue)
                {
                    activities = await _context.Activities
                        .Select(DataActivityExtension.GetMultiExpression())
                        .Where(a => a.UserId == userId.Value && a.RoleId == roleId.Value)
                        .Take(_configuration.GetStandardTakeValue())
                        .Skip(_index)
                        .ToListAsync();
                }
                else if (!userId.HasValue)
                {
                    activities = await _context.Activities
                        .Select(DataActivityExtension.GetMultiExpression())
                        .Where(a => a.RoleId == roleId.Value)
                        .Take(_configuration.GetStandardTakeValue())
                        .Skip(_index)
                        .ToListAsync();
                }
                else if (!roleId.HasValue)
                {
                    activities = await _context.Activities
                        .Select(DataActivityExtension.GetMultiExpression())
                        .Where(a => a.UserId == userId.Value)
                        .Take(_configuration.GetStandardTakeValue())
                        .Skip(_index)
                        .ToListAsync();
                }
            }

            if (activities is null || activities.Count == 0)
            {
                throw new ShoelessJoeNotFound(_noEntitiesFoundMessage);
            }

            var coreActivities = new List<CoreActivity>();

            for (int i = 0; i < activities.Count; i++)
            {
                coreActivities.Add(Mapper.MapActivity(activities[i]));
            }

            return coreActivities;
        }
        #endregion
    }
}
