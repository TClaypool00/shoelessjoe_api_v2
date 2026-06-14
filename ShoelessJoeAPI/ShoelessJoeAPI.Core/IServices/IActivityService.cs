using ShoelessJoeAPI.Core.CoreModels;
using ShoelessJoeAPI.Core.Parameters;

namespace ShoelessJoeAPI.Core.IServices
{
    /// <summary>
    /// Interface for Activity Service. Contains methods for managing activities.
    /// </summary>
    public interface IActivityService
    {
        #region Public Methods
        public Task<List<CoreActivity>> GetAllActivitiesAsync(ActivityPameters pameters);
        #endregion
    }
}