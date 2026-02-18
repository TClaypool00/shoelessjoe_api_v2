using ShoelessJoeAPI.Core.CoreModels;

namespace ShoelessJoeAPI.Core.IServices
{
    public interface IShoeService : IServiceHelper<CoreShoe>
    {
        #region Public Methods
        public Task<List<CoreShoe>> GetAllAsync(int? index = null, string search = null, bool? isActive = null, int? shoeCollectionId = null, int? footOptionId = null, int? userId = null, DateTime? dateCreated = null);
        #endregion
    }
}
