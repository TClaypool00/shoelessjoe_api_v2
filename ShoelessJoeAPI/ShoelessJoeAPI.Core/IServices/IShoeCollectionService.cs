using ShoelessJoeAPI.Core.CoreModels;
using ShoelessJoeAPI.Core.Parameters;

namespace ShoelessJoeAPI.Core.IServices
{
    /// <summary>
    /// Interface for ShoeCollection Service. Contains methods for shoe collection management.
    /// </summary>
    public interface IShoeCollectionService : IServiceHelper<CoreShoeCollection>, IIncludeDropDownsService<CoreShoeCollection>
    {
        #region Public Methods
        public Task<List<CoreShoeCollection>> GetAllAsync(ShoeCollectionParameters parameters);
        #endregion
    }
}
