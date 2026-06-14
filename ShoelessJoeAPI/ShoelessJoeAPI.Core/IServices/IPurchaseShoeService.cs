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
        public Task<List<CorePurchaseShoe>> GetAllAsync(PurchaseShoeParameters parameters);
        #endregion
    }
}
