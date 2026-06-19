using ShoelessJoeAPI.Core.CoreModels;
using ShoelessJoeAPI.Core.Parameters;

namespace ShoelessJoeAPI.Core.IServices
{
    /// <summary>
    /// Interface for UserRole Service. Contains methods for user role management.
    /// </summary>
    public interface IUserRoleService : IServiceHelper<CoreUserRole>
    {
        #region Public Methods
        public Task<Tuple<List<CoreUserRole>, List<int>>> GetAllAsync(UserRoleParameters parameters);
        #endregion
    }
}
