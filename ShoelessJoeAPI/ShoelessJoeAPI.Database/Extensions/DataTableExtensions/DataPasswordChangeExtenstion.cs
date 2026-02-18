using ShoelessJoeAPI.DataAccess.DataModels;

namespace ShoelessJoeAPI.DataAccess.Extensions.DataTableExtensions
{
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
