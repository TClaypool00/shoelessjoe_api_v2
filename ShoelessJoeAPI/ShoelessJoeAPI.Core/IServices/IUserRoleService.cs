using ShoelessJoeAPI.Core.CoreModels;

namespace ShoelessJoeAPI.Core.IServices
{
    public interface IUserRoleService : IServiceHelper<CoreUserRole>
    {
        #region Public Methods
        public Task<List<CoreUserRole>> GetAllAsync(int? index = null, string search = null, int? userId = null, int? roleId = null, bool? isActive = null, DateTime? dateCreated = null);
        #endregion
    }
}
