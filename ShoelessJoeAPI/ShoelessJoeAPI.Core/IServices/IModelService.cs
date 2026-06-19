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
        public Task<Tuple<List<CoreModel>, List<int>>> GetAllAsync(ModelParameters parameters);
        #endregion
    }
}
