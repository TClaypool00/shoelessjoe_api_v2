using ShoelessJoeAPI.DataAccess.DataModels;
using System.Linq.Expressions;

namespace ShoelessJoeAPI.DataAccess.Extensions.DataTableExtensions
{
    /// <summary>
    /// Extension methods for the Activity data table. Includes methods for checking if an activity exists by id, and for retrieving the description of an activity by id.
    /// </summary>
    public class DataActivityExtension
    {
        #region Public Methods
        public static Expression<Func<Activity, Activity>> GetMultiExpression()
        {
            //TODO: Find a way to not have to include all ids in the select statement. Maybe create a new class that only has the properties we want to return and select into that instead of selecting into the Activity class?
            return activity => new Activity
            {
                ActivityId = activity.ActivityId,
                CreatedAt = activity.CreatedAt,
                UserId = activity.UserId,
                RoleId = activity.RoleId,
                ShoeCollectionId = activity.ShoeCollectionId,
                ShoeId = activity.ShoeId,
                FootOptionId = activity.FootOptionId,
                ModelId = activity.ModelId,
                ManufacturerId = activity.ManufacturerId,
                PurchaseId = activity.PurchaseId,
                PurchaseShoeId = activity.PurchaseShoeId,
                PurchaseMessageId = activity.PurchaseMessageId,
                FileId = activity.FileId,
                UserRoleId = activity.UserRoleId,
                Description = string.Join("\n", activity.DescriptionItems.Select(a => a.Description).ToList())
            };
        }
        #endregion
    }
}
