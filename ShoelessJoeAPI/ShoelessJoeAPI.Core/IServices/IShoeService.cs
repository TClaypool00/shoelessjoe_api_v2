using ShoelessJoeAPI.Core.CoreModels;
using ShoelessJoeAPI.Core.Parameters;

namespace ShoelessJoeAPI.Core.IServices
{
    /// <summary>
    /// Interface for Shoe Service. Contains methods for shoe management.
    /// </summary>
    public interface IShoeService : IServiceHelper<CoreShoe>, IIncludeDropDownsService<CoreShoe>
    {
        #region Public Methods
        public Task<Tuple<List<CoreShoe>, List<int>>> GetAllAsync(ShoeParameters shoeParameters);
        #endregion
    }
}
