using ShoelessJoeAPI.Core.CoreModels;

namespace ShoelessJoeAPI.Core.IServices
{
    public interface IActivityService
    {
        #region Public Methods
        public Task<List<CoreActivity>> GetAllActivitiesAsync(int? index = null, string search = null, int? userId = null, int? roleId = null);
        #endregion
    }
}