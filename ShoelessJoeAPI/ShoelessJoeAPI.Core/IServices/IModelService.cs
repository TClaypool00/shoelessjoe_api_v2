using ShoelessJoeAPI.Core.CoreModels;

namespace ShoelessJoeAPI.Core.IServices
{
    /// <summary>
    /// Interface for Model Service. Contains methods for managing models.
    /// </summary>
    public interface IModelService : IServiceHelper<CoreModel>, IIncludeDropDownsService<CoreModel>
    {
        #region Public Methods
        public Task<List<CoreModel>> GetAllAsync(int? index = null, string search = null, bool? isActive = null, int? manufacturerId = null, DateTime? dateCreated = null);
        #endregion
    }
}
