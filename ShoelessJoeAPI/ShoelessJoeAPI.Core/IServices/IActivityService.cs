using ShoelessJoeAPI.Core.CoreModels;

namespace ShoelessJoeAPI.Core.IServices
{
    /// <summary>
    /// Interface for Activity Service. Contains methods for managing activities.
    /// </summary>
    public interface IActivityService
    {
        #region Public Methods
        public Task<List<CoreActivity>> GetAllActivitiesAsync(int? index = null, string search = null, int? roleId = null, int? shoeCollectionId = null, int? shoeId = null, int? footOptionId = null, int? modelId = null, int? manufacturerId = null, int? purchaseId = null, int? purchaseShoeId = null, int? purchaseMessageId = null, int? fileId = null, DateTime? createdAt = null, int? userId = null);
        #endregion
    }
}