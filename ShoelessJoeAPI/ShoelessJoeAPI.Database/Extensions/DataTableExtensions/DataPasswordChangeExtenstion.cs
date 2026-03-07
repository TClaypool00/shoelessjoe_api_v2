using ShoelessJoeAPI.DataAccess.DataModels;

namespace ShoelessJoeAPI.DataAccess.Extensions.DataTableExtensions
{
    /// <summary>
    /// Extension methods for the PasswordChangeRequest data model.
    /// </summary>
    public static class DataPasswordChangeExtenstion
    {
        #region Public Methods
        public static bool TokenExpired(this PasswordChangeRequest request, int minutes)
        {
            return DateTime.UtcNow > request.DateCreated.AddMinutes(minutes);
        }
        #endregion
    }
}
