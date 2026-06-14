using ShoelessJoeAPI.Core.CoreModels;
using ShoelessJoeAPI.Core.Parameters;

namespace ShoelessJoeAPI.Core.IServices
{
    /// <summary>
    /// Interface for Model Service. Contains methods for managing models.
    /// </summary>
    public interface IModelService : IServiceHelper<CoreModel>, IIncludeDropDownsService<CoreModel>
    {
        #region Public Methods
        public Task<List<CoreModel>> GetAllAsync(ModelParameters parameters);
        #endregion
    }
}
