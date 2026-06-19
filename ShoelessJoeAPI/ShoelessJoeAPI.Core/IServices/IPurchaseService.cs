using ShoelessJoeAPI.Core.CoreModels;
using ShoelessJoeAPI.Core.Parameters;

namespace ShoelessJoeAPI.Core.IServices
{
    /// <summary>
    /// Interface for Purchase Service. Contains methods for managing purchases.
    /// </summary>
    public interface IPurchaseService : IServiceHelper<CorePurchase>
    {
        #region Public Methods
        public Task<Tuple<List<CorePurchase>, List<int>>> GetAllAsync(PurchaseParameters parameters);

        public Task<string> SoldAsync(int purchaseId);
        #endregion
    }
}
