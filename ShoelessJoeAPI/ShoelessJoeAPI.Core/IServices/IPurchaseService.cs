using ShoelessJoeAPI.Core.CoreModels;

namespace ShoelessJoeAPI.Core.IServices
{
    public interface IPurchaseService : IServiceHelper<CorePurchase>
    {
        #region Public Methods
        public Task<List<CorePurchase>> GetAllAsync(int? index = null, string search = null, bool? isActive = null, DateTime? dateCreated = null, DateTime? datePurchased = null, bool? purchased = null, int? buyerId = null, int? sellerId = null);
        #endregion
    }
}
