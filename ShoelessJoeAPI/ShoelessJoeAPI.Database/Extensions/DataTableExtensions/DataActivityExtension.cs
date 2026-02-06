using ShoelessJoeAPI.DataAccess.DataModels;
using System.Linq.Expressions;

namespace ShoelessJoeAPI.DataAccess.Extensions.DataTableExtensions
{
    public class DataActivityExtension
    {
        #region Public Methods
        public static Expression<Func<Activity, Activity>> GetMultiExpression()
        {
            return activity => new Activity
            {
                ActivityId = activity.ActivityId,
                CreatedAt = activity.CreatedAt,
                UserId = activity.UserId,
                RoleId = activity.RoleId,
                Description = string.Join("\n", activity.DescriptionItems.Select(a => a.Description).ToList())
            };
        }
        #endregion
    }
}
