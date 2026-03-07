using ShoelessJoeAPI.Core.CoreModels;

namespace ShoelessJoeAPI.Core.IServices
{
    /// <summary>
    /// Interface for PurchaseShoe Service. Contains methods for purchase shoe management.
    /// </summary>
    public interface IPurchaseShoeService : IServiceHelper<CorePurchaseShoe>
    {
        #region Public Methods
        public Task<List<CorePurchaseShoe>> GetAllAsync(int? index = null, string search = null, bool? isActive = null, DateTime? dateCreated = null, int? purchaseId = null, int? shoeId = null, int? userId = null);
        #endregion
    }
}
