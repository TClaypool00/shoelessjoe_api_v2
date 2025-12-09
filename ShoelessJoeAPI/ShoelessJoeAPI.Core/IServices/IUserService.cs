using ShoelessJoeAPI.Core.CoreModels;

namespace ShoelessJoeAPI.Core.IServices
{
    public interface IUserService : IServiceHelper<CoreUser>
    {
        #region Public Properties
        public string UserExistsByPhoneNumber { get; }
        public string UserExistsByEmail { get; }
        #endregion

        #region Public Methods
        public Task<bool> ExistsByPhoneNumber(string phoneNumber, int? id = null);
        public Task<bool> ExistsByEmail(string email, int? id = null);
        #endregion
    }
}
