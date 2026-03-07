using ShoelessJoeAPI.Core.CoreModels;

namespace ShoelessJoeAPI.Core.IServices
{
    /// <summary>
    /// Interface for File Service. Contains methods for managing files.
    /// </summary>
    public interface IFileService : IServiceHelper<CoreFile>
    {
        #region Public Methods
        public Task<List<CoreFile>> GetAllAsync(int? index = null, string search = null, bool? isActive = null, DateTime? dateCreated = null, bool? isPrimaryPicture = null, int? shoeCollectionId = null, int? purchaseMessageId = null);
        #endregion
    }
}
