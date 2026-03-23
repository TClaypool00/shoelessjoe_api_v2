using ShoelessJoeAPI.Core.CoreModels;

namespace ShoelessJoeAPI.Core.IServices
{
    /// <summary>
    /// Interface for Purchase Service. Contains methods for managing purchases.
    /// </summary>
    public interface IPurchaseService : IServiceHelper<CorePurchase>
    {
        #region Public Methods
        public Task<List<CorePurchase>> GetAllAsync(int? index = null, string search = null, bool? isActive = null, DateTime? dateCreated = null, DateTime? datePurchased = null, bool? purchased = null, int? buyerId = null, int? sellerId = null);

        public Task<string> SoldAsync(int purchaseId);
        #endregion
    }
}
