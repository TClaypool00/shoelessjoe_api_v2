using ShoelessJoeAPI.Core.CoreModels;
using ShoelessJoeAPI.Core.Parameters;

namespace ShoelessJoeAPI.Core.IServices
{
    /// <summary>
    /// Interface for File Service. Contains methods for managing files.
    /// </summary>
    public interface IFileService : IServiceHelper<CoreFile>
    {
        #region Public Methods
        public Task<List<CoreFile>> GetAllAsync(FileParameters parameters);
        #endregion
    }
}
