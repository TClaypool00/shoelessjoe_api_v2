using ShoelessJoeAPI.Core.CoreModels;

namespace ShoelessJoeAPI.Core.IServices
{
    public interface IModelService : IServiceHelper<CoreModel>
    {
        #region Public Methods
        public Task<List<CoreModel>> GetAllAsync(int? index = null, string search = null, bool? isActive = null, int? manufacturerId = null, DateTime? dateCreated = null);
        #endregion
    }
}
