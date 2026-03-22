using ShoelessJoeAPI.Core.CoreModels;

namespace ShoelessJoeAPI.Core.IServices
{
    /// <summary>
    /// Interface for ShoeCollection Service. Contains methods for shoe collection management.
    /// </summary>
    public interface IShoeCollectionService : IServiceHelper<CoreShoeCollection>, IIncludeDropDownsService<CoreShoeCollection>
    {
        #region Public Methods
        public Task<List<CoreShoeCollection>> GetAllAsync(int? index = null, string search = null, bool? isActive = null, DateTime? dateCreated = null, int? modelId = null, int? userId = null);
        #endregion
    }
}
