using ShoelessJoeAPI.Core.CoreModels;
using ShoelessJoeAPI.Core.Parameters;

namespace ShoelessJoeAPI.Core.IServices
{
    /// <summary>
    /// Interface for PurchaseShoe Service. Contains methods for purchase shoe management.
    /// </summary>
    public interface IPurchaseShoeService : IServiceHelper<CorePurchaseShoe>
    {
        #region Public Methods
        public Task<Tuple<List<CorePurchaseShoe>, List<int>>> GetAllAsync(PurchaseShoeParameters parameters);
        public Task<string> UpdateInPurchaseAsync(int id, bool inPurchase);
        #endregion
    }
}
