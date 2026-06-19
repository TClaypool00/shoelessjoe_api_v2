using ShoelessJoeAPI.Core.CoreModels;
using ShoelessJoeAPI.Core.Parameters;

namespace ShoelessJoeAPI.Core.IServices
{
    /// <summary>
    /// Interface for Purchase Message Service. Contains methods for managing purchase messages.
    /// </summary>
    public interface IPurchaseMesssageService : IServiceHelper<CorePurchaseMessage>
    {
        #region Public Methods
        public Task<Tuple<List<CorePurchaseMessage>, List<int>>> GetAllAsync(PurchaseMessageParameters parameters);
        #endregion
    }
}
