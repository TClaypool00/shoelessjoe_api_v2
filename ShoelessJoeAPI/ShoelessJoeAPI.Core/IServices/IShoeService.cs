using ShoelessJoeAPI.Core.CoreModels;

namespace ShoelessJoeAPI.Core.IServices
{
    /// <summary>
    /// Interface for Shoe Service. Contains methods for shoe management.
    /// </summary>
    public interface IShoeService : IServiceHelper<CoreShoe>, IIncludeDropDownsService<CoreShoe>
    {
        #region Public Methods
        public Task<List<CoreShoe>> GetAllAsync(int? index = null, string search = null, bool? isActive = null, int? shoeCollectionId = null, int? footOptionId = null, int? userId = null, DateTime? dateCreated = null);
        #endregion
    }
}
