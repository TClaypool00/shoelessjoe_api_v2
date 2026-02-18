using ShoelessJoeAPI.Core.CoreModels;

namespace ShoelessJoeAPI.Core.IServices
{
    public interface IShoeCollectionService : IServiceHelper<CoreShoeCollection>
    {
        #region Public Methods
        public Task<List<CoreShoeCollection>> GetAllAsync(int? index = null, string search = null, bool? isActive = null, DateTime? dateCreated = null, int? modelId = null, int? userId = null);
        #endregion
    }
}
