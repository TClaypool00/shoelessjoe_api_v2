using ShoelessJoeAPI.Core.CoreModels;

namespace ShoelessJoeAPI.Core.IServices
{
    public interface IPurchaseShoeService : IServiceHelper<CorePurchaseShoe>
    {
        public Task<List<CorePurchaseShoe>> GetAllAsync(int? index = null, string search = null, bool? isActive = null, DateTime? dateCreated = null, int? purchaseId = null, int? shoeId = null, int? userId = null);
    }
}
