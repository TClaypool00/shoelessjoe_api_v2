using ShoelessJoeAPI.Core.CoreModels;

namespace ShoelessJoeAPI.Core.IServices
{
    public interface IPurchaseMesssageService : IServiceHelper<CorePurchaseMessage>
    {
        #region Public Methods
        public Task<List<CorePurchaseMessage>> GetAllAsync(int? index = null, string search = null, bool? isActive = null, int? purchaseId = null, int? senderId = null, DateTime? dateCreated = null);
        #endregion
    }
}
